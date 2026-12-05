# Decisions: the conformance app

A file no module owns, named by `spec/CLAUDE.md` with every decisions file. A new entry is written at the top. Each
entry dated 2026-12-02 or before stands word for word as `spec/CLAUDE.md` held it at 261fe87bc, in the order it had
there; where one says "above", "below", "here", "this file" or "this section", it means that file as it stood then.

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
- The lead, 2026-11-15, landing U13's page plugin scripts, a fork's work read at the source. Each folder under
  `tests/Alis.Reactive.Conformance.App/Bench/` and `tests/Alis.Reactive.Conformance.App/Care/` is a slice of its own,
  which ALIS010 holds, so a scripted page takes the scripted layout of its own folder and the 2026-11-12 line's one
  bench layout, Bench/Plugins', serves that folder's pages alone. A page's script is a TypeScript file beside the page,
  at the address its folder's constants give it, bundled by `build.mjs` into the app's wwwroot, which git ignores; it
  imports nothing and provides its plugins on the page's queue (D17.14). Two declarations follow their promises: the
  page plugin of source.PluginArgument is named pageLog, as its cell's promise names it, and the night clock's event
  is its onStruck property (M13.X2, X17.24). The owner can overrule each.
- The owner, 2026-11-18, on the app that proves the framework as an app uses it (verbatim in `spec/NOTES.md`): "you
  have to first list down every feature the app will have", then "I did not iterate complete set of features ...
  you have specs, you have TLA+". The move-in app's only spec is `spec/Reference/move-in.md`: its domain and literal
  seed, its endpoints, its screens, its features MI.1 to MI.31 by their interactions, its validators and five
  situations a feature, derived from the door map, the rule grammar, the schema and the TLA+ specs, never from a
  list of the owner's examples. A unit of the app builds its features from that file, proves each situation by a
  browser test that reads what the model holds after and at the next read, and adds to the file's ninth part each
  place the source won over it and each gap it met. What the owner reads of the app is each behavior named as
  proven or not proven, never a count ("I need that complex app behavior asserted and proved").
