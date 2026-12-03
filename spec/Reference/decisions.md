# Decisions: the conformance app

A file no module owns, named by `spec/CLAUDE.md` with every decisions file. A new entry is written at the top. Each
entry dated 2026-12-02 or before stands word for word as `spec/CLAUDE.md` held it at 261fe87bc, in the order it had
there; where one says "above", "below", "here", "this file" or "this section", it means that file as it stood then.

- The owner, 2026-11-09, in plain words: "Write a TS custom component with all the complex features, framework has
  the ability to onboard and use that component to behavior test the framework where tests stay stable and catch
  real issues." It is BRIEF.md's native reference: a TypeScript component the framework writes as an app writes one,
  onboarded only through the core's public surface (its own vendor data, `alis:mount`), holding every conformance
  cell, and replacing the 16 partial components of today's framework test app. Framework behavior is proven on it
  once per cell, FusionMultiSelect proving that a real vendor's contract onboards the same way (the owner's choice
  over two custom components). The owner's examples, "promise in payload, or a async method 3 level deep in complex
  pay load", and every payload door the POCs proved are cells (BRIEF.md section 8). With the owner's
  yes, a shipped slice's proofs cover only what its declaration adds (its members' names and shapes, its browser
  facts, its own defects) and never re-prove a cell through another slice.
- The owner, 2026-11-10, confirming the reference component (verbatim in `spec/NOTES.md`): the framework is held stable at
  several levels, the analyzers as a harness and the browser tests. The browser tests run on one custom TypeScript
  component whose features are wide enough to cover the surface of every feature the framework supports: each
  variation at the sizes that show its rule (a payload walked one level, then two), with TLA+ carrying the rest, so no
  test is bound by a vendor's speed or limited by its capability. Syncfusion's onboarding is proven by one component,
  FusionMultiSelect, exercising the same kinds of features on its own members and what it brings of its own. The
  custom component's name says it covers the framework's features, never a domain word such as a ward: the owner took
  ConformanceComponent, the component the conformance matrix runs on, the same day.
- The owner, 2026-11-10, on the conformance app (verbatim in `spec/NOTES.md`): ConformanceComponent tests the surface of
  invoking a JavaScript object in all its variations, and the HTTP and partials lifecycles need more, so the browser
  tests run on one conformance app built from several components, some of them Syncfusion's, that covers 100% of the
  framework's features. It is a common-sense app, whose screens, hierarchy and behavior read as a real app's, its
  feedback loop fast and in a real browser, and the TLA+ specs' actions list the variations it exercises.
- The owner, 2026-11-10, yes to the care home app (verbatim in `spec/NOTES.md`), with the quality bar held on its test
  data: no test is false confidence, brittle or slow, since those breed one-off hacks and the quality falls, as on main.
  Before the rewrite, a plan for test quality, repeatability and shards, and the exact solution structure, its tools,
  the TLA+ specs and the folder hierarchy as vertical slices, with the 10,000-foot view, so the rewrite starts equipped.
- The owner, 2026-11-10: no relying on Syncfusion to cover the framework, the trap main fell into. A core module's
  browser test runs on ConformanceComponent, native inputs and the app-level objects, never through a Syncfusion
  component; a Syncfusion component on a care home screen is tested only by its own slice's tests, which prove what its
  declaration adds. The app's check refuses a core module's test whose screen part is a Fusion slice.
- The owner, 2026-11-10: two custom components show the framework onboards any vendor that follows its rules: a second
  joins ConformanceComponent with vendor data different in every part (where its object lives, how it subscribes and
  unsubscribes, what a listener receives), beside FusionMultiSelect, Syncfusion's real vendor. The tests are vertical
  slices too, each in its module's folder and named for its behavior, so the test tree never becomes the next fight.
- The lead, 2026-11-10, within the owner's two components: a declaration carries one vendor, so the conformance
  library is six declarations, and between them they hold every kind of D17.3's closed sets: ConformanceComponent (a
  path from its element, a method pair), ConformancePeer (the component its payloads hand over, with an element path),
  ConformanceElement (the custom element that is its own object, ComponentVendor.Native), ConformanceRegistered (a
  plugin lookup, the pair on and off), ConformanceStore (a returned unsubscriber) and ConformanceCallbacks (callback
  properties, and a payload read by argument position). A test of a vendor kind runs on the declaration that holds it;
  the app check refuses a kind no placed test reaches, and counts no Syncfusion declaration toward it.
