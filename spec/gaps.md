# Gaps

What the rewrite names and has not built or proved, each with what stands, how it was found and what closes it. A gap
leaves this file with the unit that closes it, or with the owner's decision that takes it out of 1.0 (the owner,
2026-12-04: "lets note as gaps.md"). An unwritten promise is `scripts/open.py`'s.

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
26. **A template callback's answer is set as HTML, and no door encodes it.** EJ2's template engine sets a template
    function's string answer as the inner HTML of what it renders (`@syncfusion/ej2-base/src/template-engine.js`,
    33.1.47), and the summary of each template's Callback door the onboarding tool writes says EJ2 renders the
    answer as HTML. A page whose callback answers with stored text a person typed, a resident's name from the
    server, renders that text as markup; read at the source and not run. Encoding the answer is the owner's
    decision beside gap 11's: a door that encodes the text it answers, or the answer left HTML as its summary says.
    It closes with that decision built and a browser test whose answer holds markup.
21. **A JSON body's `Set` under an input that sends it under a part's condition.** In query and form data the `Set`
    stays, sent where the condition fails (X10.37); in a JSON body the input still drops it, so
    `Json(b => b.Set(x => x.Name, "Ada").When(flag).Then(p => p.Input(x => x.Name, name)))` with `flag` false sends no
    Name. A JSON record holds one value per member, and the literal's JSON form and the input's do not meet for an
    enum. The two choices: one leaf holding the input where the condition holds and the `Set` where it fails, or a
    refusal where the view renders. It closes with the choice built and a browser test failing first.
22. **A source sent into a JSON member that has its own converter.** On net10 a literal is written by the member's own
    `[JsonConverter]` (X9.51), but `Json(b => b.Set(x => x.Due, amount))` from a source sends the live value
    unconverted, which a converter that reads text cannot bind, and is not refused. The two choices: a refusal where
    the view renders, as a source an app's converter writes is refused, or the converter's form carried to the
    browser. It closes with the choice built and a browser test failing first.
27. **A grid's edit select takes a string member alone.** `FusionGridEditTemplates.Select` and the dialog form's
    `Select` take the member as an `Expression<Func<TRow, string?>>` (M21.X43011), so a member whose JSON form is text
    but whose type is no string does not compile under a select: an enum with a string converter, a `Guid`, a
    `DateOnly`, a `char`. Its template compares the row's value with each option's text strictly, so such a member
    would open at the option whose text is its JSON form; a view edits it today with a text field or a string member
    of its own. It closes
    with a select door for such a member, its option values written as the plan writes the member, and a browser
    test that opens it at the row's value.
13. **A number a component hands as a JavaScript number is held to neither its type's bounds nor wholeness.** A
    number shape's `least` and `most`, an integer's wholeness and a `float`'s or `Half`'s `precision` are read from a
    text (D3.11); a value the component already holds as a number passes as it is (`asNumber` in `Alis.Reactive.Assets/runtime/ValuesAndSources/conversion.ts`).
    A numeric box bound to an `int` that hands 3000000000 or 2.5 sends it, and the endpoint's binder refuses it after
    the request goes, where a typed text past the bounds is refused in the browser. Found in IntegerRangeAndDigits,
    read at the source and not run. It closes with the number held to the shape's bounds and, for an integer, to
    wholeness, as a text is, then a browser test with a component that hands a number past an `int`.
14. **A `decimal`'s own bounds are not carried, and net48's `float` midpoints are not read as net48 reads them.** A
    fraction's shape carries the double's `least` and `most`, so a `decimal` typed 1e29, past
    ±79228162514264337593543950335, reads a value the endpoint's binder refuses. A `float`'s and a net10 `Half`'s text
    reads the value of that type nearest its digits, one past the type's largest as `overflow` states (M2.X59002), as net10
    parses it; net48 parses a `float`'s text to a double and rounds that double (`Number.ParseSingle`, read at the source
    and not run), so there a text whose double falls on the midpoint of two floats while its digits do not reads the float
    to even, where the browser reads the float its digits are nearer. Found in IntegerRangeAndDigits and PageReachableReads,
    read at the source and not run. It closes with each host's parse of a `decimal` at its bounds probed, the bounds those
    probes read written into the shape, net48's `float` midpoints read as a probe reads them, and a browser test for each.

