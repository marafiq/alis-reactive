# Decisions: the harness and its tools

A file no module owns, named by `spec/CLAUDE.md` with every decisions file. A new entry is written at the top. Each
entry dated 2026-12-02 or before stands word for word as `spec/CLAUDE.md` held it at 261fe87bc, in the order it had
there; where one says "above", "below", "here", "this file" or "this section", it means that file as it stood then.

- The owner, 2026-11-20: run TLC on the Mac to conserve hosted CI hours. The Mac checks changed models and configs
  and records their results with the verified jar's SHA-256. Hosted CI verifies the current inputs and required
  verdict of every recorded result. The model-executing plants run with TLC on the Mac.
- The owner, 2026-11-06: strict quality is enforced by tools, in the browser's TypeScript by lint rules and in C# by
  analyzers, and the analyzers are written so rigorously that they never become another surface that drifts: a
  harness, not extra work. The tests and the custom components are what proves the framework's coverage. Each lint
  rule and each analyzer enforces one line of this spec, the line names its rule, and a rule with no line leaves.
- The owner, 2026-11-06: the TLA+ work must be good in code, not hypothetical. A model invariant that restates its
  own action proves nothing; a model earns its place only over interleavings, and each of its invariants is a named
  Playwright test on the code it models.
- The owner, 2026-11-10: the TLA+ specs and every tool the spec built carry over to the rewrite, so a feature asked for a
  month later starts from what the repo holds, never from rediscovery. The spec is the repo's feature workflow: its
  living checks run in CI, its test specs are bound to the tests and its TLA+ actions to the harness's gates by name.
- The owner, 2026-11-09: "TLA+ ... help design this out because main badly failed at slow tests and broken ones
  that can not be fully relied". The lead's design within it: the TLC specs carry every ordering of the async lanes,
  so no browser test provokes a race by timing. A promise on an async lane names the one action of a spec's `Next`
  it observes (`Request.tla` Route, `Run.tla`, `Composition.tla`, `Ownership.tla`, `Lanes.tla`, `Realtime.tla`,
  `Tracing.tla`, `CallbackProperty.tla`), the test app's endpoint holds the machine at that action until the
  test releases it through the harness, a request of the test's own and never a control on the page under test,
  and every action is named by one promise: the browser proves the code refines each action once, and the browser test count is the actions plus the cells plus each slice's own surface. A timer the
  plan carries (a toast's time, a debounce, a retry's wait) runs on Playwright's clock (`Page.Clock`), never real
  time, and a collection the design's weak holds depend on is forced by Playwright's Page.RequestGCAsync, confirmed
  by the page's own weak hold before the test goes on (X12.18). An action that fires under no mutant-free run leaves its
  spec's `Next` (Tracing.tla's Finish and Send, Run.tla's ChainedSecond, 2026-11-10). Step 9 writes the actions
  into the promises; step 10's check.py refuses an action no promise names and a promise naming an action its spec lacks.
- The owner, 2026-11-10 (verbatim in `spec/NOTES.md`): the tests' quality checks live in a project of their own, apart
  from the code, since a test written beside its implementation mimics it and the quality falls slowly. The lead's
  design, `spec/REWRITE.md` section 2.10: a Playwright project references no assembly of the framework or the app,
  only the world contract, Alis.Reactive.Conformance.World, so a test finds an element as a user does and expects a
  literal; Alis.Reactive.TestRules holds the test rules TEST001 to TEST013, Roslyn analyzers with their cases, which
  with check.py's test_rules hold every rule and smell of `.claude/rules/tests.md`; a unit writes its tests from their
  promises before the doors they need, and U2 lands the rules before the first feature test. The evidence: 51 test
  files of the redesign find their inputs with IdGenerator.For, which rule 7 of tests.md forbade in prose.
- The owner, 2026-11-11 (verbatim in `spec/NOTES.md`): "use latest stable versions sir except where sf is pinned for a
  reason", and of the tools, "i m shocked that tooling quality was not addressed". Section 2.7's pins had been copied
  from what the tree held. So: a pin is the latest stable version on the day its unit lands it, looked up at its own
  registry and proven by a restore or an install and a run; a pin below the latest names what holds it in its row of
  `spec/REWRITE.md` section 2.7, and Syncfusion's hold is the owner's. The lead's holds, each the owner's to lift: the
  analyzers compile against Roslyn 4.14.0, Visual Studio 2022's last compiler, since a compiler below an analyzer's
  Roslyn refuses to load it; what runs in a host follows the net10 host's 10.0 line (the net48 references, the hub's
  client); TypeScript and Microsoft.AspNetCore.Mvc.Testing are held by a peer range and by net10.0. The SDK is
  11.0.100 and Node 26.13.0. Dependabot proposes every newer stable version, majors among them, and the nightly
  workflow compares the tools it does not read; a finding of either package audit fails the checks.