- The lead, 2026-11-12, where two lines of the plan meet: U3 writes every screen's view, and U13's paragraph lands
  the conformance library's declarations with the doors that reach them. A view that holds a component does not
  compile without its declaration, so U3 writes each declaration's C#, member for member from
  `spec/Reference/native.json`, with the app's data classes and enums its members name, and U13 writes its
  TypeScript, builds the doors and turns its cells green. A payload is a class of its own beside its component,
  since native.json names it as its event is named and C# refuses a nested type of a member's name; a type one
  component reaches sits in that component's folder, and one several reach sits in
  `tests/Alis.Reactive.Conformance.App/Components`. `Field` and
  `Field<TValue>`, M11.F1's types, are declared in `Declarations` with `Field.Of`; the redesign's public `Name` is
  not, since M11.X2 gives the name to the app's options, known where the view renders. The owner can overrule each.
- The lead, 2026-11-12, on the three callback cells of event.poc15, whose promises set an answer that joined an
  item's name and a literal: no door joins text, the grammar's operators hold no join, and no line names the
  capability, so the sentence could not be written. The promises are reworded to an answer that reads a source
  alone, `item => item.Name`, as every other answer sentence of the spec does (D17.12), and the lines they read
  are restated to match: the held line reads "Held: acted for One". A door that joins text is a new production
  and waits for the owner's word; nothing is built toward it. The owner can overrule the rewording.
- The lead, 2026-11-12, on three source cells, source.PropertySet, source.WriteOnlySet and source.MethodArgument,
  whose promises set a text without null from the component's Value, a nullable text: the compiler refuses the
  sentence (CS8620, which D7.3 and N18.14 keep an error), and D7.3 names the cure, so each promise reads the
  value through `IfNull("none")`. The position still receives the component's member. The owner can overrule it.
- The lead, 2026-11-12, on four promises of the bench's requests that stated what the design does not: three
  wrote a query's key in lower case, where D2.5 makes a key the member's C# name, so each reads `?Code=` and
  `&Day=`; and http.whileLoading's opposite stopped the request "in its guard" with the heading unchanged, where
  D10.23 runs a request's WhileLoading before its guard, so the opposite is a request whose argument stops when
  it is read. The owner can overrule each.
- The lead, 2026-11-12, on the cell source.MatchesPattern, whose promise read the pattern from the component:
  D7.5 gives `Matches` a literal pattern alone and X7.4 puts a source there on the type rung, so no sentence
  writes it. The cell is refused by the type, as the matrix's two cells ALIS032 refuses are refused at build: it
  keeps its row of `spec/Reference/matrix.json` with D7.5 and X7.4, and holds no promise, no placement and no
  browser test. The text `Matches` tests is a condition's left operand, which source.ConditionLeft proves. The
  bench places ninety-eight cells. The owner can overrule it.
- The lead, 2026-11-12, on the cell http.beside.hidden, whose promise read the form data as it leaves the page:
  `Inputs(container)` on a request with a body sends its inputs as multipart, whose text holds a boundary the browser
  makes, so no test reads it whole as a literal. The promise reads what the endpoint bound, which the page shows: the
  test app's batch notes endpoint answers the batch and the code, and shown reads "B-2026-11-10: a-1". The conformance
  component is an input by `spec/Reference/native.json`'s `input`, so its declaration is an `IInputComponent`, and a
  second render helper renders it for a field. The owner can overrule it.
- The lead, 2026-11-12, settling what three forks read into while writing twenty refusal pages, each form fixed
  by its test. A message is its X line's text with each placeholder filled as the view writes the thing: `{term}`
  is the lambda's body ("d.Seal == seal"), `{member}` and `{read}` a lambda's path ("d.Seal", "owed.Due"),
  `{value}` the view's own expression ("Model.Cover.Name"), `{type}` the C# keyword ("decimal"), `{view}` the
  view's path from the app's root, unquoted, and `{cause}` and `{base}` the words D6.12 lists ("the app's options"
  for a list the server wrote). A list a refusal page's lambda reads is a response body of the page's own
  endpoint, so its base is the app's. X6.48's sentence is written `(int)none!`, since CS8629 stays on a value the
  view holds (D6.14). X14.5's promise named its model in the redesign's test app; it names the conformance
  app's namespace now, and five more promises of module 7 that name that app are corrected as their tests are
  written. An endpoint a test names is a constant of the world contract (`RefusalEndpoints`, a part a module); one
  only its page names is a constant beside its controller. M1.X8's and M1.X9's messages are the redesign's whole
  text, as their lines say, and name `p.Dispatch`, where the rewrite's locked parameter name is `pipeline`: the
  wording is the owner's, put in the handoff. The owner can overrule each.
