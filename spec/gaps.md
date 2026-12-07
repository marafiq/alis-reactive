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
10. **A partial's inputs under a member named apart in JSON on net10.** A partial's view holds its prefix as text
    and no type of the model above it, so its inputs name each step of the prefix by the naming policy alone, and
    `PartialFor` refuses a member whose JSON name differs from that past case (X2.6, D2.4). The owner's choice A
    closes it: the plan carrying each prefix step's JSON name from the view that renders the partial, so such a
    member binds and the refusal goes. The same carrier closes two cases read at the source and not run: a partial
    under a member the app's JSON options leave out sends its inputs under that member's name, which the endpoint
    never reads, and an app whose JSON options read names case-sensitively loses an input under a JSON name that
    differs by case alone. MVC's own `EditorFor` and a prefix an app sets by hand are not refused.
11. **Literal text in a Syncfusion template is read by its engine.** EJ2's `compile`
    (`@syncfusion/ej2-base/src/template.js`, 33.1.45) turns each `${...}` of a template string into JavaScript run
    by `new Function`, and `WebUtility.HtmlEncode` leaves `$`, `{` and `}` as written. The text a view hands to a
    template door goes in as it is: `Text`, `Span`, `Badge`, an `EventButton`'s text, an `Img`'s alt, `Attr`, the
    edit dialog's labels and the text of a select's options, from a list the view passes. Text an app user typed
    reaches it when a view passes stored data to one of those doors, as a select whose option texts are the care
    home's statuses that its staff named: a status named `${...}` runs its script in every browser that opens the
    grid's edit form, read at the source and not run. A row's data, read by `${alisFusionText(data.x)}`, is a value
    when the function runs and is never compiled, so a cell's text does not reach it. It closes with each literal
    written so the engine never reads it, as `$` written `&#36;`, which the browser shows as `$`, then a browser
    test whose option text holds `${`.
13. **A number a component hands as a JavaScript number is held to neither its type's bounds nor wholeness.** A
    number shape's `least` and `most` and an integer's wholeness are read from a text (D3.11); a value the component
    already holds as a number passes as it is (`asNumber` in `Alis.Reactive.Assets/runtime/ValuesAndSources/conversion.ts`).
    A numeric box bound to an `int` that hands 3000000000 or 2.5 sends it, and the endpoint's binder refuses it after
    the request goes, where a typed text past the bounds is refused in the browser. Found in IntegerRangeAndDigits,
    read at the source and not run. It closes with the number held to the shape's bounds and, for an integer, to
    wholeness, as a text is, then a browser test with a component that hands a number past an `int`.
14. **A `decimal`'s and a `float`'s own bounds are not carried.** A fraction's shape carries the double's `least` and
    `most`, so a `decimal` typed 1e29, past ±79228162514264337593543950335, reads a value the endpoint's binder
    refuses, and a net10 `float` typed 1e39 reads 1e39 where the host binds infinity. Found in IntegerRangeAndDigits,
    read at the source and not run. The rounding at a bound differs from an integer's exact digits: a `float`'s text
    just past its largest value rounds back to it, so its bound is the rounding edge, not the largest value. It closes
    with each host's parse of a `decimal` and a `float` at their bounds probed, the bounds those probes read written
    into the shape, and a browser test for each.

15. **A payload member of Int128, UInt128 or Half that markup raises on net10.** A handler reads a payload member
    by the shape `PayloadShapes` names for its type, its lists first and then the start the live form writes
    (`Alis.Reactive/Declarations/PayloadShapes.cs` and `Alis.Reactive/Declarations/Data.cs`), and markup carries
    each member as text (M1.D3). The lists name none of the three, so a nullable Int128, UInt128 or Half member,
    whose start is null, reads as text, and a Half member, whose start is the number 0, takes the integer shape where
    the fractions take their own. A ward's wearable that keeps a resident's skin temperature as a Half of 36.5,
    raised from a reading's button by `Html.Raises`, is read by the integer shape, and a nullable Int128 ledger total
    as text, where Dispatch of the same payload carries a number; read at the source and not run. It closes with the
    three and their nullables on the lists in a net10 file of their own, Half among the fractions, then a browser
    test that raises each from markup.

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

12. **A fresh onboarding run once missed FusionProgressButton's end.** On 2026-12-06 the landing of fixes 10, 13 and 3
   ran `scripts/onboard-fresh.sh` twice on the same slices and tool: the first passed, the second refused with
   "FusionProgressButton refused: the probe input's unraisable differs from the run: end was not raised". Its end
   gesture clicks and waits for `e-progress-active` to leave; the run then settles on calls quiet for 1000 ms. It
   closes when the cause is read in a run that misses it and the probe observes end on every run.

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
