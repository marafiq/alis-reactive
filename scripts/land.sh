#!/usr/bin/env bash
cd "$(dirname "$0")/.." || exit 1
set -u

usage() {
  cat <<'USAGE'
Usage: scripts/land.sh <message file>

Lands the work tree on the current branch as one commit and pushes it. The message file holds the title and the body;
land.sh adds what ran, [skip ci] and the two lines of .work/attribution.txt.
  1. git add -A; main, an empty change and a cut to spec/NOTES.md are refused
  2. scripts/affected.mjs reads the change and prints what it reaches
  3. check.py --generate writes the promise constants and gates from the spec, staged
  4. at once: the Release build, tsc and eslint when a .ts file changed, the slice tests when a Fusion file changed,
     the tests that read Markdown when a .md file changed, every slice onboarded fresh when the onboarding tool or its
     pins changed
  5. on the build, the page doors, staged; then at once the spec checks, the plants of each check whose plants edit a
     changed file, dotnet format of the changed C# files, the architecture tests and the test rules' cases when they
     changed, or scripts/check.sh when the change reaches every test, check.py --ci among its checks
  6. the browser tests the change reaches, or every one
  7. the commit, the push, and the remote read back equal to HEAD
A failed step stops the landing before the commit, prints the tail of its log and leaves the change staged.
The logs are under .work/logs/land-<stamp>/.
USAGE
}

refuse() {
  echo "[land] $1"
  exit 1
}

case "${1:-}" in
  -h|--help) usage; exit 0 ;;
esac
test "$#" -eq 1 || { usage; exit 2; }
msg="$1"
branch="$(git branch --show-current)"
test -n "$branch" || refuse "HEAD is detached"
test "$branch" != main || refuse "main is refused"
git add -A || exit 1
test -n "$(git diff --cached --name-only)" || refuse "nothing to land"
removed="$(git diff --cached --numstat --no-renames -- spec/NOTES.md | cut -f2)"
test "${removed:-0}" = 0 || refuse "spec/NOTES.md is append-only: the staged change removes $removed of its lines"
test -f "$msg" || refuse "no message at $msg"
! grep -q -E '^(Co-Authored-By|Claude-Session):|\[skip ci\]' "$msg" || refuse "$msg holds a line land.sh adds: [skip ci] or an attribution line"
test "$(grep -c -E '^(Co-Authored-By|Claude-Session): ' .work/attribution.txt 2>/dev/null)" = 2 || refuse ".work/attribution.txt holds no two attribution lines"
. scripts/toolchain-env.sh || exit 1

W=".work/logs/land-$(date +%Y%m%d-%H%M%S)"
mkdir -p "$W" || exit 1
: > "$W/started"; : > "$W/checked"; : > "$W/ran"
landing_began=$SECONDS
say() {
  printf '%s\n' "$1"
}

node scripts/affected.mjs --out "$W/plan.json" --promises "$W/promises.txt" || exit 1
field() {
  node -p "const plan = JSON.parse(require('node:fs').readFileSync('$W/plan.json', 'utf8')); const value = plan.$1; Array.isArray(value) ? value.join('\\n') : String(value)"
}
every_test="$(field 'everyTest.length')"
browser="$(field browser)"
spec="$(field spec)"
format_files="$(field format)"
typescript_files="$(field typescript)"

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
test "$(field twin)" != true || printf "not run: the net48 twin's browser tests, which run on Windows\n" >> "$W/ran"
test "$browser" != none || printf 'not run: no browser test, since the change reaches none\n' >> "$W/ran"
test -z "$(git diff --name-only)" || { git diff --name-only; refuse "a step left unstaged changes"; }

{
  cat "$msg"
  printf '\nRan on this Mac, from scripts/land.sh:\n'
  sed 's/^/- /' "$W/ran"
  printf '\n[skip ci]\n\n'
  cat .work/attribution.txt
} > "$W/message.txt"
ALIS_LANDING=1 git commit -q -F "$W/message.txt" || refuse "the commit failed"
git push -q origin "HEAD:refs/heads/$branch" || refuse "the push failed; the commit stands at $(git rev-parse --short=9 HEAD)"
test "$(git ls-remote origin "refs/heads/$branch" | cut -f1)" = "$(git rev-parse HEAD)" || refuse "the remote differs from HEAD after the push"
say "[land] $(git log --oneline -1 | cut -c1-120)"
say "[land] landed and pushed in $((SECONDS - landing_began))s; the remote equals HEAD"
listening="$(lsof -nP -iTCP -sTCP:LISTEN 2>/dev/null | grep -E 'Alis|dotnet' || true)"
test -z "$listening" || { say "[land] a server still listens:"; say "$listening"; }
