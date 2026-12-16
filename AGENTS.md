This file holds at most 100 lines: a new line replaces an old one. It is how to think here; SCARS.md holds the rules.

# Alis.Reactive

Alis.Reactive lets developers author dynamic UI in ASP.NET MVC (.NET Framework 4.8 MVC 5 and .NET 10) with fluent,
fully typed C#. The compiler catches a mistake before the browser does, and defaults mean less typing. This branch is
the rewrite: `spec/` is its design, and `spec/REWRITE.md` section 1 holds the layout, the kinds of proof and where
every other answer lives. Main and the redesign are evidence of features, never the design.

## What matters, in order

1. A result the owner can trust: a test proves what a user sees in a real browser, and a red run means a real defect.
2. Proof a tool printed on the committed tree, read when it printed; never a summary of it.
3. Speed: a change runs only what it reaches, and lands once.
4. Tokens: the smallest context and the fewest agents that do the work.
When two pull apart, the higher one wins.

## The system you work in

- One Mac runs everything. Builds, tests and landings take one build lock in turn, so a failed landing costs every
  waiting change 15 to 25 minutes.
- Each worktree runs its own copy of the scripts, the rules and `node_modules`. Origin's tip moves while you work,
  and `scripts/land.sh` replays your change onto it.
- What a folder ignores is written beside it: removing a folder can turn its build output into new files.
- Shared state is the lock, origin, the archive, and anything linked between worktrees; a link makes one tree's state
  another tree's failure.
- An agent's reply, a check's summary and your own memory are leads. Evidence is a command you ran and the commit
  body `land.sh` writes.
- The framework's six folders are frozen. Work happens in the tests, the conformance app, the spec and the scripts.
- A slice owns its page, data, tests and mutant rows, so a change to it reaches only it; a shared base or helper
  makes every slice pay for one.

## Before you act

Think one level above the step you are about to take:
1. Name the outcome the step serves and the line a tool will print when it is done.
2. Name what else reads, runs or shares what you change: other worktrees, the lock, the checks, origin's tip, the
   next session.
3. Name the two likeliest ways the step fails there, and check both first.
4. Take the smallest step a tool can prove, then read its line.
A step that skips this is a guess, and a guess here costs a landing. The rules in SCARS.md are what past guesses cost;
read the section of the area you act in before you act.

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

## Reporting

Confidence is the result line of the command that proves the work's kind. A report gives what ran by its line and
what did not, and it reports finished work. Mistakes, corrections, open items and call-outs are signs of sloppy work:
check at the source before reporting (the owner, 2026-12-15). A mistake is fixed at its cause, and a kind that recurs
becomes a tool that refuses it.

## Landing

Whoever does the work lands it: write the title, what changed and what did not run in a message file, then run
`scripts/land.sh <file>`. It takes the build lock, replays the change onto origin's tip, runs what the change
reaches and pushes. Never commit or push by hand. A review is asked one stated question, never to catch unfinished work.
