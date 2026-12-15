# Alis.Reactive

Alis.Reactive lets developers author dynamic UI in ASP.NET MVC (.NET Framework 4.8 MVC 5 and .NET 10) with fluent,
fully typed C#. The compiler catches a mistake before the browser does, and defaults mean less typing.

This branch is the rewrite. `spec/` is its design, and `spec/REWRITE.md` is the repository it builds and the 27 units
it builds it in. Read its section 1 first: the layout on one screen, the kinds of proof with their commands, and the
one place of every other answer. Main, the redesign and `poc/` are evidence of features and of the mechanisms the
POCs proved, never the design: the unit that lands a door writes it from its spec lines, and where the rewrite meets
an older line the rewrite's piece is written as its spec states it and the older line gives way.

## How you work

The bar comes before the mechanics: done for a unit is "Spec-first", and each section below is one part of the bar.
The spec is the reference for a door not built, the code and its XML docs for one that is. This file wins, and
`AGENTS.md` is a symlink to it.

Nothing a session reads to resume lives outside the repo (the owner, 2026-11-18).
```bash
scripts/doctor.sh
. scripts/toolchain-env.sh
python3 scripts/open.py
```
Builds, test runs and landings run one at a time under `scripts/one-build.sh <command>`, with a read-only consult beside them (the owner, 2026-11-17).
A change lands by its author, from any worktree, with `scripts/land.sh <message file>`: under the build lock it stages the
work tree, replays it on the tip of origin/feature/rewrite, runs the checks and browser tests the change reaches
(`scripts/affected.mjs` prints them), the independent ones at once, then commits, pushes to feature/rewrite and reads the
remote back. A file no map narrows, the framework among them, takes every check and every browser test.
A fix proves itself by its own tests, and its author lands it (the owner, 2026-12-14, replacing the one-batch rule of 2026-12-13).
CI's jobs run on this Mac and a push spends no GitHub minutes: each landing carries [skip ci] (the owner, 2026-12-13: "run full ci local..donot waste gh buld mins").
Commands on this Mac: zsh stops a command whose glob matches no file, runs a variable holding words as one word, reads
`$name:` as a modifier (write `${name}:`) and ties `path` to PATH; BSD sed's in-place edit takes ''; git grep -E takes no
\b, \s, \d or \w and reads every option before its pattern; `git checkout HEAD -- <path>` restores from HEAD, and
`git checkout -- <path>` from the index; a tool that reads its input is started with < /dev/null.
A script bash is running is never edited; a planted file is restored by cp and touch, since mv keeps the old time.

## Vision: typed access to JavaScript objects

Everything the browser runs (a Syncfusion component, a native input, a plugin, an app service like Toast or Drawer) is a
JavaScript object with properties, methods and events, and the framework gives typed C# access to them through one
fluent API; any member that returns a value is a source wherever the DSL takes one. A component, the framework's own or
an app's, is a consumer: one declaration class that mirrors the object's typed API by its JavaScript names, and one
render helper, on the core's public surface with zero TypeScript runtime changes; one that seems to need a runtime
change means the plan is missing information, and the C# side carries it. The core names no consumer, Fusion and Native
get nothing an app does not, and any developer onboards a component.

## What governs what

- **TLA+ governs every ordering.** Each async lane is a spec under `spec/` that TLC checks, with the mutants that must
  fail (`spec/REWRITE.md`, section 2.6). A lane changes in its spec first; a question a spec answers is decided from it.
  A commit whose piece meets an ordering names the invariants it rests on, and an ordering no spec holds is written as
  one before its door (the owner, 2026-11-13).
- **The schema governs the seam.** C# builders write the plan, a closed grammar of sealed nodes (`spec/Core/schema.md`);
  the view renders it as JSON; the TypeScript contract is generated from the grammar; the runtime executes it and
  invents no behavior the plan does not carry. C# states what a sentence means when the page does not match its
  declaration: a state left to a runtime default is a gap. The runtime
  trusts a framework-generated plan and fails loud only at real boundaries. A new
  behavior is a builder method and the node it writes; a new production is the owner's decision.
- **The map governs where a thing lives.** A meaning has one home, its D line in `spec/Core/DESIGN.md` or its module's
  own under `spec/`.
- **The doors govern the surface,** each public only when an author needs it (`spec/BRIEF.md`).
  A shipped package's surface is its `PublicAPI/<tfm>/PublicAPI.Unshipped.txt`, changed by a reviewed
  diff. Strings stay for text people read, URLs, element ids the developer chose, header names, CSS classes, and
  JavaScript names at the vendor and plugin boundary. Code a door replaces
  is evidence of intent: each throw, guard and default it holds gets a verdict in the replacement.
- **Encapsulation is the heart.** One place owns each concept's data and meaning, internal by default. The grammar's
  nodes are sealed, with `internal` constructors, and developers author through builders. Slices are self-contained:
  duplication between slices beats a shared base class.
