#!/usr/bin/env bash
cd "$(dirname "$0")/.." || exit 1
set -u
test "$#" -eq 0 || { echo "usage: push.sh"; exit 1; }
branch="$(git branch --show-current)"
test -n "$branch" || { echo "detached HEAD; no push"; exit 1; }
test "$branch" != main || { echo "main is refused; no push"; exit 1; }
test -f .work/attribution.txt || { echo "[push] missing .work/attribution.txt; write the two attribution lines there"; exit 1; }
python3 -I -B - <<'ATTRIBUTION' || exit 1
from pathlib import Path
lines = Path(".work/attribution.txt").read_text().splitlines()
assert len(lines) == 2 and all(lines), ".work/attribution.txt must hold two attribution lines"
ATTRIBUTION
W=.work/logs
mkdir -p "$W" || exit 1
checked="$(git rev-parse --short=9 HEAD)"
log="$W/spec-check-$checked.log"
test -z "$(git status --porcelain --untracked-files=no -- . ':!spec/STATE.json')" || { echo "tracked changes beside STATE; no push"; exit 1; }
remote_ref=$(git ls-remote origin "refs/heads/$branch") || exit 1
remote=$(printf '%s\n' "$remote_ref" | cut -f1)
if python3 -I -B scripts/state.py --scoped-ready "$remote"; then
  git diff --quiet HEAD -- spec/STATE.json || { echo "scoped push requires the last checked STATE"; exit 1; }
  pr=$(gh pr view "$branch" --json state,baseRefName,headRefOid --jq '[.state,.baseRefName,.headRefOid] | join(" ")') || exit 1
  [ "$pr" = "OPEN main $remote" ] || { echo "scoped push requires the open rewrite PR at the remote parent"; exit 1; }
  git push origin "HEAD:refs/heads/$branch" || exit 1
  test "$(git ls-remote origin "refs/heads/$branch" | cut -f1)" = "$(git rev-parse HEAD)" || { echo "remote differs after the scoped push"; exit 1; }
  echo "pushed $checked; remote equals HEAD"
  exit 0
fi
git diff --quiet -- spec/STATE.json && { echo "no local full check wrote STATE at $checked; no push"; exit 1; }
grep -qx "spec check at $checked: 40 of 40 checks pass" "$log" || { echo "full spec check did not pass at $checked; no push"; exit 1; }
git push origin "HEAD:refs/heads/$branch" || exit 1
test "$(git ls-remote origin "refs/heads/$branch" | cut -f1)" = "$(git rev-parse HEAD)" || { echo "remote differs after the content push"; exit 1; }
git add spec/STATE.json || exit 1
{
  printf 'spec: STATE at %s\n\n[skip ci]\n\n' "$checked"
  cat .work/attribution.txt
  printf '\n'
} > "$W/message-state-$checked.txt"
ALIS_LANDING=1 git commit -q -F "$W/message-state-$checked.txt" || { echo "STATE commit refused"; exit 1; }
git push origin "HEAD:refs/heads/$branch" || { echo "STATE push refused"; exit 1; }
test "$(git ls-remote origin "refs/heads/$branch" | cut -c1-40)" = "$(git rev-parse HEAD)" || { echo "remote differs after the STATE push"; exit 1; }
echo "pushed $checked and $(git rev-parse --short=9 HEAD); remote equals HEAD"
