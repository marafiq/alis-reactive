# Scars

Each rule here is what a past mistake cost, with its reason. AGENTS.md is how to think; read the section of the area
you act in before you act. A rule a tool already enforces leaves this file.

## Landing

- A change lands by its author, from any worktree, with `scripts/land.sh <message file>`, never by a hand commit or
  push: it holds the build lock, replays on origin's tip, runs what `scripts/affected.mjs` says the change reaches and
  the plants of each promise a changed test names, then commits with [skip ci] and reads the remote back.
- `git status --short` shows only your change before you land, because `land.sh` stages the whole tree.
- Each worktree installs its own `node_modules` with npm ci, because a link to another tree's fails the packages
  check.
- Builds and test runs hold the machine's lock: `scripts/one-build.sh <command>`, because two at once starve each other.
- CI runs on this Mac, because a push spends no GitHub minutes; each landing carries [skip ci].

## Waiting and agents

- A wait is a dispatched task that reports; nothing polls or sleeps on one, because a poll spends a turn on nothing.
- A worker starts no sub-agents unless its brief says so, and runs one pass: the landing's plants step is the run.
- A worker's number reaches the owner only after it is read at its source.

## Shell on this Mac

- zsh stops a command whose glob matches no file, runs a variable holding words as one word, reads `$name:` as a
  modifier (write `${name}:`) and ties `path` to PATH.
- BSD sed's in-place edit takes ''; git grep -E takes no \b, \s, \d or \w and reads every option before its pattern.
- `git checkout HEAD -- <path>` restores from HEAD; a tool that reads its input is started with < /dev/null.
- A script bash is running is never edited, because bash reads it as it runs.

## Spec and checks

- `spec/tools/check.py` and `spec/plants` change only when a check reports wrongly on correct content or passes a
  defect met in content; a new check waits for the owner's yes.
- A rule line lands with a case that shows it changes behavior, because a line no one tested is a guess.

## Sessions and workflow

- Resume with `scripts/doctor.sh`, `. scripts/toolchain-env.sh` and `python3 scripts/open.py`; nothing to resume lives
  outside the repo.
- A session starts and ends with every piece pushed, `git ls-remote` equal to HEAD and nothing uncommitted.
- `main` is the trunk and the release line; a release is an annotated `vX.Y.Z[-rc.N]` tag on `main`. Every unit
  lands on `feature/rewrite`, whose one pull request ships 1.0 to `main`.
- Other work branches from `origin/main` in a worktree (`feature/`, `fix/`, `chore/`):
  `git worktree add .worktrees/<name> -b feature/<name> origin/main`.
- Syncfusion's pin is the owner's (`node scripts/pin-syncfusion.mjs <version>`).