15. **A payload member of Int128, UInt128 or Half that markup raises on net10.** A handler reads a payload member
    by the shape `PayloadShapes` names for its type, its lists first and then the start the live form writes
    (`Alis.Reactive/Declarations/PayloadShapes.cs` and `Alis.Reactive/Declarations/Data.cs`), and markup carries
    each member as text (M1.D3). The lists name none of the three, so the whole payload holds none of them as a
    number, and `Html.Raises` refuses each that holds a value where the view renders, naming Dispatch (M1.X56001):
    a ward's wearable that keeps a resident's skin temperature as a Half of 36.5, raised from a reading's button, and a
    nullable Int128 ledger total. Dispatch of the same payload carries a number, and a Half member, whose start is the
    number 0, takes the integer shape where the fractions take their own; read at the source and not run. It closes
    with the three and their nullables on the lists in a net10 file of their own, Half among the fractions, which lifts
    the refusal, then a browser test that raises each from markup.

19. **The schema takes a `set` with no step in its path.** `spec/Core/schema.md` states a `set` takes a `path` of at
    least one step, and no producer writes another: `SetStatement` is sealed with an internal constructor, and each
    door that builds one writes its member as the path's one step (`Members.cs`, `Element.cs`), so no page reaches
    `path: []`, read at the source on 2026-12-06. `SetStatement.Path` in `Alis.Reactive/Schema/Statement.cs` carries
    no minimum, so the schema holds no `minItems` for it. Refusing an empty path there changes the grammar, the owner's choice; it closes with that choice, the
    schema's `minItems: 1` and a pure test of a plan whose `set` holds an empty path, or the line recorded as the
    producers hold it.

20. **No TLA+ spec holds that a page holds its connections after admission.** `start` calls `holds(plan, owner)`
    after the plan's admission and before its slots and handlers, so a refused slot plan holds no stream or hub (X14.17,
    `Alis.Reactive.Assets/runtime/Execution/start.ts`). The browser test of X14.17 proves the order, read at the source on
    2026-12-07, and no spec under `spec/` checks it with its mutant, where an ordering is written as a spec before its
    door. It closes with the order written into `spec/OwnershipAndState/Ownership.tla` with a mutant that holds before
    admission failing TLC.

28. **A grid's sort and filter columns and a board's dialog fields reach EJ2 unnamed.** `Html.FusionGrid` names a field of
    `FusionGridColumns.Of<TRow>().Field` in a column's field, the edit templates and the group, search and aggregate
    settings (M21.X52005), and `Html.FusionKanban` names a field of `FusionKanbanFields.Of<TCard>().Field` in its key
    field and its card, swimlane and sort settings (M21.X1051). EJ2 33.1.47 types `GridSortSettings.Columns`,
    `GridFilterSettings.Columns` and `KanbanDialogSettings.Fields` as object, which a view fills with anonymous objects,
    so a door's field handed there reaches EJ2 as the placeholder text named where the helper renders, which names no
    member of a row or a card. Found by the review at 3a6c8f52e, read at the source and in the vendor's assembly, not run
    in a browser. The cure is typed doors that return a descriptor the helper names, as
    `FusionGridColumns.Sorted(r => r.Member, direction)` and `FusionKanbanFields.DialogField(c => c.Member, type)`, new
    public doors, the owner's call. Against the other way, a Newtonsoft round trip of the slot at render that swaps each
    placeholder by reference: it rests on Newtonsoft keeping each string instance in its tokens and on writing an
    anonymous object's member names as EJ2's own writer does, neither of which the framework states or a probe holds. It
    closes with the doors built and a browser test of a grid sorted and a board's dialog field keyed by them.
