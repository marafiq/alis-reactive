#!/usr/bin/env bash
cd "$(dirname "$0")/.." || exit 1
set -u
test "$#" -le 1 || { echo "usage: onboard-fresh.sh [commit]"; exit 1; }
. scripts/toolchain-env.sh || exit 1
commit="$(git rev-parse --verify "${1:-HEAD}^{commit}")" || exit 1
short="$(git rev-parse --short=9 "$commit")"
W=.work/logs
tree=".work/onboard-fresh-$short-$$"
mkdir -p "$W" || exit 1
log="$W/onboard-fresh-$short.log"
: > "$log"
git worktree add --detach "$tree" "$commit" >> "$log" 2>&1 || { tail -5 "$log"; exit 1; }
trap 'git worktree remove --force "$tree" >> "$log" 2>&1' EXIT
(cd "$tree" && npm ci --no-audit --no-fund < /dev/null) >> "$log" 2>&1 || { echo "[onboard-fresh] npm ci failed at $short"; tail -10 "$log"; exit 1; }
for round in 1 2; do
  out="$W/onboard-fresh-$short-$round.log"
  started=$SECONDS
  (cd "$tree" && node Alis.Reactive.Fusion/Onboarding/onboard-all.ts < /dev/null) > "$out" 2>&1
  code=$?
  changed="$(git -C "$tree" status --porcelain | wc -l | tr -d ' ')"
  echo "[onboard-fresh] run $round at $short: $(tail -1 "$out"); exit $code; $changed files changed; $((SECONDS - started)) s"
  test "$code" -eq 0 || { grep -E "refused" "$out" | head -10; exit 1; }
  test "$changed" -eq 0 || { git -C "$tree" status --porcelain | head -10; git -C "$tree" diff > "$W/onboard-fresh-$short-$round.diff"; echo "[onboard-fresh] the change: $W/onboard-fresh-$short-$round.diff"; exit 1; }
done
echo "[onboard-fresh] a fresh checkout at $short onboards every slice twice and changes no file."