- The lead, 2026-11-12, landing seven more refusal pages, a fork's work, with one correction of the conformance
  library. X4.13 refuses a path past a member its own converter writes, "`[JsonConverter]` on the member", and D4.2
  gives a converter on the member's type another refusal; the library carried `ConvertedSpot`'s converter on the
  type, so X4.13's pages would have met the other message. `Binding`'s `Converted` carries the converter now, and
  `spec/Reference/native.json` says so. The forms the fork read into stand as it wrote them: X8.22's line holds
  no placeholder, so its message names no read; where two lists name one member, each lambda's parameter is the
  page's word for its item ("charted.Status"); the page of X4.13's and X18.8's opposite case reads the same
  shape from a response body of its own endpoint. The owner can overrule each.
- The lead, 2026-11-12, landing twenty-six care pages, three forks' work read at the source, and settling what
  they read into. The net10 host's JSON options are `spec/Reference/app.json`'s, camel-case members and enum
  names, which `tests/Alis.Reactive.Conformance.App/Program.cs` now sets: it is ASP.NET's own configuration and needs
  no door. The lead
  had told the forks the host sets no JSON options, from the app's code and not from that definition, so four
  promises that need enum names stood unwritten (X6.12, X6.16, X6.26, X6.28); they are pages to write now. The
  rest of that host's definition (Fusion, the busy and reconnect components, the request defaults, the flags
  enums, a request culture) lands with the doors and the pages that need each. A data lambda that reads a
  member past one that holds null is written with `!` until D6.14's suppressor is built, and loses the mark
  then. X6.32's first item of an order is written `Find(d => true, d => d.Name)`: no door reads a list's first
  item, a gap raised with that use. X7.6's fourth promise named a text and a number as `Choose`'s two arms, which
  the type refuses; it names 1000 and `Total()` now, shown before the unit. The conformance component's start
  gains `Raises` and a text that holds null, as its behaviors state. The owner can overrule each.
- The lead, 2026-11-12, landing sixteen more pages, three forks' work, and settling what they read into. A
  request that sends the member an input binds is written `request.Input(r => r.Member, pipeline.Input(m =>
  m.Member))` (N9.3): X9.20's picker is a `NativeDropDown` bound to the page's enum, since a text source at an
  enum member does not compile. A promise that says the network holds no request is read by the element the
  answer would fill keeping what it showed, beside the opposite case that fills it, until the harness holds a
  page's requests for a test to read. A route that takes a parameter is linked from a plain page of its screen,
  so the sweep of the app's pages opens it. A page reaches another origin as the same host under its other
  loopback name. A seed is added where a test changes what an endpoint does while its page is open
  (`Seed.TheBedsEndpointDropsItsConnection`). The container block names no element kind, so a promise's fieldset
  is the block's element with a heading inside; the kind is part of the form the owner decides. One fact for
  U11: which `Contains` C# 14 binds for an array inside an expression lambda is not read yet, and the identity
  table keys what the tree carries. The owner can overrule each.
- The lead, 2026-11-12, landing thirty-six more pages, three forks' work, and settling what they read into. A
  promise that says the console holds one error whose words no line states is read by the count of the
  console's errors, one, beside its visible outcome; its words join the assertion when a line states them. A
  container's inputs sent alone as JSON, and a form's sent URL-encoded, are written with an empty body,
  `request.Json(container, body => { })`: no door sends either with nothing beside it, a gap raised with these
  two uses. X17.22's error line is read as holding a message; its words are fixed by its test when U13 builds
  the component. The four other conformance declarations have a render helper each, and the component's
  start classes hold what the pages start them with (`RaiseStart`, `RecordStart`, `ItemStart`, `ElementStart`,
  `RegisteredStart`); what each of those components shows (the statuses Threshold, Alarm and Subscribers, the
  lists Log and Names, an answer line of several answers as its items) is the forks' reading of
  `spec/Reference/native.json`, to be stated among its behaviors when U13 writes their TypeScript. A bench page's
  own plugin sits beside the page that calls it (`PageTally`, `BenchClock`). The owner can overrule each.