- The lead, 2026-11-11, within the owner's decision of 2026-11-06 that each lint rule enforces one line of the spec
  and the line names its rule: the lint beyond its two presets is the closed list of `spec/REWRITE.md` section 2.7
  (an exhaustive switch for S4, strict boolean conditions for S2, no `==`, an element found by its id, imports by the
  slice table), each named at its line and each proven by a refused and an accepted file; TypeScript runs with every
  strictness option on, erasableSyntaxOnly holding S8's no enum on the compiler's rung. The strict lint and options
  were run over the POC's runtime, which had never been linted: one compiler finding and 22 lint findings in 2,241
  lines. A selector for `instanceof`, a catch or `??` is not on the list, since that runtime holds each by design;
  one joins only with the spec line that makes it exact. The owner can overrule each.
- The lead, 2026-11-11, within the owner's decision of 2026-11-10 on the test rules: TEST002, TEST004, TEST005, TEST006
  and TEST013 are stated over closed lists of what a test takes (`spec/REWRITE.md` section 2.10), never over lists of
  what it must not: a refused list misses every member it does not name, and Playwright 1.64.1 holds members the old rows
  did not name that run script in the page, raise an event no gesture raised, read the page once or match a snapshot. The lists are
  read from the gestures and outcomes of the spec's own tests and from the pinned packages, each name compiled
  against them; `Assert.That` reads what the browser reports beside the page, the console's errors among it, which
  those tests read and TEST006 had refused. The owner can overrule each list.
- The owner, 2026-11-11 (verbatim in `spec/NOTES.md`), on the lead's word for a test written ahead of its code: "Test
  is not a draft, its failing test that actually proves behavior when turned green. Draft is hedge word to drift and
  write sloppy code so u can argue later because of it was draft." A test is written once, at the full bar of
  `.claude/rules/tests.md`: it tests behavior and never internals, is named for its promise inside the test
  architecture of `spec/REWRITE.md` sections 2.4 and 2.5, and runs by one repeatable command. It fails until its code
  lands and proves the behavior when it turns green. "TLA+ is central part of the rewrite not a throw away": a held
  step of a test names the action of its spec, and the specs stay the design's proof through every unit. Before the
  tests are written, the Playwright project's own CLAUDE.md holds bad tests of main and the redesign as examples,
  each beside the rule it breaks: "You can get plenty of bad tests examples to put it in test project claude.md for
  the test quality."
- The lead, 2026-11-11, within the decision above on the closed lists of the test rules: the harness's list takes
  four more members of Playwright 1.64.1, which section 2.5's measured waits need and the list had left out.
  `Assertions.SetDefaultExpectTimeout`, since an expectation's wait is a wait, and every wait is the harness's, set
  from measurement; and a context's `Tracing` with its `StartAsync` and `StopAsync`, since Playwright's .NET surface
  gives a call's start and end nowhere but in its trace, and the waits are four times the slowest step. A test
  takes none of the four. Beside the same measurement, the lead's reading of section 2.8's parallelism: the count of
  tests at once is measured apart from the budget, since four settings of 20 runs each cost four measurements, and
  the budget is measured at the count the parallelism measurement kept. The owner can overrule each.
- The lead, 2026-11-12, within the decision of 2026-11-11 on the test rules' closed lists: TEST004's list for the
  harness takes one more member, an attribute that is a test action of NUnit's, applied from a file of
  `tests/Alis.Reactive.Conformance.PlaywrightTests/Harness`. The list named a setup fixture, which NUnit runs for its own namespace alone, and ALIS011 keeps a
  harness file in the harness's namespace, so the first test of a module's namespace found no browser open: the
  harness's own tests, U2's, all sit in its namespace. A test action on the assembly opens the run once for every
  fixture and closes it at the assembly's end. Outside the harness the rule refuses it as it refuses a setup
  attribute. The owner can overrule it.
- The lead, 2026-11-12, stating the next cases of WhenAnAppRendersItsPages within the decision of 2026-11-11 on a
  door that is not built, which sent a page that answers 500 for one to the sweep. The plan names the cases and no
  line says how the sweep reads each. A page whose door is not built is listed apart from a problem, until U27
  builds the last door; the page's browser test stays red meanwhile. A route's parameter takes its value from a
  link a page holds, and a route no page links to is refused as unopened. A page of the refusals area that
  answers 500 with an `InvalidOperationException` is refused by design, and the same answer on any other page is
  a problem. The sweep's own host hears what a page threw; nothing of the app changes. The owner can overrule each.
