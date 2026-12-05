# Gaps

What the rewrite names and has not built or proved, each with what stands, how it was found and what closes it. A gap
leaves this file with the unit that closes it, or with the owner's decision that takes it out of 1.0 (the owner,
2026-12-04: "lets note as gaps.md"). An unwritten promise is `scripts/open.py`'s, and the process's own queue is
`HANDOFF.md`'s.

## The framework

1. **An object held as a dictionary's value in a JSON body on MVC 5.** MVC 5 binds a JSON body by C# names, so the
   framework refuses, where the view renders, an object a JSON body sends whose member has a JSON name that differs
   from its C# name past case, at any depth of its objects and lists (X9.48, D9.7). No probe has read how MVC 5 binds
   a dictionary's values, and the refusal does not reach a member of an object held there. net10 binds by JSON names.
   It closes with a net48 probe of MVC 5's dictionary binding, then the refusal extended to it or the binding recorded.
2. **Tracing's console printing has no browser test.** `ReactiveTracing.Console`, off by default, prints each span a
   traced page ends to the browser's console. `tests/Alis.Reactive.ModuleTests/Tracing/WhenARenderIsTraced.cs` reads
   the plan carrying it; no browser test reads the console with it on or off. The console harness is one of U7's open
   pieces, out of 1.0 (the owner, 2026-12-03), and this gap goes with them.
3. **The MVC 5 fresh app's build test does not run on this Mac.**
   `tests/Alis.Reactive.ArchitectureTests/WhenAConsumerAppIsBuilt.cs` builds it with msbuild and "-tl:off", which the
   Mac's msbuild refuses; CI's Windows job runs it. It is a limit of this machine, not of the product.

## The onboarding tool (module 21)

4. **The analyzers for value types, Argument doors and members only the probe saw are not built.** The owner's
   decision of 2026-12-02 in `spec/FusionComponents/decisions.md` puts them in an analyzer unit after the tool; the
   analyzers check each door's member, kind, promise, null and event.
5. **No Syncfusion upgrade has run through the tool.** EJ2 stays at 33.1.47. The decision of 2026-12-02 regenerates
   every slice on a new version through `scripts/pin-syncfusion.mjs` and
   `Alis.Reactive.Fusion/Onboarding/onboard-all.ts`; neither has run on a second version.
6. **A complex component takes more than five minutes.** The owner's direction of 2026-12-01 asks for one component
   onboarded within five minutes. On 2026-12-04 FusionGrid's script alone took 465 s, and three runs of
   FusionPivotView's script alone took 1918 s, each run with its restore, probe, public API lines and build; every
   slice in one run took 1223 to 1269 s.
7. **FusionPivotView's probe record changed between two runs.** Of six full runs in fresh checkouts on 2026-12-04, the
   second run at 786fc1d45 rewrote
   `Alis.Reactive.Fusion/FusionComponents/FusionPivotView/FusionPivotView.probe.tsv` with the slice's counts of
   doors, skips, nested classes and enums unchanged; the other five, and three runs of the slice alone, changed no
   file. The diff was not kept, and `scripts/onboard-fresh.sh` keeps one since. Its cause is not read.

## The browser tests

8. **The measured waits predate the move-in pages.**
   `tests/Alis.Reactive.Conformance.PlaywrightTests/Harness/measured.json` holds a 740 ms action wait and a 704 ms
   navigation wait, four times the slowest steps of 499 core tests measured on 2026-11-18; the move-in tests came from
   2026-11-20 on, and a full run holds 1167 tests. A click into the move-in page waits for that page's load inside
   the action wait: in M9.X265's passing run alone on 2026-12-04 the click took 372 ms of the 740, and its two loads of
   the page 336 ms and 228 ms of the 704. M9.X265 failed there, "Timeout 740ms exceeded" at that click, in two of the
   local full runs of 2026-12-03 and in CI's hosts job at a1963567a, and M9.X120 once at a click. It closes with the
   waits measured again over the tests a run holds now (`scripts/playwright.sh --measure`).

## Validation

9. **A text a list's one-value item cannot hold shows no message.** A browser check names a bound scalar for each
   one-value member whose shape is not text, a rule or none (D16.7, fix 4 of `spec/HIGHEST-PRIORITY.md`), and none
   for an item of a list of one-value items. On LeastDoseRound, "12a" typed in Amounts[0], an item of a `List<int>`,
   is dropped with no message: the registration's walk names no scalar there, and no browser test reads it. A
   `BoundScalar`'s message is fixed text before and after the typed text, and the validator names the item
   "Amounts[0]", so a message per index is a new production, the owner's call. The two choices: a scalar whose
   message carries the item's index, or one message that names the list. It closes with each host's binder message
   for Amounts[0]=12a probed first (the recommendation), then the owner's choice built and proved.