29. **MVC 5's filter of the ModelState entries has no browser test.** On net48 `EndpointChecks` adds only an entry
    whose first name is a member MVC 5's own metadata binds on the request's type (D16.4), so a value MVC 5's binder
    refuses for another argument of the action, `page=abc` for an `int page` beside a JSON note, no longer fails the
    note's check. It is built from MVC 5's `ModelMetadataProviders`, with no reflection, and read at the source; the
    conformance app's net48 host runs on Windows alone, and no net48 page sends such an argument. net10's half is
    M8.X49005. It closes with the paged notes page on net48, a button that sends `?page=abc`, and its test failing
    with the filter taken out.

31. **No TLA+ spec holds the order of a subscribe.** D17.3 states that a raise a vendor makes while its subscribe runs
    reaches the listener once the subscribe has returned and the owner holds the listener's removal and its lane, in
    the order raised, that a subscribe that throws or returns no unsubscriber delivers none, and that a method pair's
    unsubscribe takes the listener back once a subscribe's promise settles; D12.8 states that a listen step takes its
    object before it subscribes (M12.X50001, M12.X50003, M12.X57001, M12.X57003, M12.X65002,
    `Alis.Reactive.Assets/runtime/Vendors/listening.ts`, `Alis.Reactive.Assets/runtime/Vendors/callback-properties.ts`). The browser tests of these defects prove it, each caught on
    its plant, and no spec under `spec/` models a subscribe: `Ownership.tla`'s ListenA adds a listener in one step
    and `CallbackProperty.tla` models a callback property alone. It closes with a spec of the method pair whose
    subscribe holds a raise, with mutants that deliver a held raise before the return or before the owner holds the
    removal, drop one, deliver after a throw, or take the object after the subscribe failing TLC.

32. **A typed row read over a list a vendor builder names.** M21.D1 writes the items a view hands a Fusion helper as
    the plan writes them, and the list a build callback hands EJ2's `DataSource` too where the helper's own door names
    an item's members (M21.X52003, M21.X52004); any other builder's `DataSource(object)` reached through the build
    callback stays the vendor's, named by the app's own Newtonsoft settings. A typed read of that list names a row's
    members by the app's System.Text.Json policy (`Alis.Reactive/PathsAndWire/AppJson.cs:33`): `GetDataList<TRow>()`
    or `DataSource<TRow>()` on a list box whose items the build callback set
    (`Alis.Reactive.Fusion/FusionComponents/FusionListBox/FusionListBox.cs:58,163`), or a row read of a grid whose
    columns are named by strings, whose list `FusionGridHtml.cs:20` writes as the plan writes it only when a typed
    field is named. Under an app whose Newtonsoft settings name a member otherwise than its System.Text.Json policy,
    as Newtonsoft's default keeps `ResidentName` where ASP.NET Core's camel case names it `residentName`, the read
    finds no member and reads nothing. Found by the final review's rerun, read at the source and not run. It closes
    with one rendered page of a list box of objects set through the build callback with a typed read, then the list
    written as the plan writes it wherever a typed read can reach it, or that read refused where the view renders.

## The onboarding tool (module 21)

4. **The analyzers for value types, Argument doors and members only the probe saw are not built.** The owner's
   decision of 2026-12-02 puts them in an analyzer unit after the tool; the
   analyzers check each door's member, kind, promise, null and event.
5. **No Syncfusion upgrade has run through the tool.** EJ2 stays at 33.1.47. The decision of 2026-12-02 regenerates
   every slice on a new version through `scripts/pin-syncfusion.mjs`, then "npm ci", which the pin script prints as
   its next step, then `Alis.Reactive.Fusion/Onboarding/onboard-all.ts`, which refuses each slice while the EJ2
   installed is not the pinned one. The pin script moves `Directory.Packages.props` and not the NuGet lock files, and
   a run restores `Alis.Reactive.Fusion` in locked mode, so the lock files take the new pin by
   `dotnet restore Alis.Reactive.slnx --force-evaluate` before the run. None of these has run on a second version.
