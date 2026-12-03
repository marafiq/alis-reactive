# The browser tests' harness

What every module's tests use; the project's own standard is `tests/Alis.Reactive.Conformance.PlaywrightTests/CLAUDE.md`.

- `measured.json` holds what 20 green runs measured: the budget of one test, four times the slowest test,
  and the two waits, each four times the slowest step of its kind, a navigation's and every other step's. The runner
  writes it (`--measure`) and fails a run that holds a test over the budget. `Waits.cs` sets the waits on
  every browser context and on every expectation, so a test sets no wait of its own; in a measured run it sets none
  and records each step from Playwright's trace. The file also holds the count of tests a run takes at once, which
  `--measure-parallelism` measures: 20 runs at each of 1, 2, 4 and 8, and a count above one is kept only when its
  runs are green and took no more than the runs at one divided by 1.6. Fixtures run beside each other at that count,
  a fixture's tests one after another, and the budget is measured at it. A hand never edits the file: the runner
  refuses a budget or a wait that is not four times what it measured, a count its wall times do not keep, and a
  budget measured at another count. A Fusion fixture's page loads EJ2's whole script, so its budget and its waits are
  the file's fusion block, the same fields measured over the Fusion fixtures' tests alone, which `Waits.cs`
  sets for a `FusionFixture` and the runner reads its tests against; the core's stay what the core's tests took. A
  measurement writes the fusion block when every test it selects is a Fusion fixture's, the core's when none is, and
  refuses a selection that mixes them before it runs (the lead, 2026-11-17).
