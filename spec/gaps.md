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
6. **A complex component's script alone takes more than five minutes.** The owner's direction of 2026-12-01 asks for
   one component onboarded within five minutes. On 2026-12-10 FusionPivotView's script alone took 1004 to 1152 s and
   FusionGrid's 509 to 549 s, each run with its restore, probe, public API lines and build. FusionPivotView's probe
   alone, 461 to 462 s in a run of every slice, is over five minutes. The public API step, `dotnet format
   analyzers --diagnostics RS0016` in `publicapi.ts`, took 191 to 527 s for FusionChart, FusionRangeNavigator or
   FusionMaps alone and 2090 s for FusionDiagram alone, since PublicApiAnalyzers 5.6.0 scans each line
   PublicAPI.Unshipped.txt holds for each line it reports. Since 2026-12-11 the step formats net48 alone, each line
   outside the run standing in a shipped file while it runs, and writes both hosts' files once at its end: it took
   25.9 s for FusionDiagram, 28.1 s for FusionOverview where it took 73.8 s before, and 282.8 to 401.5 s in three runs
   of every slice beside other runs on the machine, where it took 425 to 452 s before. A run of every slice probes eight
   side by side, the slice whose script names the most gestures first, and took 655 and 658 s, its probe 462.5 and
   461.5 s, where one after another took 3203 s; its probe step lasts as long as FusionPivotView's probe. It closes with
   a script under five minutes for each slice.
24. **An event of a nested EJ2 component has no door.** A nested object that is an EJ2 component, as FusionGrid's
    `DialogObj` is a Dialog, holds addEventListener, and its events are coverage lines: the tool writes an Event door
    on the component alone and a nested class as a JsObject, which `Listen` refuses at compile time, held by
    `Alis.Reactive.Fusion/Onboarding/generate.test.ts`'s "An event gets a door on the component alone, and an event of
    a nested object a coverage line that names why." A door to such a component's events is a new door, the owner's
    design: the component written as an EventedObject with its listening. Not built. It closes with that design built
    and a browser test that listens to one.
34. **SpeechToText's events have no browser test: a press in headless Chromium changes nothing a page reads.**
    FusionSpeechToText is onboarded from a probe page that stands a scripted SpeechRecognition in for the browser's
    (`Alis.Reactive.Fusion/Onboarding/speech.ts`). The conformance browser is headless Chromium, which builds its own
    SpeechRecognition (`@syncfusion/ej2-inputs/src/speech-to-text/speech-to-text.js:310-315`); a press runs
    `handleButtonClick` (:290-299), which sets EJ2's private `isUserInteracted` and `micOn` and calls that
    recognition's start (:446), and the start raises nothing without a speech service. `listeningState`, the button's
    content and the onStart, onStop, onError and transcriptChanged events change only from the recognition's handlers
    (:319, :340, :346, :378) or from `triggerUnSupportedStart` (:423), which runs only in a browser with no
    SpeechRecognition. So no public property a press changes and no event a press raises exists there: OnStart,
    TranscriptChanged and OnStop are reached only by the probe's stand-in, and OnError by nothing; found by the
    ProbeReachesEvery unit. It closes with a speech service in the test browser, or a harness that stands a
    SpeechRecognition in for the conformance page's browser (the owner's decision), and a browser test that presses
    the button and reads what a listen shows.

35. **StockChart has no slice.** Its slice script was probed at 3cb195b40 and refused: legendClick, onZooming,
    pointClick, tooltipRender and noDataTemplate were not raised by its gestures, and it named no reason for them.
    StockChart raises tooltipRender and onZooming only from handlers it sets on the Chart it builds inside it
    (`@syncfusion/ej2-charts/src/stock-chart/renderer/cartesian-chart.js:62-63`, `:87`); why the probe's hover and zoom
    raised neither is not found. The slice script is not kept. It closes with a slice script whose gestures raise each
    of the five, or that names EJ2's line for each a page never hears, and the slice onboarded.
36. **Sankey has no slice.** In Chromium at 3cb195b40, on a page that builds a Sankey of three nodes and two links as
    the probe builds a component, document.elementFromPoint at a node's centre and at a link's centre returns the
    chart's border rect, `<id>_border`, so no pointer gesture raises nodeClick, nodeEnter, nodeLeave, linkClick,
    linkEnter, linkLeave or tooltipRendering; and exportCompleted is declared
    (`@syncfusion/ej2-charts/src/sankey/sankey.d.ts:209`) and raised by no line of sankey.js. The cause is not found,
    and no slice script was written. It closes with the cause found and a slice script whose gestures reach the nodes
    and links.
37. **AccumulationChart has no slice.** Its slice script was refused on both of its runs at 3cb195b40: the first
    because noDataTemplate was not raised and named no reason, the second because a page whose one series holds no
    points and a noDataTemplate threw in EJ2's renderNoDataTemplate as it compiled the template. The slice script is
    not kept. It closes with a slice script whose own page raises noDataTemplate with a template EJ2 compiles, and
    the slice onboarded.

38. **PdfViewer has no slice.** The pinned package ships the files PdfViewer's worker imports from its `resourceUrl`
    (`@syncfusion/ej2-pdfviewer/src/pdfviewer/pdfium/pdfium-runner.js:169`) at
    `@syncfusion/ej2-pdfviewer/dist/ej2-pdfviewer-lib/pdfium.js` and `pdfium.wasm`, and the probe page serves a pinned
    package's folder at the url a slice's `resources` state (`Alis.Reactive.Fusion/Onboarding/page.ts`, `resourceFile`).
    With `@syncfusion/ej2-pdfviewer` imported into `vendor-contract.d.ts`, tsc reports TS2416 at
    `@syncfusion/ej2-pdf/src/pdf/core/security/digital-signature/signature/pdf-cipher-signer.d.ts:76`, in a package eight
    of ej2-pdfviewer's own declaration files import, as `tsc -b Alis.Reactive.Fusion` and
    `tsc -p Alis.Reactive.Fusion/vendor-contract.tsconfig.json` show. The extractor reports only its tsconfig's own
    diagnostics (`Alis.Reactive.Analyzers/Vendors/vendor-contract.mjs:30-31`); the gate that fails is check.sh's tsc -b,
    whose Fusion program takes `vendor-contract.d.ts` through its `**/*.ts` include
    (`Alis.Reactive.Fusion/tsconfig.json`) with skipLibCheck off, so it checks every vendor declaration the contract
    imports, ones no Fusion runtime file imports among them. It closes with the contract's input out of the runtime's
    program, PdfViewer's slice, a page whose app serves the same folder, and its browser test.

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