6. **A complex component takes more than five minutes.** The owner's direction of 2026-12-01 asks for one component
   onboarded within five minutes. On 2026-12-04 FusionGrid's script alone took 465 s, and three runs of
   FusionPivotView's script alone took 1918 s, each run with its restore, probe, public API lines and build; every
   slice in one run took 1223 to 1269 s.
24. **An event of a nested EJ2 object has no door.** The tool writes an Event door on the component alone, and an
    event of a nested object gets a coverage line that names why (`Alis.Reactive.Fusion/Onboarding/invariants.md`).
    At 9e30a7bb4 the slices held 738 Event doors on nested classes, each class written as a JsObject, which `Listen`
    refuses at compile time since it takes an EventedObject. The review at 9e30a7bb4 read
    `pivot.Reactive(p => p.GridSettings.CellSelected, ...)` compiling and stopping at boot, since the runtime asks the
    object for addEventListener (`Alis.Reactive.Assets/runtime/Vendors/listening.ts`), which a nested class extending
    EJ2's ChildProperty does not hold; not run. A nested object that is an EJ2 component, as FusionGrid's `DialogObj`
    is a Dialog, holds addEventListener, and its events as doors are the owner's design: such a component written as
    an EventedObject with its listening, or the coverage lines standing. It closes with that choice built and a
    browser test that listens to one.
25. **A payload's browser event is declared non-null where a public method raises the event with none.** EJ2 passes
    null for a payload's event when a public method raises it, as Rating's reset raises valueChanged
    (`@syncfusion/ej2-inputs/src/rating/rating.js`, 33.1.47), and the probe sees that null only where the slice's
    gesture calls the method. FusionRating's gesture does now, and its
    `EventValue` reads null; `LiveObject<EventObject>(name: "event")` lines with no nullable flag were 43 at
    9e30a7bb4 and are 26 in 19 slices once a nested object's events have no door, and no slice script was read for a
    public method that raises those events. It closes with each such event raised by its public method in its slice's
    gesture and those slices probed again, or the owner's choice that a payload's browser event is always declared
    nullable.
30. **An event a page never hears keeps its door.** The probe listens as a page does, by addEventListener once the
    component is built (M12.D2), and its slice scripts name seven events it never hears, each with EJ2's line:
    Toolbar's beforeCreate, raised by preRender before the toolbar renders
    (`@syncfusion/ej2-navigations/src/toolbar/toolbar.js:233`); PivotView's load, raised by initialLoad as the pivot
    is built (`@syncfusion/ej2-pivotview/src/pivotview/base/pivotview.js:1639`), and its cellClick, raised only
    while the cellClick property holds a handler (`pivotview.js:4536`); Grid's beforePrint and printComplete,
    raised on the print copy, which takes the grid's event properties alone
    (`@syncfusion/ej2-grids/src/grid/actions/print.js:277`); ListView's scroll, whose listener wireEvents adds only
    when a scroll handler is set as the list is built (`@syncfusion/ej2-lists/src/list-view/list-view.js:992-994`);
    and Grid's load, raised as the grid renders. Grid's load has no door, since its payload is untyped; the other six
    keep an Event door with EJ2's declared payload (`FusionToolbar.BeforeCreate`, `FusionPivotView.Load` and
    `CellClick`, `FusionGrid.BeforePrint` and `PrintComplete`, `FusionListView.Scroll`), so a view's listen
    compiles and never runs. Found by the Onboarding unit's probe run at 3a6c8f52e, read at the source and not run in
    a browser. It closes with the tool writing no Event door for an event its slice script names unraisable, a
    coverage line that carries the reason instead, a pure test of that rule, and the six slices regenerated.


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

