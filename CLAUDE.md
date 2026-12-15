@AGENTS.md

For Claude Code in this lane:
- The lead is started with claude inside the lane, so this file and `.claude/settings.json` load from it.
- A worker is the lane-worker agent (`.claude/agents/lane-worker.md`), in a worktree of its own.
- The settings' deny rules refuse an edit under the six frozen folders and a read of a credential file.
- A wait ends the turn, and the finished task's notification starts the next; the Poll tool is never called.
