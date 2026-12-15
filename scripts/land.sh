#!/usr/bin/env bash
set -u

usage() {
  cat <<'USAGE'
Usage: scripts/land.sh <message file>

Keeps the pre-commit guard installed, which refuses a commit land.sh did not make. Lands the work tree as one commit on
feature/rewrite and pushes it, from the lane or from any worktree of the
repository, holding the build lock (scripts/one-build.sh) from the replay to the push. The message file holds the title
and the body; land.sh adds what ran, [skip ci] and the two lines of the lane's .work/attribution.txt.
  1. git add -A, node_modules left out; main, a detached HEAD, an empty change, a path under a frozen folder and a cut
     to spec/NOTES.md are refused
  2. the staged change is replayed on the fetched tip of origin/feature/rewrite; a conflict stops it, the tree as it was
  3. scripts/affected.mjs reads the replayed change and prints what it reaches
  4. check.py --generate writes the promise constants and gates from the spec, staged
  5. at once: the Release build, tsc and eslint when a .ts file changed, the slice tests when a Fusion file changed,
     the tests that read Markdown when a .md file changed, every slice onboarded fresh when the onboarding tool or its
     pins changed
  6. on the build, the page doors, staged; then at once the spec checks, the plants of each check whose plants edit a
     changed file, dotnet format of the changed C# files, the architecture tests and the test rules' cases when they
     changed, or scripts/check.sh when the change reaches every test, check.py --ci among its checks
  7. the browser tests the change reaches, or every one; then scripts/mutants.sh over the rows of each promise constant
     a changed test names and each row the change adds: a constant with no row is refused before the build
  8. the commit, the push to feature/rewrite as a fast-forward, and the remote read back equal to HEAD
A failed step stops the landing before the commit, prints the tail of its log and leaves the change staged.
The logs are under the lane's .work/logs/land-<stamp>/.
USAGE
}

refuse() {
  echo "[land] $1"
  exit 1
}

say() {
  printf '%s\n' "$1"
}

replay() {
  local head tip staged_tree replayed ran
  git fetch -q origin feature/rewrite || refuse "the fetch of origin/feature/rewrite failed"
  tip="$(git rev-parse FETCH_HEAD)"
  head="$(git rev-parse HEAD)"
  test "$tip" != "$head" || return 0
  git merge-base --is-ancestor HEAD "$tip" || refuse "HEAD holds a commit origin/feature/rewrite lacks; the tree is as it was"
  staged_tree="$(git write-tree)" || exit 1
  ran="$(git hash-object scripts/land.sh)" || exit 1
  replayed="$(git merge-tree --write-tree --merge-base=HEAD "$tip" "$(git commit-tree "$staged_tree" -p HEAD -m staged)")" || {
    printf '%s\n' "$replayed" | tail -n +2
    refuse "the staged change conflicts with origin/feature/rewrite at $(git rev-parse --short=9 "$tip"); the tree is as it was"
  }
  git reset -q --soft "$tip" || exit 1
  git read-tree -m -u "$staged_tree" "$(printf '%s\n' "$replayed" | head -1)" || { git reset -q --soft "$head"; refuse "the replayed tree could not be checked out; the tree is as it was"; }
  say "[land] replayed on origin/feature/rewrite at $(git rev-parse --short=9 "$tip")"
  test "$(git hash-object scripts/land.sh)" = "$ran" || refuse "scripts/land.sh on origin/feature/rewrite differs from the one running; the tree now holds the replayed one, so run it again"
}

