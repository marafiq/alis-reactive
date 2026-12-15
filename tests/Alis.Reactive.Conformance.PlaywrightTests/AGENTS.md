This file holds at most 60 lines: a new line replaces an old one.

# The browser tests

Each test proves one promise of `spec/` in a real browser, on a page a developer would write, found as a user finds
it. The rules TEST001 to TEST013 (`tests/Alis.Reactive.TestRules`) refuse at build what they can of this file, and
`spec/BRIEF.md` section 10 holds the stability rules.

## A slice

- A folder here mirrors its slice of the conformance app: its tests, their fixtures and its `mutants.jsonl` sit
  together, and a change to the slice reaches its own tests alone.
- Nothing moves to a shared base, a helper or Harness; duplication between slices beats a shared base class.
- One world per test: its own page, its own data and its own server state.

## A test

- carries the one promise it proves: `[FailsFor(Promises.X)]` on a `[Test]`, or a `[TestCase]` row whose first
  argument is its Promises constant, one row a promise (TEST012, TEST004).
- performs a real gesture, a click, a key or typing, as a user does (TEST013); no `page.evaluate()` and no read of a
  component's object.
- waits for the state it names, never for time (TEST003); the server decides when an async thing happens, and the
  test triggers it with a gesture.
- expects, before its next gesture, the state that gesture waits on: a list or popup it opens or closes, a key's move
  through a list, or a server answer the next gesture reads. Playwright's own wait for an actionable element covers
  the rest, so no other gesture takes an expectation for its own sake.
- states a component's whole visible state in one hand-written inline aria snapshot, not one expectation a part.
- asserts literal outcomes read from the meaning, never copied output or call counts (TEST007, TEST009); a page by its
  whole text (TEST008); what is present (TEST010). Only the test asserts (TEST011).
- has no branch and no loop (TEST005), and is never skipped, repeated or ordered (TEST004).
- references only what a test takes (TEST001) and the listed Playwright members (TEST002).

## Its mutant rows

- Each promise a test carries has a row in the `mutants.jsonl` beside it, one JSON object a line:
  `{"id", "test", "file", "replace", "with"}`, the planted form of the promise's defect line in shipped code, never in
  the conformance app.
- `scripts/mutants.sh --check --rows <file>` reads that each row's text is found once, and
  `scripts/mutants.sh --rows <file>` plants each row in a throwaway tree and prints "[mutants] N rows, C caught, E escaped".
- `scripts/land.sh` refuses a changed test whose promise has no row, and runs the rows of every changed test.

## Running

- `scripts/playwright.sh <folder or fixture>`, `--test <constant>`, `--feature M<n>.F<n>` or `--all`, with
  `--repeat <n>` for a stability run; never `dotnet test` on this project.
- Its result is the line "[playwright:result] ... N selected, N ran, N passed, 0 failed", read when it printed.
- `scripts/plant-defect.sh --test <constant> --in <file> --replace <text> --with <text>` proves one test fails on
  one planted defect and restores the file.