- The lead, 2026-11-12, landing forty-five more pages, three forks' work, and settling what they read into. The
  conformance component's start holds what each page starts it with, a member added with the first page that
  needs it and written by the render helper as the plan writes a literal (records, items that lack a declared
  member, a nullable list that holds null, bindings, raise buttons); two forks that add one member are joined
  by hand. The world's record endpoint reaches the settle gate, and four seeds change what the bench's
  component holds. A bench page whose plugins are scripts names them through its own layout,
  `tests/Alis.Reactive.Conformance.App/Bench/Plugins/_ScriptedLayout.cshtml`, which links the files U13 writes. A
  null literal at a `Set` or an argument is ambiguous to the compiler, so a view passes a null it holds as a
  typed value. Three gaps are raised, none worked around: the result of a list operation, an
  `IReadOnlyList<T>`, does not fit a property declared `List<T>` (M4.X3's sentence); M4.X2's promise needs a
  record whose code holds null, which `spec/Reference/native.json` types a text; and no door writes a list as an
  element's rows (X4.9). The owner can overrule each.
- The lead, 2026-11-12, landing twenty-five more pages, three forks' work, and settling what they read into. A care
  page's plugins are the test app's, declared on the core's doors beside the page (a bell, a tally, a radio whose
  unsubscribe throws, each script written by U13), and a care screen whose pages name scripts keeps its own layout,
  since the bench's sits on its row of the app's table. M9.X2's vendor helper writes an element and a script, as its
  promise states: the content a slot loads holds a vendor's script when a vendor helper renders it, which the
  views rule does not reach in a helper. A plan that is not JSON is served only by the page's own endpoint, written by hand with the marker
  `Alis.Reactive/RenderingAndDelivery/ViewPlans.cs` writes, since the framework never writes one. An element a page
  writes in a request's `Finally` shows a test that a stopped step has finished, since a stop runs each `Finally` of
  the requests it happens inside (D10.23). A listen from a partial's or a card's plan on another plan's component is
  written on that plan's load. X13.4 reads its summary as the page's list items, as the validation cells do. Raised
  for the owner: TEST009 refuses an expected value the test typed, and M24.X10's outcome is the value the server
  renders back into the box after a refused bind; the promise waits, and so does its net48 leg on the harness.
- The lead, 2026-11-13, writing the pages module 25's slices unblock: the bench's lane.confirm cell and the care pages
  X11.2, X16.15 and X16.16. The shell's pages take a layout of their own that renders the drawer and the confirm, as
  an app's layout renders its app-level objects; a page whose request sends no container renders the notice region
  itself, the summary place D16.13 gives that request, with no pipeline door. The lead had said X16.15 and X16.16 wait
  on a notice door; D16.13 says otherwise, and the rule line is the conformance app's CLAUDE.md. The lead had said too
  that the core declares no notice door, which was false: a pipeline's Notice is declared, and the shell's toast
  promises call it. A test reads the page behind an open modal dialog by role, since Playwright 1.64.1's role match
  hides an element by its computed style and aria-hidden alone. X16.16's page routes the server's 400 by
  `ShowValidationErrors`, as the admission screen's other pages do. The owner can overrule each.
- The lead, 2026-11-13, writing the harness's net10 hosts whose definition in `spec/Reference/app.json` is the app's
  JSON options alone: numbersAsText, dateConverter, snakeCase, pascalCase and enumsAsNumbers. The conformance app
  takes the host it runs under as its argument `--host`, with no default, and sets that host's options in one place,
  `tests/Alis.Reactive.Conformance.App/AppHost.cs`, so the options the 2026-11-12 line has the app's Program set for
  net10 are set there now; each variant keeps net10's other options and changes the one its definition names. An app
  started under no host or one it does not serve stops at start with the hosts it serves, since a test run under a
  host the app ignores would prove net10's wire. The jsonContract host waits on its Admission class and fusionShell on
  its layout. The owner can overrule each.
- The lead, 2026-11-13, writing the first pages under the System.Text.Json hosts. X7.14's Add gets the supply again
  and passes its vial count to the scanner's Add, as X7.12's Check gets the chart again, and a line set after the call
  shows the handler returned before the opposite case reads the amount it leaves. M11.X1's record endpoint writes a
  class of its own that holds MultiWord alone, so the snake-case host writes {"multi_word": 40}, and the camel record
  endpoint answers its JSON as text, since no option of the app writes camel case under that host. M11.X2's records come from the page's own endpoint, as the app writes them (2026-11-15). A Fable agent at xhigh designed how a test reads two lines no
  landed test read, decided from its answer read at the source: TakeNullable's line is a status named Took whose whole
  text is "Took 25", and the component's records' names are a list named Records, read item by item inside the
  component's element, beside the status Records, the records line; native.json's two behaviors and the tests'
  CLAUDE.md state both. The owner can overrule each.