guard() {
  local hook
  hook="$(git rev-parse --git-path hooks)/pre-commit"
  cat > "$hook.next" <<'HOOK'
#!/bin/sh
current="$(git rev-parse --abbrev-ref HEAD 2>/dev/null)"
case "$current" in
  main|release/*)
    echo "  BRANCH GUARD: refusing a direct commit on '$current', which moves by pull request only." >&2
    echo "  Override once:   ALIS_ALLOW_PROTECTED=1 git commit ..." >&2
    [ "$ALIS_ALLOW_PROTECTED" = "1" ] || exit 1
    ;;
esac
if [ -f "$(git rev-parse --show-toplevel)/scripts/land.sh" ] && [ "$ALIS_LANDING" != "1" ]; then
  echo "  LANDING GUARD: a change lands by scripts/land.sh <message file>, which commits and pushes." >&2
  exit 1
fi
HOOK
  if cmp -s "$hook.next" "$hook"; then rm -f "$hook.next"; else chmod +x "$hook.next" && mv -f "$hook.next" "$hook"; fi
}

main() {
cd "$(dirname "$0")/.." || exit 1
guard || refuse "the pre-commit guard could not be written"
case "${1:-}" in
  -h|--help) usage; exit 0 ;;
esac
test "$#" -eq 1 || { usage; exit 2; }
msg="$1"
branch="$(git branch --show-current)"
test -n "$branch" || refuse "HEAD is detached"
test "$branch" != main || refuse "main is refused"
git add -A || exit 1
git diff --cached --quiet -- node_modules || git rm -q -r --cached -- node_modules > /dev/null || exit 1
test -n "$(git diff --cached --name-only)" || refuse "nothing to land"
frozen="$(git diff --cached --name-only --no-renames -- Alis.Reactive/ Alis.Reactive.Assets/ Alis.Reactive.Analyzers/ Alis.Reactive.Native/ Alis.Reactive.Fusion/ Alis.Reactive.OpenTelemetry/ | head -1)"
test -z "$frozen" || refuse "frozen: $frozen"
removed="$(git diff --cached --numstat --no-renames -- spec/NOTES.md | cut -f2)"
test "${removed:-0}" = 0 || refuse "spec/NOTES.md is append-only: the staged change removes $removed of its lines"
test -f "$msg" || refuse "no message at $msg"
! grep -q -E '^(Co-Authored-By|Claude-Session):|\[skip ci\]' "$msg" || refuse "$msg holds a line land.sh adds: [skip ci] or an attribution line"
lane="$(git worktree list --porcelain | awk '/^worktree /{w=substr($0,10)} $0=="branch refs/heads/feature/rewrite"{print w}')"
test -n "$lane" || refuse "no worktree holds feature/rewrite, whose .work/attribution.txt a landing reads"
attribution="$lane/.work/attribution.txt"
test "$(grep -c -E '^(Co-Authored-By|Claude-Session): ' "$attribution" 2>/dev/null)" = 2 || refuse "$attribution holds no two attribution lines"
test -n "${ALIS_BUILD_LOCK:-}" || exec scripts/one-build.sh bash scripts/land.sh "$msg"
landing_began=$SECONDS
replay
. scripts/toolchain-env.sh || exit 1

W="$lane/.work/logs/land-$(date +%Y%m%d-%H%M%S)-$$"
mkdir -p "$W" || exit 1
: > "$W/started"; : > "$W/checked"; : > "$W/ran"

node scripts/affected.mjs --out "$W/plan.json" --promises "$W/promises.txt" --plant-rows "$W/plant-rows.jsonl" || exit 1
field() {
  node -p "const plan = JSON.parse(require('node:fs').readFileSync('$W/plan.json', 'utf8')); const value = plan.$1; Array.isArray(value) ? value.join('\\n') : String(value)"
}
every_test="$(field 'everyTest.length')"
browser="$(field browser)"
spec="$(field spec)"
format_files="$(field format)"
typescript_files="$(field typescript)"
no_plant="$(field noPlant)"
plant_constants="$(field 'plantConstants.length')"
if [ -n "$no_plant" ]; then
  printf '%s\n' "$no_plant" | while IFS= read -r constant; do say "[land] no plant for $constant"; done
  refuse "not landed: each promise constant a changed test names needs a row in the mutants.jsonl beside its test; the change stays staged"
fi

paused="$(pgrep -f 'tlc2.TL[C]' | tr '\n' ' ')"
resume() {
  test -n "$paused" && kill -CONT $paused 2>/dev/null
  return 0
}
trap resume EXIT
test -n "$paused" && kill -STOP $paused && say "[land] paused TLC: $paused"

python3 -B spec/tools/check.py --generate > "$W/generate.log" 2>&1 < /dev/null || { tail -20 "$W/generate.log"; refuse "check.py --generate failed"; }
generated="tests/Alis.Reactive.Conformance.World/Promises.g.cs tests/Alis.Reactive.Conformance.World/Gates.g.cs"
if git diff --quiet -- $generated; then
  printf 'generated: the promise constants and gates are what the spec writes\n' >> "$W/ran"
else
  git add -- $generated || exit 1
  printf 'generated: the promise constants and gates written from the spec and staged\n' >> "$W/ran"
fi

start_step() {
  local name="$1"
  shift
  printf '%s\n' "$name" >> "$W/started"
  (
    begun=$SECONDS
    "$@" > "$W/$name.log" 2>&1 < /dev/null
    printf '%s %s\n' "$?" "$((SECONDS - begun))" > "$W/$name.done"
  ) &
}

result_of() {
  local name="$1" log="$W/$1.log"
  case "$name" in
    build) printf 'Release build: %s' "$(grep -E '^ +[0-9]+ Warning\(s\)' "$log" | tail -1 | sed -E 's/^ +//; s/Warning\(s\)/warnings/')" ;;
    spec) case "$spec" in fast|fluent) head -1 "$log" ;; *) grep -E '^spec check at ' "$log" | tail -1 ;; esac ;;
    plants) tail -1 "$log" ;;
    typescript) printf 'tsc -b and eslint over %s changed .ts files: clean' "$(printf '%s\n' "$typescript_files" | grep -c .)" ;;
    slices) printf 'node --test slices.test.ts: %s' "$(awk '/^[^ ]+ (tests|pass|fail) [0-9]+$/ { printf "%s%s %s", sep, $2, $3; sep = ", " }' "$log")" ;;
    markdown) grep -E '^(vitest|node --test|the tests that read)' "$log" | paste -s -d ';' - | sed 's/;/; /g' ;;
    onboard) tail -1 "$log" ;;
    doors) tail -1 "$log" ;;
    format) printf 'dotnet format of %s changed C# files: no change needed' "$(printf '%s\n' "$format_files" | grep -c .)" ;;
    architecture|rules)
      grep -E '^(Passed|Failed)!' "$log" | tail -1 | sed -E "s/^.*Failed: +([0-9]+), Passed: +([0-9]+), Skipped: +([0-9]+), Total: +([0-9]+).*$/$(cat "$W/$name.label"): \\2 of \\4 passed/" ;;
    check) tail -1 "$log" ;;
    browser) grep -E '^\[playwright:result\]' "$log" | tail -1 ;;
    mutants) printf 'plants: %s of %s caught, %s' "$plant_constants" "$plant_constants" "$(grep -F '[mutants] ' "$log" | tail -1)" ;;
  esac
}

wait_steps() {
  wait
  local name code took failed=0
  while IFS= read -r name; do
    grep -q -x "$name" "$W/checked" && continue
    printf '%s\n' "$name" >> "$W/checked"
    read -r code took < "$W/$name.done"
    if [ "$code" -eq 0 ]; then
      printf '%s (%ss)\n' "$(result_of "$name")" "$took" | tee -a "$W/ran"
    else
      failed=1
      echo "[land] $name failed with exit $code in ${took}s; its log is $W/$name.log:"
      tail -25 "$W/$name.log"
    fi
  done < "$W/started"
  test "$failed" -eq 0 || refuse "not landed; the change stays staged"
}

build() {
  node build.mjs || return 1
  dotnet build Alis.Reactive.slnx -c Release -p:RestoreLockedMode=true --nologo
}

spec_checks() {
  case "$spec" in
    fast) python3 -B scripts/spec-checks.py --skip fluent ;;
    fluent) python3 -B scripts/spec-checks.py ;;
    ci) python3 -B spec/tools/check.py --ci ;;
    full) python3 -B spec/tools/check.py && git add spec/STATE.json ;;
  esac
}

typescript() {
  node node_modules/typescript/bin/tsc -b Alis.Reactive.Assets Alis.Reactive.OpenTelemetry Alis.Reactive.Native Alis.Reactive.Fusion Alis.Reactive.Fusion/Onboarding tests/Alis.Reactive.Conformance.App || return 1
  printf '%s\n' "$typescript_files" | xargs node node_modules/eslint/bin/eslint.js --max-warnings 0
}

markdown_readers() {
  local names_a_md_file='[A-Za-z0-9_*-][.]md([^A-Za-z0-9_.]|$)' script code=0 ran=0 staged
  staged="$(git diff --cached --name-only --no-renames HEAD | grep -E '[.]md$' | sed 's#.*/##' | sort -u)"
  for script in $(git grep -l -E "$names_a_md_file" -- '*.test.ts'); do
    grep -o -E '[A-Za-z0-9_*-]+[.]md' "$script" | sort -u | grep -q -x -F -f <(printf '%s\n' "$staged") || continue
    ran=$((ran + 1))
    case "$script" in
      Alis.Reactive.Fusion/Onboarding/*)
        node --test "$script" > "$W/markdown-one.log" 2>&1 || code=1
        echo "node --test $script: $(awk '/^[^ ]+ (tests|pass|fail) [0-9]+$/ { printf "%s%s %s", sep, $2, $3; sep = ", " }' "$W/markdown-one.log")" ;;
      *)
        node node_modules/vitest/vitest.mjs run "$script" > "$W/markdown-one.log" 2>&1 || code=1
        echo "vitest run $script: $(grep -E '^ +Tests +[0-9]' "$W/markdown-one.log" | tail -1 | sed -E 's/^ +//; s/ +/ /g')" ;;
    esac
  done
  test "$ran" -gt 0 || echo "the tests that read Markdown: none reads a staged .md file"
  return "$code"
}

onboard() {
  scripts/onboard-fresh.sh "$(git commit-tree "$(git write-tree)" -p HEAD -m "the staged tree")"
}

page_doors() {
  local doors=spec/Reference/page-doors.json
  dotnet run scripts/page-doors.cs -p:RestorePackagesWithLockFile=false -- \
    tests/Alis.Reactive.Conformance.App/bin/Release/net10.0/Alis.Reactive.Conformance.App.dll \
    tests/Alis.Reactive.Conformance.PlaywrightTests/bin/Release/net10.0/Alis.Reactive.Conformance.PlaywrightTests.dll "$doors" || return 1
  if git diff --quiet -- "$doors"; then
    echo "page doors: the built pages call the doors the table lands"
  else
    git add -- "$doors" && echo "page doors: written from the built pages and staged"
  fi
}

format() {
  printf '%s\n' "$format_files" | xargs env Configuration=Release dotnet format Alis.Reactive.slnx --verify-no-changes --severity warn --no-restore --include
}

architecture() {
  local filter="FullyQualifiedName!~WhenAConsumerAppIsBuilt" left=""
  test "$(field lint)" = true || { filter="$filter&FullyQualifiedName!~WhenTheLintIsConfigured"; left="$left, WhenTheLintIsConfigured"; }
  test "$(field pages)" = true || { filter="$filter&FullyQualifiedName!~WhenAnAppRendersItsPages"; left="$left, WhenAnAppRendersItsPages"; }
  printf 'architecture tests but WhenAConsumerAppIsBuilt%s' "$left" > "$W/architecture.label"
  dotnet test tests/Alis.Reactive.ArchitectureTests -c Release --no-build --filter "$filter"
}

rules() {
  printf "the test rules' cases" > "$W/rules.label"
  dotnet test tests/Alis.Reactive.TestRules.AnalyzerTests -c Release --no-build
}

browser_tests() {
  case "$browser" in
    all) caffeinate -i scripts/playwright.sh --all ;;
    listed) caffeinate -i scripts/playwright.sh --promises "$W/promises.txt" ;;
    harness) caffeinate -i scripts/playwright.sh Harness ;;
  esac
}

start_step build build
test -z "$typescript_files" || start_step typescript typescript
test "$(field slices)" != true || start_step slices node --test Alis.Reactive.Fusion/Onboarding/slices.test.ts
test "$(field markdown)" != true || start_step markdown markdown_readers
test "$(field onboardFresh)" != true || start_step onboard onboard
wait_steps

start_step doors page_doors
wait_steps
plant_sets="$(field plants)"
test -z "$plant_sets" || start_step plants python3 -B spec/tools/check.py --plants $plant_sets
if [ "$every_test" -gt 0 ] && [ "$spec" = ci ]; then
  start_step check scripts/check.sh
elif [ "$every_test" -gt 0 ]; then
  start_step spec spec_checks
  start_step check scripts/check.sh --no-spec
else
  start_step spec spec_checks

  test -z "$format_files" || start_step format format
  start_step architecture architecture
  test "$(field ruleCases)" != true || start_step rules rules
fi
wait_steps

if [ "$browser" != none ]; then
  start_step browser browser_tests
  wait_steps
fi
if [ "$plant_constants" -gt 0 ]; then
  start_step mutants scripts/mutants.sh --rows "$W/plant-rows.jsonl"
  wait_steps
else
  printf 'plants: none, no test changed\n' >> "$W/ran"
fi
test "$(field twin)" != true || printf "not run: the net48 twin's browser tests, which run on Windows\n" >> "$W/ran"
test "$browser" != none || printf 'not run: no browser test, since the change reaches none\n' >> "$W/ran"
test -z "$(git diff --name-only)" || { git diff --name-only; refuse "a step left unstaged changes"; }

{
  cat "$msg"
  printf '\nRan on this Mac, from scripts/land.sh:\n'
  sed 's/^/- /' "$W/ran"
  printf '\n[skip ci]\n\n'
  cat "$attribution"
} > "$W/message.txt"
ALIS_LANDING=1 git commit -q -F "$W/message.txt" || refuse "the commit failed"
git push -q origin "HEAD:refs/heads/feature/rewrite" || { git reset -q --soft HEAD^; refuse "the push to feature/rewrite failed; the change stays staged"; }
test "$(git ls-remote origin refs/heads/feature/rewrite | cut -f1)" = "$(git rev-parse HEAD)" || refuse "origin/feature/rewrite differs from HEAD after the push"
say "[land] $(git log --oneline -1 | cut -c1-120)"
say "[land] landed and pushed in $((SECONDS - landing_began))s; the remote equals HEAD"
listening="$(lsof -nP -iTCP -sTCP:LISTEN 2>/dev/null | grep -E 'Alis|dotnet' || true)"
test -z "$listening" || { say "[land] a server still listens:"; say "$listening"; }
}

main "$@"; exit $?