- **A defect is prevented on the highest rung that holds it** (`spec/REWRITE.md`, section 1.2): a shape the compiler
  already refuses gets nothing below it, its refused case compiled once to read the compiler's error (the owner, 2026-11-14).

## Spec-first

`spec/BRIEF.md` states the thesis (section 2), the closed principles (section 3) and the stability rules every test
keeps (section 10).
- A unit runs in this order: its spec lines, TLC green with each mutant failing, its Playwright tests written from
  their promises and failing, the code until they pass, each test failing on its planted defect, commit.
- From U3 on every Playwright test stands written and failing, save one that waits on a later unit: a startup call
  that throws until its unit, a host its startup builds, a door or a harness verb it builds, or a fact no spec line
  states; that unit writes it first, failing, before its code (the owner, 2026-11-14). A module's unit writes its pure
  tests from the schema's lines before the half they prove.
- Every unit closes one loop, and each exit is a line a tool printed, read when it printed:
  1. Restate the goal in your own words; a new direction waits for the owner's yes.
  2. Read every file the unit touches, whole, at HEAD, and the rules
     that file states: a line enters a spec file, a rule file or a test only after it is held against each. Before
     an edit, name its row: the spec line, the door, the node it writes, the runtime that executes it, the test.
  3. Decide from the proof in hand: the TLA+ specs, the principles and the owner's decisions. A decision on a
     principle, a closed rule or the scope goes to the owner as one line: what already holds, the one thing a yes
     changes, its cost and risk, then the lead's recommendation (the owner, 2026-11-14), from a design thought through
     whole, its family of cases, alternatives and counts read at the source, never ad hoc (the owner, 2026-11-23).
  4. Change one meaning in one commit, with every place that carries it.
  5. Prove it on the rung that holds it, once: the test first failing
     on its planted defect (`scripts/plant-defect.sh`); a rule by a refused case it reports by name and an accepted case
     one fact away, both kept; a pin by a restore and a run. A failure goes back to 4 twice at most, then research.
  6. The commit says what changed and what did not run; a unit's last commit rewrites where the rewrite stands (`spec/REWRITE.md`, section 4).
- `spec/tools/check.py` and `spec/plants` change in two cases: a check reports wrongly on correct content, or it passes
  a defect met in content. A new check waits for the owner's yes.

```bash
python3 spec/tools/check.py
scripts/playwright.sh --unit U2
```

Behavior is done when a Playwright test proves it in a real browser, and not before: a real gesture and a visible
outcome, on a page a developer would write, found as a user finds it, with no `page.evaluate()` and no read of a
component's object; a build, a typecheck and a module's pure tests are no proof of it.

## Confidence

The confidence of a piece of work is determined, never felt: the result line of the command that proves its kind
(`spec/REWRITE.md`, section 1.2), printed on the committed tree and read when it printed, standing until a fact changes.
Nothing is run twice to feel safer, and nothing waits on a run that gates no unit. A report says what was run, by its
line, and what was not.

## Corrections

A mistake, the lead's or an agent's, is fixed where it is found and wherever its cause is shared. A kind that recurs
is stopped by a tool that refuses it before it runs, as the deny rules and scripts/land.sh's refusals do. A mistake is called
a mistake, never a softer word (the owner, 2026-11-13).

## Sessions

- A session starts and ends at a stable state: every unit pushed, `git ls-remote` equal to HEAD, nothing uncommitted.
  The lead is started with claude inside the lane, ".worktrees/rewrite", so this file and `.claude/settings.json`
  load from the lane. The owner starts a new session and the lead ends none; a
  reply to continue a go or no-go ask is the go, work that needs no answer never waits, and a long run is wrapped in
  `caffeinate`.
- A status is what is completed and what is open in the plan's words, by count, never where a head is; what is open is
  a piece of a unit, never the lead's own checking. Progress is units closed, the open ones before another opens (the
  owner, 2026-11-11, 2026-11-14 and 2026-11-15).
- To begin, and after a compaction: `scripts/doctor.sh` and `spec/REWRITE.md` sections 1 and 4. A claim stands on
  what is run now.

## The team

The lead plans, briefs and reads every change at its source, and its author lands it; an agent's or Codex's answer is a lead, read at
the source. An agent works as lane-worker (`.claude/agents/lane-worker.md`, its standing limits and reply), in a
worktree of its own, and its brief carries the task, the files, what it may run and the reply the lead needs.

## Workflow

- `main` is the trunk and the release line; a release is an annotated `vX.Y.Z[-rc.N]` tag on `main` (`spec/REWRITE.md`, 2.8).
- Every unit lands on `feature/rewrite`; its one pull request ships 1.0 to `main` (the owner, 2026-11-23). Other work
  branches from `origin/main` in a worktree
  (`feature/`, `fix/`, `chore/`): `git worktree add .worktrees/<name> -b feature/<name> origin/main`.
- Syncfusion's pin is the owner's (`node scripts/pin-syncfusion.mjs <version>`).