16. **A text a Guid, TimeOnly, TimeSpan, DateOnly or char cannot hold passes the browser's check, and a page URL read
    of a `TimeOnly` shows it.** `InputShapes` gives these types the text shape their JSON writes, and a text shape's
    conversion refuses no text, so the input's binder message never shows: "bad" typed in a `Guid` or a `DateOnly`
    input, "AB" in a `char` one, or "noon!" in ShiftPlan's `TimeOnly?` Starts, is sent and the endpoint's binder
    answers with its message in a 400, where D16.16 fails such a text first with the binder's message, before the
    request. Found by the review at 514e36923, read at the source and not run in a browser; the `char` and `DateOnly`
    inputs by the final review at 13d541953. What 1.0 does: these inputs are left to the endpoint's message after the
    request, and a page URL read of a `char`, `Guid`, `DateOnly` or `TimeSpan`, or the nullable form of one, is
    refused at build by ALIS045 (M2.X60001) and where the view renders when the build does not see its type, as an
    enum's is (M2.X51004). A page URL read of a `TimeOnly` is not refused:
    X8.27.2 and X8.27.3 compare one read from the URL in a browser, so a text that does not convert reads as itself,
    where N10.7's read takes the member's start; its refusal or its cure is the owner's call. The cure is a new
    production, the owner's call: a text shape that names its type's parser (`char`, one UTF-16 code unit after .NET's
    trim; `Guid`, `DateOnly`, `TimeOnly` and `TimeSpan` as their invariant parse reads them), taken by the input's
    conversion and the page URL read, so D16.7 holds the request back and the URL read keeps the start. It closes with
    that shape built and proved on ShiftPlan's Starts and a page URL read of a `char`.

18. **A `DateOnly` sent in form data sends the day alone.** `SentForms.Scalar` gives `DateOnly` the written wire form,
    so a form body sends 2026-10-27 where D3.9 and `DateWire.tla`'s DateInFormCarriesItsTime send
    2026-10-27T00:00:00, and under th-TH the day alone binds as 1483-10-27 (`probe:core-form-day-calendar`). The
    conformance app's cultures hold no culture whose calendar is not Gregorian, and no browser test reads it; found
    by the review at 514e36923. A `DateOnly` input holds text, and the date wire form writes a `Date`, so the date
    form cannot take it: a day form is a new wire form kind, the owner's call. The two choices: a day wire form that
    writes the held day with T00:00:00 in form data and alone in a query, the recommendation, since RoundLookup's
    query sends the day alone as D3.9 keeps it; or a `DateOnly` input read as a date, so the date form takes it. It
    closes with th-TH among the app's cultures and a test that sends a `DateOnly` in a form under it.

23. **A fresh onboarding run can throw on FusionGrid's batch-edit gesture.** A pointer step on the grid hands its focus
   to `FocusStrategy.setFocusedElement` (`focus-strategy.js:884-899`), which moves it in a `setTimeout` that landed
   23 to 32 ms later in the runs traced, so a key a gesture presses next lands where that queued focus leaves it. The
   column-menu gesture met it: its keys reached the menu on some runs and the header on others, so the gate's fresh run
   at 2e4a6a316 recorded a keyboard columnMenuClick, a keyboard columnMenuClose and a column width "Autofit this column"
   wrote as text where the run before recorded none. It now picks "Autofit all columns" with the pointer, with sorting
   off so its header click starts no refresh, and beforeCustomFilterOpen turns sorting off for the same reason; two Grid
   probes then gave byte-equal records. beforeBatchSave still presses Escape after Add, which a traced run pressed on
   the Add button before the focus queued for the added row's input moved; run 10 times with eight pages at once, 5 runs
   threw "Cannot read properties of undefined (reading 'writeText')", as `Selection` answers Escape with
   `navigator.clipboard.writeText` (`selection.js:3943-3946`), which the probe page, served over http, lacks. It
   closes when the batch-edit gesture presses no key the queued focus can move, and the probe gives one record on every
   run.