- The lead, 2026-11-12, on the clause REWRITE 2.5 had U3 add to the bindings check, a view's module namespaces held
  to its test's feature and parts: it is left out. As worded it refuses the view of 430 of the 452 placed tests,
  since every view that opens a plan names the two namespaces P2 and P3 fill with every module's doors, and
  app.json names no view for a test, so it reads a screen and one test's part clears every view. A test landed
  before a door its page calls fails its unit's run, since a door that is not built throws, and the cure is a part
  in its placement. It was put to the owner as one line and not taken up, and it is no principle, closed rule or
  scope: a guard no view needs yet. The exact form, a page named by each placement and a reader of the doors each
  view calls, is a new check, which the owner's yes of 2026-11-14 below lets in.
- The lead, 2026-11-13, adding the harness door a promise's opposite case under another host needs, designed by a
  Fable agent at xhigh and decided from its answer read at the source. A test opens that case's world by
  `NewWorldUnder` with the other host's name of `Hosts`; the fixture keeps the hosts its placement lists, so the
  runner's cases, the shards and the categories are unchanged, and a world under another host starts that host's
  server inside the test's own run and budget (slowest 1.38s in the harness test's first green run). The harness test
  reads a word slip an MVC action writes with MVC's JSON options, since the World area's minimal endpoints write with
  the HTTP options, which no host sets. X8.22's first promise moves to numbersAsText, since its page's numbers are the
  ones the app's number handling writes as text, and its opposite case opens under net10. The owner can overrule each.
- The lead, 2026-11-14, on the isolation of a spec's mutants, which the line of 2026-11-13 on `ContainerRead.tla`
  stated as a state predicate and the lead ran on three specs alone, a mistake of the lead's in `spec/MISTAKES.md`.
  TLC 2.19 as pinned checks a state's invariants when it generates the state and enqueues the state after, so no
  successor of a failing state is generated, and it names two invariants that fail in one state in its config's order:
  a Fable agent at xhigh read both in the jar's bytecode and by runs, and the lead read the bytecode at the source. So
  a mutant is isolated when, on every behavior, its own invariant fails no later than any other. It is read by running
  the mutant with a history variable that holds whether its own invariant has failed, under the invariant that every
  other holds, its own fails or it has failed before; and a spec's violates configs each list the invariant its name
  carries first, so a state where two fail names its own. A mutant that modeled two defects is narrowed within its own
  text, the base's states unchanged: Lanes' AllSettledEarly and ReplaceKeepsOld, Partials' IdWithoutPrefix,
  CallbackProperty's Replace and Run's UnwindRestartsFinally and EnclosingRunsOn. Thirteen specs read every mutant
  isolated and list their own first, Ownership.tla among them. Run.tla lists its own first and reads thirteen of its
  fourteen mutants isolated. The isolation is run no more, by the owner's yes to the lead's recommendations of
  2026-11-14: AfterIfReadsBefore's pair, Composition.tla and Request.tla are not read for it, and a spec's mutants are
  held by each one failing its own invariant, which the full check reads. A new TLC jar is read for both facts before
  its pin moves. The owner can overrule it.
- The owner, 2026-11-14 (verbatim in `spec/NOTES.md`), to the lead's question whether a browser test lands in the unit
  of the last door its view calls: "Yes". Most pages call doors of later units (a trigger's `CustomEvent`, a list's
  `Find`, the conformance component, a request), so a unit's run selected tests it cannot turn green. `landings.py` and
  the check that places each test read the views each test opens and the core's doors each view calls, and land the
  test in the unit that builds the last of them, the reader the line of 2026-11-12 left waiting.
- The owner, 2026-11-19: "well fix net48 as well so we gain high confidence". Windows CI runs the written MVC 5
  cases under IIS Express on the packed twin and the fresh consumer. Each run starts its site, waits until MVC
  renders its readiness page and reports its own browser results and server cleanup.
- The owner, 2026-11-17, answering the lead's ask on GHSA-fc5q-39xc-vjpf, which failed every landing's
  npm audit with no patched version of picomatch published, verbatim: "Exempt by id (Recommended)". Read by the
  lead: `scripts/npm-audit.mjs` fails on every advisory but the ones it excuses by id, and excuses one only while
  the lock holds the latest published version of its package; once a newer version is published, or npm no
  longer reports it, the check fails until the lock moves and the id leaves (`spec/REWRITE.md`, section 2.7).
  An excused advisory is the owner's each time; `WhenThePackagesAreAudited` holds the rule.