- The lead, 2026-11-13, landing six pages whose opposite case opens under another host, a fork's work read at the
  source, and writing X8.22's first. A refusal whose opposite case holds under another host's options is one page at
  one address, opened in a second world by `NewWorldUnder`. X6.12's message takes the cure its braces give a whole
  number, a decimal or an enum, its selector dropped; X6.57's `{type}` for a `DateTime` is "DateTime", and its
  `{term}` in a pipeline condition is the read's path ("handover.At"). X6.16's page counts doses of an enum of its
  own, `CountedDoseStatus`, since the round screen's `DoseStatus` holds no Held and sits on another row. X8.22's first
  promise read the conformance component's records, which the live form holds as JSON numbers under every host (D7.7),
  so its refusal could not hold: its page now reads the residents' fluid ratios, a response body of its own endpoint,
  as the refusal pages' lists are (2026-11-12), and the move of 553d078f3 to numbersAsText stands on that page.
  X6.57's third waits on a date picker bound to a DateTime, which no door renders (N18.4). The owner can overrule
  each.
- The lead, 2026-11-14, landing three gated pages on the append and the joined text from a page-writer's work on the
  latest Fable model at xhigh, read at the source: X10.6's wing counts, X11.14's bed admission and X17.8's discharge
  intake. A log is one element's text that each step appends a word and a space to, read whole. X10.6's opposite, both
  GETs released together, names no order its two answers reach the page in, so it is the other order of release, the
  discharges GET first, read whole. X11.14's route that sends no second request is a second view at its own address,
  since no model member changes a route's code. X17.8's Save is a click the page raises, whose handler dispatches the
  intake event with the resident's name, and its test arms the answer gate before it opens the page, since the GET it
  holds is sent as the page loads. The owner can overrule each.
- The lead, 2026-11-14, landing the request culture, designed by Codex at max from a scoped brief and decided from its
  answer read at the source: a request names its culture in its address's query "culture", from a closed list, none
  meaning "en-US" and any other value, or two, answering 400, set by one middleware of the conformance app before MVC
  reads the request, since ASP.NET Core's request localization picks a culture by its name and the phonebook sort's
  name is "de-DE" (`spec/REWRITE.md` section 2.5). A host's process culture is fr-FR, which no request names, and a host
  is ready once it answers the world's ready endpoint. X6.36's page stands on it, its test red until its doors land.
  The owner can overrule it.
- The lead, 2026-11-15, landing U13's page plugin scripts, a fork's work read at the source. Each folder under
  `tests/Alis.Reactive.Conformance.App/Bench/` and `tests/Alis.Reactive.Conformance.App/Care/` is a slice of its own,
  which ALIS010 holds, so a scripted page takes the scripted layout of its own folder and the 2026-11-12 line's one
  bench layout, Bench/Plugins', serves that folder's pages alone. A page's script is a TypeScript file beside the page,
  at the address its folder's constants give it, bundled by `build.mjs` into the app's wwwroot, which git ignores; it
  imports nothing and provides its plugins on the page's queue (D17.14). Two declarations follow their promises: the
  page plugin of source.PluginArgument is named pageLog, as its cell's promise names it, and the night clock's event
  is its onStruck property (M13.X2, X17.24). The owner can overrule each.
- The lead, 2026-11-16, closing the gap of 2026-11-12 that M4.X2's promise needs a record whose code holds null:
  `spec/Reference/native.json` types the record's code as text or null, the app's class still starting it at C0,
  and the conformance library's record start gives a code as text, leaves it out, or sends it as null, so the
  census panel holds a record its script sends with no code beside one that holds null. The owner can overrule it.
- The owner, 2026-11-18, on the app that proves the framework as an app uses it (verbatim in `spec/NOTES.md`): "you
  have to first list down every feature the app will have", then "I did not iterate complete set of features ...
  you have specs, you have TLA+". The move-in app's only spec is `spec/Reference/move-in.md`: its domain and literal
  seed, its endpoints, its screens, its features MI.1 to MI.31 by their interactions, its validators and five
  situations a feature, derived from the door map, the rule grammar, the schema and the TLA+ specs, never from a
  list of the owner's examples. A unit of the app builds its features from that file, proves each situation by a
  browser test that reads what the model holds after and at the next read, and adds to the file's ninth part each
  place the source won over it and each gap it met. What the owner reads of the app is each behavior named as
  proven or not proven, never a count ("I need that complex app behavior asserted and proved").
