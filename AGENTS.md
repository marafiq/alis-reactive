This file holds at most 100 lines: a new line replaces an old one. Claude reads it through CLAUDE.md, Codex directly.

# Alis.Reactive

Alis.Reactive lets developers author dynamic UI in ASP.NET MVC (.NET Framework 4.8 MVC 5 and .NET 10) with fluent,
fully typed C#. The compiler catches a mistake before the browser does, and defaults mean less typing.

This branch is the rewrite. `spec/` is its design, and `spec/REWRITE.md` is the repository it builds and the 27 units
it builds it in; its section 1 holds the layout, the kinds of proof with their commands, and the one place of every
other answer. Main and the redesign are evidence of features, never the design: where the rewrite meets an older line,
the rewrite's piece is written as its spec states it and the older line gives way.

## Vertical slices

A slice folder owns its page, its data, its tests and its mutant rows, and a change reaches only its slice. A test
project's folder mirrors its app's: a slice's tests, fixtures and `mutants.jsonl` sit beside each other, and nothing
moves to a shared base, a helper or Harness. Duplication between slices beats a shared base class.

## How you work

- Resume with `scripts/doctor.sh`, `. scripts/toolchain-env.sh` and `python3 scripts/open.py`, all in the repo.
- Builds, test runs and landings hold the machine's build lock: `scripts/one-build.sh <command>`.
- A change lands by its author, from any worktree, with `scripts/land.sh <message file>`. Under the lock it stages,
  replays on origin/feature/rewrite's tip, runs what `scripts/affected.mjs` says the change reaches, the plants of
  each promise a changed test names, then commits with [skip ci], pushes and reads the remote back. Nothing is
  committed or pushed by hand.
- A wait is a dispatched task that reports; nothing polls or sleeps on one.
- Commands on this Mac: zsh stops a command whose glob matches no file, runs a variable holding words as one word,
  reads `$name:` as a modifier (write `${name}:`) and ties `path` to PATH; BSD sed's in-place edit takes ''; git grep -E
  takes no \b, \s, \d or \w and reads every option before its pattern; `git checkout HEAD -- <path>` restores from HEAD;
  a tool that reads its input is started with < /dev/null. A script bash is running is never edited.

## Vision: typed access to JavaScript objects

Everything the browser runs (a Syncfusion component, a native input, a plugin, an app service like Toast or Drawer) is a
JavaScript object with properties, methods and events, and the framework gives typed C# access to them through one
fluent API; any member that returns a value is a source wherever the DSL takes one. A component, the framework's own or
an app's, is a consumer: one declaration class that mirrors the object's typed API by its JavaScript names, and one
render helper, with zero TypeScript runtime changes. The core names no consumer, Fusion and Native get nothing an app
does not, and any developer onboards a component. The six framework folders are frozen (owner, 2026-12-13).

## What governs what

- **TLA+ governs every ordering.** Each async lane is a spec under `spec/` that TLC checks, with the mutants that must
  fail; a lane changes in its spec first, and a commit whose piece meets an ordering names the invariants it rests on.
- **The schema governs the seam.** C# builders write the plan, a closed grammar of sealed nodes (`spec/Core/schema.md`);
  the runtime executes it and invents no behavior the plan does not carry. A state left to a runtime default is a gap.
- **The map governs where a thing lives.** A meaning has one home, its D line in `spec/Core/DESIGN.md` or its module's.
- **Encapsulation is the heart.** One place owns each concept's data and meaning, internal by default; the grammar's
  nodes are sealed, with `internal` constructors, and developers author through builders.
- **The doors govern the surface,** each public only when an author needs it (`spec/BRIEF.md`); a shipped package's
  surface is its `PublicAPI/<tfm>/PublicAPI.Unshipped.txt`.
- **A defect is prevented on the highest rung that holds it** (`spec/REWRITE.md`, section 1.2): a shape the compiler
  already refuses gets nothing below it.

## Spec-first

`spec/BRIEF.md` states the thesis (section 2), the closed principles (section 3) and the stability rules every test
keeps (section 10).
- A unit runs in this order: its spec lines, TLC green with each mutant failing, its Playwright tests written from
  their promises and failing, the code until they pass, each test failing on its planted defect, commit.
- Every piece of work closes one loop, and each exit is a line a tool printed, read when it printed:
  1. Restate the goal; a new direction waits for the owner's yes.
  2. Read every file the change touches, whole, at HEAD, and the rules it states.
  3. Decide from the proof in hand. A decision on a principle, a closed rule or the scope goes to the owner as one
     line: what holds, what a yes changes, its cost and risk, and a recommendation.
  4. Change one meaning in one commit, with every place that carries it.
  5. Prove it once on the rung that holds it: a test failing on its planted defect, a rule by a refused and an
     accepted case. A failure goes back to 4 twice at most, then research.
  6. The commit says what changed and what did not run.
- `spec/tools/check.py` and `spec/plants` change only when a check reports wrongly on correct content or passes a
  defect met in content. A new check waits for the owner's yes.

Behavior is done when a Playwright test proves it in a real browser: a real gesture and a visible outcome, on a page a
developer would write, found as a user finds it, with no `page.evaluate()`. A build and a typecheck prove no behavior.

## Confidence

Confidence is the result line of the command that proves the work's kind, printed on the committed tree and read when
it printed. A report says what ran, by its line, and what did not. A rerun means the scope or the done line was wrong.
A mistake is fixed where it is found and wherever its cause is shared; a kind that recurs is stopped by a tool that
refuses it before it runs, as the deny rules and land.sh's refusals do. Mistakes, corrections, open items and
call-outs are signs of sloppy work: work is checked at its source before it is reported (the owner, 2026-12-15).

## The team

The lead plans, briefs and reads every change at its source; its author lands it, and an agent's answer is a lead
until read at the source. A brief is at most 20 lines: the task, the base, the folders it owns, the done lines a tool
prints, and the reply. One brief is one landable piece. A review or a judge is asked one stated question, never to
catch unfinished work.

## Workflow

- A session starts and ends with every piece pushed, `git ls-remote` equal to HEAD and nothing uncommitted. A status
  is what is completed and what is open, by count, in the plan's words.
- `main` is the trunk and the release line; a release is an annotated `vX.Y.Z[-rc.N]` tag on `main`. Every unit
  lands on `feature/rewrite`, whose one pull request ships 1.0 to `main`.
- Other work branches from `origin/main` in a worktree (`feature/`, `fix/`, `chore/`):
  `git worktree add .worktrees/<name> -b feature/<name> origin/main`.
- Syncfusion's pin is the owner's (`node scripts/pin-syncfusion.mjs <version>`).
