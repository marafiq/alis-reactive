#!/usr/bin/env bash
cd "$(dirname "$0")/.." || exit 1
set -u
test "$#" -eq 2 || { echo "usage: gate.sh <name> <full, fusion or markdown>"; exit 1; }
n="$1"; path="$2"; W=.work/logs
test "$path" = full || test "$path" = fusion || test "$path" = markdown || { echo "usage: gate.sh <name> <full, fusion or markdown>"; exit 1; }
mkdir -p "$W" || exit 1
test "$(git branch --show-current)" != main || { echo "gate not run: main is refused"; exit 1; }
test -z "$(git diff --name-only -- . ':!HANDOFF.md')" || { echo "gate not run: unstaged changes"; git diff --name-only -- . ':!HANDOFF.md'; exit 1; }
log="$W/gate-$n.log"
: > "$log"
say() {
  printf '%s\n' "$1" | tee -a "$log"
}
if [ "$path" = markdown ]; then
  names_a_md_file='[A-Za-z0-9_*-][.]md([^A-Za-z0-9_.]|$)'
  classes=()
  while IFS= read -r file; do classes+=("$(basename "$file" .cs)"); done < <(git grep -l --all-match -E -e '[[]TestFixture[]]' -e "$names_a_md_file" -- 'tests/Alis.Reactive.ArchitectureTests/*.cs')
  scripts=()
  while IFS= read -r file; do scripts+=("$file"); done < <(git grep -l -E "$names_a_md_file" -- '*.test.ts')
  [ "${#classes[@]}" -gt 0 ] || { echo "gate not run: no architecture test names a .md file"; exit 1; }
  failed=()
  filter="$(printf '|FullyQualifiedName~%s' "${classes[@]}")"
  dotnet test tests/Alis.Reactive.ArchitectureTests --filter "${filter#|}" < /dev/null > "$W/markdown-tests-$n.log" 2>&1
  code=$?
  say "dotnet test ${classes[*]}: $(grep -E '^(Passed|Failed)!' "$W/markdown-tests-$n.log" | tail -1)"
  test "$code" -eq 0 && grep -q -E '^Passed!' "$W/markdown-tests-$n.log" || { failed+=("dotnet test ${classes[*]}"); grep -A4 'Error Message' "$W/markdown-tests-$n.log" | head -12; }
  for script in ${scripts[@]+"${scripts[@]}"}; do
    one="$W/markdown-tests-$n-$(basename "$script").log"
    case "$script" in
      Alis.Reactive.Fusion/Onboarding/*)
        node --test "$script" < /dev/null > "$one" 2>&1
        code=$?
        say "node --test $script: $(awk '/^[^ ]+ (tests|pass|fail) [0-9]+$/ { printf "%s%s %s", sep, $2, $3; sep = ", " }' "$one")" ;;
      *)
        node node_modules/vitest/vitest.mjs run "$script" < /dev/null > "$one" 2>&1
        code=$?
        say "vitest run $script: $(grep -E '^ +Tests +[0-9]|^No test files found' "$one" | tail -1 | sed -E 's/^ +//; s/ +/ /g')" ;;
    esac
    test "$code" -eq 0 || failed+=("$script")
  done
  names="$(printf ', %s' ${failed[@]+"${failed[@]}"})"
  [ "${#failed[@]}" -eq 0 ] || { echo "gate not run: the tests that read Markdown did not pass: ${names#, }; their logs are $W/markdown-tests-$n*.log"; exit 1; }
elif git diff --cached --name-only | grep -q -E '(^|/)(CLAUDE|decisions)\.md$|^\.claude/(rules|agents|skills)/'; then
  dotnet test tests/Alis.Reactive.ArchitectureTests --filter "FullyQualifiedName~WhenARuleNamesTheCode" > "$W/rule-names-$n.log" 2>&1
  code=$?
  say "rule names: $(grep -E '^(Passed|Failed)!' "$W/rule-names-$n.log" | tail -1)"
  test "$code" -eq 0 || { echo "gate not run: the rule-name test failed"; grep -A4 'Error Message' "$W/rule-names-$n.log" | head -12; exit 1; }
fi
if git diff --cached --name-only | grep -q -E '^spec/.*\.(md|json)$'; then
  python3 spec/tools/check.py --check hedges > "$W/hedges-$n.log" 2>&1
  say "hedges: $(tail -1 "$W/hedges-$n.log")"
  grep -q '"pass": true' "$W/hedges-$n.log" || { echo "gate not run: the hedges check did not pass"; exit 1; }
fi
if git diff --cached --name-only | grep -q -E '^spec/.*\.json$|\.g\.cs$'; then
  for check in defects bindings; do
    python3 spec/tools/check.py --check "$check" > "$W/$check-$n.log" 2>&1
    git checkout -- spec/STATE.json 2>/dev/null
    say "$check: $(tail -1 "$W/$check-$n.log" | cut -c1-160)"
    grep -q '"pass": true' "$W/$check-$n.log" || { echo "gate not run: the $check check did not pass"; exit 1; }
  done
fi
if git diff --cached --name-status | grep -q -E '^A'; then
  python3 spec/tools/check.py --check paths > "$W/paths-$n.log" 2>&1
  git checkout -- spec/STATE.json 2>/dev/null
  say "paths: $(tail -1 "$W/paths-$n.log" | cut -c1-160)"
  grep -q '"pass": true' "$W/paths-$n.log" || { echo "gate not run: a file the commit adds has no verdict in spec/REWRITE.md"; exit 1; }
fi
if [ "$path" = markdown ]; then
  python3 scripts/state.py > "$W/state-$n.log" 2>&1 || { echo "gate not run: scripts/state.py did not read the process"; tail -5 "$W/state-$n.log"; exit 1; }
  say "python3 scripts/state.py: exit 0"
  say "[gate] the Markdown path: every check passed."
  exit 0
fi
if [ "$path" = fusion ]; then
  read -r -a selections <<< "${ALIS_FUSION_TESTS:?name the component and its consuming fixtures}"
  slices="$W/fusion-slices-$n.log"
  node --test Alis.Reactive.Fusion/Onboarding/slices.test.ts < /dev/null > "$slices" 2>&1
  code=$?
  say "node --test Alis.Reactive.Fusion/Onboarding/slices.test.ts: $(awk '/^[^ ]+ (tests|pass|fail) [0-9]+$/ { printf "%s%s %s", sep, $2, $3; sep = ", " }' "$slices")"
  test "$code" -eq 0 || { echo "gate not run: a slice is not what the generator writes from its record; its log is $slices"; exit 1; }
  dotnet build Alis.Reactive.Fusion -c Release -p:RestoreLockedMode=true > "$W/fusion-build-$n.log" 2>&1 || { tail -15 "$W/fusion-build-$n.log"; exit 1; }
  say "Fusion Release build passed for net10.0 and net48."
  for selection in "${selections[@]}"; do
    [[ "$selection" =~ ^[A-Za-z][A-Za-z0-9_]*$ ]] || { echo "expected a component, folder or fixture name: $selection"; exit 1; }
    browser="$W/pw-$n-$selection.log"
    caffeinate -i scripts/playwright.sh "$selection" > "$browser" 2>&1 || { tail -20 "$browser"; exit 1; }
    result="$(grep -F "[playwright:result] $selection " "$browser" | tail -1)"
    [ -n "$result" ] || { echo "no result for $selection"; exit 1; }
    say "$result"
  done
  say "[gate] the Fusion component path: every check passed."
  exit 0
fi
if git diff --cached --name-only | grep -q -E '^Alis[.]Reactive[.]Fusion/Onboarding/|[.]onboard[.]ts$|^scripts/onboard-fresh[.]sh$|^Directory[.]Packages[.]props$|^package[.]json$|^package-lock[.]json$'; then
  staged="$(git commit-tree "$(git write-tree)" -p HEAD -m "the staged tree of $n")" || exit 1
  caffeinate -i scripts/onboard-fresh.sh "$staged" > "$W/onboard-fresh-$n.log" 2>&1 || { tail -12 "$W/onboard-fresh-$n.log"; echo "gate not run: a fresh checkout does not onboard every slice"; exit 1; }
  say "$(tail -1 "$W/onboard-fresh-$n.log")"
fi
checked=0
caffeinate -i scripts/check.sh --no-spec >> "$log" 2>&1 || checked=$?
tail -1 "$log"
exit "$checked"
