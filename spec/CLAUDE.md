# spec

This folder is the design of the Alis.Reactive rewrite: the core design, its TLA+ specs, the modules mapped
onto it, and the units the rewrite runs in. `spec/BRIEF.md` is the session brief and the authority on what
goes here; `spec/NOTES.md` holds the decisions, facts and owner answers, append-only.

## Decisions

A decision is kept with what it decides, and none in this file (the owner, 2026-11-18: "it cannot be one bulky
file"): a module's in the file its row of the module table names, and one no module owns in the file of its topic,
below. An entry opens "- " with who decided and the date, its other lines indented under it, and is written at the
top of its file the turn it is decided, the owner's words verbatim in `spec/NOTES.md`. An entry that speaks to two
modules sits with the one whose door or code it changes and names the other, and one that settles the pages or the
promises of one module's features sits with that module. A unit's brief names, under "Rules", each decisions file it
reads, and the hook of `.claude/settings.json` prints where the latest dated ones stand.

| A decision on | Its file |
|---|---|
| the rewrite itself: its scope, the principles every module keeps, its plan and what this folder holds | `spec/decisions.md` |
| the harness and its tools: the kinds of test and their rules, TLC, the lint, the pins, CI and the spec's checks | `spec/tools/decisions.md` |
| the conformance app: its reference components, the matrix, its hosts, and pages that span modules | `spec/Reference/decisions.md` |
| the process, the team and its agents, and a skill's own file; the onboarding tool and the slices it writes are module 21's | `.claude/decisions.md` |

## Modules

The owner, 2026-11-05: "The modules are close to right", with requests and responses as one module. Each
module's folder is its name in PascalCase, and its decisions are the file its row names. A core module's C# is in
Alis.Reactive and its browser code in Alis.Reactive.Assets.

| # | Module | Who sees it | What it owns | Questions | Decisions |
|---|--------|-------------|--------------|-----------|-----------|
| 1 | Triggers and pipelines | view author | on load, on an event, declared app events, dispatch, the steps a pipeline runs | Q11 | `spec/TriggersAndPipelines/decisions.md` |
| 2 | Values and sources | view author | the one read, literals, the one conversion, every source at every value position, the page's URL | Q2, Q3, Q7 | `spec/ValuesAndSources/decisions.md` |
| 3 | Conditions | view and validator author | one condition core behind the pipeline, validator and template doors | Q8 | `spec/Conditions/decisions.md` |
| 4 | Array lambdas | view author | Where, Select, Any and the rest over items with dotted members | Q6 | `spec/ArrayLambdas/decisions.md` |
| 5 | Elements | view author | an element's text, HTML, classes and attributes, by id | Q4 | `spec/Elements/decisions.md` |
| 6 | Requests and responses | view author | the typed request; the response, its status, its body and how the browser decodes it, the error body per host; the flow: success, error, chained, parallel, loading, finally, into | Q9, Q10 | `spec/RequestsAndResponses/decisions.md` |
| 7 | Inputs and ids | view author | an input bound to a member under MVC partials, and the refusals at render | Q14 | `spec/InputsAndIds/decisions.md` |
| 8 | Validation | validator author | a rule written once, the server's verdict and the browser's rule in agreement, registration through dependency injection | Q16 | `spec/Validation/decisions.md` |
| 9 | Partials and slots | view author | plan composition by plan id, slot load and unload | Q12, Q14 | `spec/PartialsAndSlots/decisions.md` |
| 10 | Realtime | view author | server-sent events and SignalR on net10 only: holds, lifecycle triggers, typed messages, the hub's own asset | Q5, Q11, Q21 | `spec/Realtime/decisions.md` |
| 11 | Declarations | component author | the live-object and data vocabulary, and which members are required | Q5 | `spec/Declarations/decisions.md` |
| 12 | Vendors | component author | vendor data, the one driver, mount and unmount, the bridge to a component's browser code | Q17 | `spec/Vendors/decisions.md` |
| 13 | Plugins | component author | the escape hatch: a plugin by name with typed members | Q7 | `spec/Plugins/decisions.md` |
| 14 | Schema | internal | the closed node set of the plan grammar and the generated TypeScript contract | Q19 | `spec/Schema/decisions.md` |
| 15 | Paths and wire | internal | the typed path step, a member's four names, encoding and dates per host | Q1, Q2, Q3 | `spec/PathsAndWire/decisions.md` |
| 16 | Type knowledge | internal | members, shapes, item types and defaults, without reflection | Q18 | `spec/TypeKnowledge/decisions.md` |
| 17 | Execution | internal | the evaluator, lanes and time, boot | Q4, Q11 | `spec/Execution/decisions.md` |
| 18 | Ownership and state | internal | the page, a plan and a slot, what each holds, dispose, where state lives | Q12, Q13 | `spec/OwnershipAndState/decisions.md` |
| 19 | Rendering and delivery | host | rendering a plan, assets by content hash, the net48 and net10 host splits | Q14 | `spec/RenderingAndDelivery/decisions.md` |
| 20 | Analyzers | build | the ALIS rules, and the new rules for reflection and vendor contract drift | Q18 | `spec/Analyzers/decisions.md` |
| 21 | Fusion components | built on the core | the Syncfusion slices, with the reference FusionMultiSelect | Q17 | `spec/FusionComponents/decisions.md` |
| 22 | Fusion templates | built on the core | the Syncfusion template engine and its conditionals | Q15 | `spec/FusionTemplates/decisions.md` |
| 23 | Fusion app-level objects | built on the core | FusionConfirm and FusionToast | Q11 | `spec/FusionAppLevelObjects/decisions.md` |
| 24 | Native components | built on the core | the plain-DOM components, with the native reference | Q17 | `spec/NativeComponents/decisions.md` |
| 25 | Native app-level objects | built on the core | NativeDrawer, NativeLoader, NativeConfirm, NativeToast and the action link, the framework's own, styled by the app | Q11, Q17 | `spec/NativeAppLevelObjects/decisions.md` |
| 26 | Tracing | view author and operator | the diagnostics port, the plan's trace context, spans and events by a closed vocabulary, propagation to the server, the server's activity source, the OpenTelemetry adapter built on the port | Q20 | `spec/Tracing/decisions.md` |

## Files

| File | What it holds | Written by |
|------|---------------|------------|
| `spec/BRIEF.md` | the session brief, with the owner's corrections | the owner's words |
| `spec/NOTES.md` | one entry per decision, fact or owner answer, two lines at most, with its evidence | appended by hand |
| `spec/MISTAKES.md` | the kinds of mistake, ten at most, each with what stops it | a row by hand, the turn a new kind is met |
| `spec/gaps.md` | what is named and not built or not proved, each with what stands and what closes it | a gap by hand, the turn it is found; it leaves with the unit that closes it or the owner's decision |
| `spec/HIGHEST-PRIORITY.md` | the 1.0 confidence review read from the source at e7db9d800: both verdicts, the fix order, each defect at its file:line, and where the session's and its reviewers' transcripts are | hand, by the lead |
| `spec/tools/check.py` | every check the brief's section 1 names, and a brief mode for the compact hook | hand |
| `spec/STATE.json` | the phase, the step, each check's result and counts, the next action | `spec/tools/check.py` only |
| `spec/Elements/module.md`, one per module folder, named as the module table names it in PascalCase, hyphens dropped | the core questions the module uses; its doors, "M5.N1" for module 5's first, each with what it replaces, and each core door it keeps, so every core door is named by a module; the improvements it proposes, each with its evidence; every cite at the SHA it names ("at 623dd4a27"), or at HEAD, the redesign or main when it names none | hand |
| `spec/Elements/features.json`, one per module folder | one entry per feature, "M5.F1" for module 5's first: its declaring types as "package:type"; the doors of another type it claims, as a module claims its entry doors on the pipeline builder; its sentences of main and the redesign, each found at the lines it cites at its line's SHA, and the proposed ones with their doors; its schema nodes; the C# that writes it and the runtime that executes it, each cite tagged with its line, and the redesign's at the State SHA wherever the feature is the redesign's; its core questions; its own meanings, "M5.D1", only where no core answer gives one; its oracle; its checker, "core:Q4" or a checked TLC invariant; its defects, a core "X7.8" or its own "M5.X1", each with its rung, every core defect in exactly one feature; a promise for each refusal and behavior defect, one for each place its line names; its status, by the lines its doors are on, or internal for a feature of an internal module that owns no door, or new for a feature of any other module that owns no door, one of whose sentences names a door its module.md's Doors section marks new; and a verdict for each main-only door: kept, renamed to doors, or refused with its reason and its carriers, each a core or module door | hand; the six feature checks of `spec/tools/check.py` read it |
| `spec/Reference/matrix.json`, `spec/Reference/syncfusion.json`, `spec/Reference/native.json` | the conformance matrix: BRIEF.md section 8's bullets word for word, one cell per item, each with the D and X lines it rests on, the schema kinds its run writes and whether it runs or is refused; for every cell, FusionMultiSelect's member by its line in EJ2's installed TypeScript declarations, or the scan that finds none, and the cells MultiSelect tests as its own, each with the reason Syncfusion's onboarding needs it; and the conformance library's declarations, ConformanceComponent and the five beside it, each component's vendor in D17.3's closed sets, their types, members and versions, with the member path that runs each cell | hand; the matrix check of `spec/tools/check.py` reads them |
| `spec/REWRITE.md` | the repository the rewrite builds and its units, each with its features | hand; the rewrite check of `spec/tools/check.py` reads it |
| `spec/Reference/app.json` | the care home conformance app: its areas, harness verbs, part kinds and hosts; each screen with what a user does there and its parts, the Syncfusion ones on a page under it; and the screen, hosts, parts and harness verbs of every feature test and every cell test | hand; the app check of `spec/tools/check.py` reads it |
| `spec/Elements/decisions.md`, one per module folder, and the four files of the Decisions table | the decisions of its module or its topic, each entry word for word as it was decided, the newest at the top | hand; `spec/tools/check.py` and `scripts/handoff.py` read the dated ones |

## How a step runs

A spec unit closes the loop of root CLAUDE.md's Spec-first section: re-read the step's section of `spec/BRIEF.md`,
change it, append what was decided to `spec/NOTES.md`, commit by path, run `python3 spec/tools/check.py` at that head,
and push the spec branch the one way section 16 of the brief allows, then `spec/STATE.json` as that run wrote it.
A plant names the text it replaces, so a commit that rewrites a line of the spec moves the anchor of each plant that
names it in the same commit, and the plants of the checks that read the line run before the full check (the lead's
mistakes, 2026-11-11).
