#!/usr/bin/env bash
cd "$(dirname "$0")/.." || exit 1
set -u
test "$#" -eq 2 || { echo "usage: land.sh <name> <message file>"; exit 1; }
n="$1"; msg="$2"; W=.work/logs
T=scripts
mkdir -p "$W" || exit 1
R=tests/Alis.Reactive.Conformance.PlaywrightTests/TestResults
test "$(git branch --show-current)" != main || { echo "[land] main is refused"; exit 1; }
removed="$(git diff --cached --numstat --no-renames -- spec/NOTES.md | cut -f2)"
test "${removed:-0}" = 0 || { echo "[land] spec/NOTES.md is append-only: the staged change removes $removed of its lines"; exit 1; }
test -n "$(git diff --cached --name-only)" || { echo "[land] nothing staged"; exit 1; }
other="$(git diff --cached --name-only --no-renames | grep -v -E '\.md$' | head -1)"
if [ -z "$other" ]; then
  scoped_tree=$(git write-tree) || exit 1
  path=markdown
  passed='\[gate\] the Markdown path: every check passed\.'
  echo "[land] the Markdown path: every staged path ends in .md"
elif [ -n "${ALIS_FUSION_TESTS:-}" ]; then
  read -r component consumers <<< "$ALIS_FUSION_TESTS"
  [[ "$component" =~ ^Fusion[A-Za-z0-9]+$ ]] && [ -d "Alis.Reactive.Fusion/FusionComponents/$component" ] || { echo "[land] name the Fusion component first"; exit 1; }
  while IFS= read -r file; do
    case "$file" in
      "Alis.Reactive.Fusion/FusionComponents/$component/"*.cs|Alis.Reactive.Fusion/PublicAPI/*/PublicAPI.Unshipped.txt) ;;
      "Alis.Reactive.Fusion/FusionComponents/$component/$component.coverage.tsv"|"Alis.Reactive.Fusion/FusionComponents/$component/$component.probe.tsv") ;;
      "tests/Alis.Reactive.Conformance.PlaywrightTests/FusionComponents/$component/"*.cs|tests/Alis.Reactive.Conformance.App/Care/*.cshtml) ;;
      spec/FusionComponents/features.json|spec/FusionComponents/module.md|spec/FusionComponents/audit/*.md|spec/Reference/app.json|spec/Reference/page-doors.json|tests/Alis.Reactive.Conformance.World/Promises.g.cs) ;;
      *) echo "[land] $file needs the full path; run without ALIS_FUSION_TESTS"; exit 1 ;;
    esac
  done < <(git diff --cached --name-only --no-renames)
  scoped_tree=$(git write-tree) || exit 1
  path=fusion
  passed='\[gate\] the Fusion component path: every check passed\.'
  echo "[land] the Fusion component and its consumers: $ALIS_FUSION_TESTS"
else
  path=full
  passed='\[check\] every check passed\.'
  echo "[land] the full path: $other is no Markdown"
  test -f .work/last-run.txt || {
    echo "[land] .work/last-run.txt is missing. At the commit before, run scripts/playwright.sh --all once."
    echo "[land] Then write the line '<run folder> <sha>' to .work/last-run.txt; the run folder is its name under $R."
    exit 1
  }
fi
test -f "$msg" || { echo "[land] no message at $msg"; exit 1; }
paused="$(pgrep -f 'tlc2.TL[C]' | tr '\n' ' ')"
resume() {
  test -n "$paused" && kill -CONT $paused 2>/dev/null
  echo "[quiet] resumed: ${paused:-none}"
}
trap resume EXIT
test -n "$paused" && kill -STOP $paused
echo "[quiet] paused TLC: ${paused:-none}"
bash "$T/gate.sh" "$n" "$path" || exit 1
grep -q -x "$passed" "$W/gate-$n.log" || { echo "[land] the gate did not pass"; exit 1; }
test -z "$(git diff --name-only -- . ':!HANDOFF.md')" || { echo "[land] the gate left unstaged changes:"; git diff --name-only -- . ':!HANDOFF.md'; exit 1; }
if [ "$path" != full ]; then
  python3 -I "$T/stamp.py" "$msg" "$W/stamped-$n.txt" "$path" "$W/gate-$n.log" || { echo "[land] the message could not be stamped"; exit 1; }
else
  read -r last_run last_sha < .work/last-run.txt
  browser=0
  caffeinate -i scripts/playwright.sh --all > "$W/pw-all-$n.log" 2>&1 || browser=$?
  test "$browser" -eq 0 || { grep -E '^\[playwright:result\]' "$W/pw-all-$n.log"; echo "[land] the browser run exited $browser; not committed. Its log: $W/pw-all-$n.log"; exit 1; }
  grep -E '^\[playwright:result\] all ' "$W/pw-all-$n.log" | tail -1
  run="$(command ls -1dt "$R"/[0-9]*/ | head -1)"
  run="${run%/}"
  test "$(basename "$run")" != "$last_run" || { echo "[land] the browser run wrote no new folder"; exit 1; }
  grep -q -E '"label": "all"' "$run/selection.json" || { echo "[land] the newest run is not --all: $run"; exit 1; }
  retired="$W/retired-$n.txt"
  test -f "$retired" || : > "$retired"
  python3 -I "$T/regressions.py" "$R/$last_run" "$run" "$last_sha" "$retired" > "$W/regress-$n.txt"
  cat "$W/regress-$n.txt"
  grep -q -x "no test that passed at $last_sha fails or is gone" "$W/regress-$n.txt" || { echo "[land] the compare with the run before refused the run; not committed"; exit 1; }
  test -z "$(git diff --name-only -- . ':!HANDOFF.md')" || { echo "[land] the browser run left unstaged changes:"; git diff --name-only -- . ':!HANDOFF.md'; exit 1; }
  python3 -I "$T/stamp.py" "$msg" "$W/stamped-$n.txt" full "$W/pw-all-$n.log" "$W/regress-$n.txt" || { echo "[land] the message could not be stamped"; exit 1; }
fi
ALIS_LANDING=1 git commit -q -F "$W/stamped-$n.txt" || { echo "[land] the commit failed"; exit 1; }
if [ "$path" != full ]; then
  [ "$(git rev-parse HEAD^{tree})" = "$scoped_tree" ] || { echo "[land] the committed tree differs from the scoped gate"; exit 1; }
  cp "$W/gate-$n.log" "$W/$path-$(git rev-parse HEAD).log" || exit 1
elif [ "$path" = full ]; then
  printf '%s %s\n' "$(basename "$run")" "$(git rev-parse --short=9 HEAD)" > .work/last-run.txt
fi
git log --oneline -1
lsof -nP -iTCP -sTCP:LISTEN | grep -E 'Alis|dotnet' || true
