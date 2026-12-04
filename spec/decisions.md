# Decisions: the rewrite's scope, principles and plan

A file no module owns, named by `spec/CLAUDE.md` with every decisions file. A new entry is written at the top. Each
entry dated 2026-12-02 or before stands word for word as `spec/CLAUDE.md` held it at 261fe87bc, in the order it had
there; where one says "above", "below", "here", "this file" or "this section", it means that file as it stood then.

- The owner, 2026-12-04 (verbatim in `spec/NOTES.md`): the gaps the lead names and has not built or proved are kept
  in `spec/gaps.md`, each with what stands and what closes it, and `spec/REWRITE.md`'s section 1.3 names it.
- The owner, 2026-11-23 (verbatim in `spec/NOTES.md`): 1.0 is done when the core framework, every Fusion component and
  selected Native components are done, each Fusion component onboarded one at a time with its full powers through
  `.claude/skills/onboard-component/SKILL.md`. The framework package reaches 1.0 first.
- The owner, 2026-11-05: this is a complete rewrite, not a rebuild, and it has to be right.
- The owner, 2026-11-05: no module and no feature on either line is lost, and the session improves every
  aspect. A door whose form is refused names the doors that carry its capability; `spec/tools/check.py`
  prints the features lost, and done is zero.
- The owner, 2026-11-05: Alis.Reactive.NativeTagHelpers and Alis.Reactive.DesignSystem are out of scope on
  both lines (BRIEF.md section 4). Their inventory rows stay, marked out, and no check counts them.
- The owner, 2026-11-05: neither line's public surface is the contract. Main opened the core's internals to
  its own packages, and the redesign repeats the same mistakes; both lines are evidence of features, not of
  the design. A door is public only when a view author, a validator author or a component author needs it.
  A door that is an implementation detail is refused with that reason and the doors that carry its feature.
- The owner, 2026-11-05: any component can be onboarded on the core's public surface. Fusion and Native get
  nothing an app does not.
- The owner, 2026-11-05: the core takes as few dependencies as it can, and each one is the owner's decision.
  Dependency injection is one. Every dependency is pinned to one version; at gate 1 (C7) the
  DI abstractions take one exact version per target framework, set beside System.Text.Json's 10.0.12. The owner's
  rule of 2026-11-11 moves both to the 10.0 line's latest patch, section 2.7's.
- The owner, 2026-11-06: we design a framework, not a one-off case. A host difference is the framework's to
  absorb behind one door on both hosts; the net48 time zone maps its Windows id to IANA by a table made once.
- The owner, 2026-11-06: the framework's views are `.cshtml` MVC views, on MVC 5 and ASP.NET Core MVC, never
  Razor Pages; the spec says "view" or "MVC view", and "Razor" only inside a code path.
- The owner, 2026-11-06, to be made unmistakable: the framework depends on no consumer. The dependency is
  inverted: Fusion and Native are consumers built on the core's public surface, and the core names none of them.
- The owner, 2026-11-06: Syncfusion and the native components are consumers of the framework, the dependency
  inverted. The core exposes only what onboarding a component needs, takes no vendor library (Syncfusion's
  DataManager is named: the framework's own typed request lifecycle feeds components), and onboards no new
  component itself: any developer onboards one. After each compaction, reread these decisions, `spec/NOTES.md`
  and the root vision, which the compact hook prints, so the design does not drift.
- The owner, 2026-11-06: null and undefined are never a state, in C#, in TypeScript, anywhere; a value that can be absent is a closed
  union, and null is only a value the data holds. The nuance, the owner's words: "That is about the framework, not about the
  value." A contract whose field is nullable (a birth country typed as a string or null) is valid, and its declaration says so (`string?`).
- The owner, 2026-11-07, after trying a component on a native input whose event hands promises: "yes, covering this
  is necessary along with harmony with other modules", then "Ok I let you complete the work as POC and improve design
  once ready I will try and I will try other features as well". The native input and the promise payload are completed
  as POC pages with their proof, the design gaps the walk found are closed in the POC where the core states the meaning,
  and the owner tries the result before gate 1.
- The owner, 2026-11-06: the slices are vertical in an app as in the framework (the owner's words are in
  `spec/NOTES.md`). An action that needs a model has a model of its own, plain, shared with no other view; an app
  shares a base class only for abstract members it enforces. README.md and the component onboarding skill teach
  it as the app's standard; the framework refuses nothing for it.
- The owner, 2026-11-06: no defensive code where a type or a check stops the bug; no closest match; fail loudly, so a
  bug surfaces and challenges the design. Tests are Playwright in a real browser, never jsdom, which is brittle.
  The reference components are built around JavaScript object complexity (dot notation, properties, callbacks,
  events) in several versions, to match Syncfusion's complexity when it is onboarded as a consumer. Analyzers are a
  harness written as .NET's open-source analyzers are, never another surface; a test's name, its arranged data and
  its assertion are each crucial, and their absence has cost months.
- The owner, 2026-11-06: before implementation, a proved plan. The core's modules with their coupling and cohesion
  found early; tools chosen so they are no burden; the spec's own work reviewed so it does not become another layer
  that breeds; a greenfield plan proven by POCs. The domain model that captures intent is sound, and onboarding is
  proven for a writable property, a readable one, dot notation, complex arrays, an event, a callback and the vendor's
  way of finding its JavaScript object. The fluent builder's naming is close and is improved. Gate 1 waits for the POCs.
- The owner, 2026-11-06: "I am totally fine with one assembly, but namespacing is logical [modularization]." The core
  is one assembly; each module is one namespace and one folder of the same name, its public and internal types
  together, and the namespace is the module boundary.
- The owner, 2026-11-07, after the MVC views POC: "go always remember, we are holding quality bar high, developer
  experience matter". Each door is judged by what a developer types in a real MVC view and what they meet when it
  goes wrong: a mistake surfaces where the view renders when the framework can see it, and otherwise the browser's
  error names the member and the cure.
- The owner, 2026-11-08: a rule the source states is the compiler's. A type stages the door; where no type can, an
  analyzer refuses it; a refusal where the view renders names what only the render knows (the app's options, a value
  read at run time, another view). Every compiler rule of both lines carries a verdict in the core design.
- The owner, 2026-11-08: parallel names are prohibited. One concept has one door, and a slice's door that repeats a
  core door (a link's own `Post` beside the pipeline's) is refused.
- The owner, 2026-11-08: every module works with every other, each HTTP thing is a typed JavaScript object whose members
  are sources and dot-walk (the response's status, headers and body, the page's URL, the request's fields), and main is
  the floor of features, never the bar of quality.
- The owner, 2026-11-10: publishing the NuGet packages, and how a developer uses them in an app (the framework's
  browser assets reaching both hosts), is part of the plan before the rewrite, at the same bar. The package ids stay the
  same, but for AlisReactive.FluentValidator's (below); Alis.Reactive.NativeTagHelpers ships as an empty package until it is written, after the rewrite, and so does
  Alis.Reactive.DesignSystem, since the key principle is the inverted dependency: nothing depends on a design system.
  Both were scope creep and need a redesign later, or leave: the structure reserves nothing for them, and their future is
  the owner's decision.
- The owner, 2026-11-10, asked what AlisReactive.FluentValidator ships, since the core implements the validation grammar
  without the FluentValidation library: "if not needed remove it that is better". The rewrite packs five of main's six
  ids. Of main's 113 FluentValidator doors on each target, 8 moved into AlisReactive and M8.F1 gives the other 105 their
  verdicts, 103 refused with their carriers and 2 kept (`spec/inventory/doors.tsv`). Main's `ReactiveValidator<T>` derives
  from FluentValidation's `AbstractValidator<T>`, so an app on main's release candidates drops the reference and moves
  each validator onto the core's `ReactiveValidator<T>`, whose `RuleFor` rules reach the browser in place of main's ClientRule calls.
- The owner, 2026-11-10, asked whether main's docs site (docs-site, deployed to GitHub Pages on each push to main, and
  tools/ApiDocGenerator, which writes its API page) survives the rewrite, after the redesign's line had dropped it:
  "Retire the site". The docs are README.md, packed as every package's readme, and the XML docs on the shipped surface;
  a line that says the docs carry something names the one that does, and `spec/REWRITE.md` names the unit that writes it.
- The owner, 2026-11-10, while the lead was restoring main's packages.config layout: "I'm not in favor of taking
  garbage from main. Like, do the right thing, keep the quality high, drop if you need to." Then: "quality pincipals
  must not degrade anywhere". This narrows 2026-11-05's "no feature lost" for main, whose lines are evidence of
  features and not of the design: what main ships stays when it holds the rewrite's bar, and leaves with its reason
  and evidence in `spec/REWRITE.md` section 3 when it does not; a door that leaves keeps its verdict in features_lost.
  Main's packages.config layout leaves.
- The owner, 2026-11-10: consumer packages stay separate, each kind of consumer its own package on the core alone and on
  no other consumer, since they differ (plain-DOM native elements against shadow-DOM web components). The line between
  coverage and consumers: the test consumers, ConformanceComponent and ConformanceElement, carry the framework's
  coverage in the conformance app and never ship; a shipped consumer's tests prove only what its declaration adds. A
  web components package is one more package id, the owner's decision after the rewrite.
- The lead, 2026-11-10, on the owner's "I let you decide now": `spec/REWRITE.md` holds the repository the rewrite
  builds (tree, slices, SliceTree, naming, harness, TLA+ owners, tools, shards, CI, packages, what retires) and its
  units, 26 then and 27 since the order of 2026-11-11 below. Two independent designs fed it; where they differed:
  vitest and PlanTests stayed as feedback, which the owner's decision of 2026-11-11 below replaces with a module's
  pure tests, no CSS ships, a fresh MVC 5 app proves delivery apart from the twin, only the Fusion pool gets the
  Syncfusion key, and every wait, budget and parallelism is measured before it is set. The units run in the order pages
  need doors after a walking skeleton, since a first-row unit has no page to prove it on; check.py places every feature
  in one unit and lands each test in the unit that brings the last door its screen parts need.
- The owner, 2026-11-11 (verbatim in `spec/NOTES.md`): "With regard to merge, rewrite wins. I mean, I don't understand
  the confusion here now." The lead had ended a turn before section 2.7's runner, since it touches the path the POC's
  suites run through, and had read the conformance project as keeping the POC's descriptor until `poc/` leaves. So:
  where the rewrite's design and an older line meet, the POC's runner and scripts today and main at the pull request
  that lands the rewrite, the rewrite's piece is written as its spec states it and the older line gives way. The POC,
  main and the redesign stay evidence; nothing of the rewrite is shaped to keep one of them running, and the lead
  stops for none of them. That "merge" is every place the lines meet is the lead's reading, the owner's to correct.
- The owner, 2026-11-11 (verbatim in `spec/NOTES.md`): "The schema is done. Only bugs will be addressed if found." The
  rewrite runs outside in: "once the CSHTML is there, all the open doors as per agreed schema, then you can write
  tests, the playwright ones. So those tests would fail, and then you can keep bringing one module at a time in the
  mix", a piece tested alone against the schema, and "when all the scenes or Lego pieces comes together, eventually
  the playwright test will pass". To the lead's three conditions on it: "why would u think otherwise? why we did all
  the TLA+ work for ?" The TLA+ specs fixed every ordering and named every step so that a test is written from the
  spec before the code, and the lead attaches no condition. The order: the schema's nodes and generated contract with
  the public surface as signatures (`spec/api` compiles it); every screen's view; every Playwright test from its
  promise, failing; then one module at a time in the slice table's order, Schema first, each half tested alone
  against the schema; a module is done when its tests pass and each fails on its planted defect. `spec/REWRITE.md`
  section 4 states the order as the decision of the same day below settles it. TEST013 is built to section 2.10's list, which counts a navigation as a gesture, and
  section 2.5's bindings check is U2's, by the owner's decision of 2026-11-10.
- The owner, 2026-11-11 (verbatim in `spec/NOTES.md`), after the lead argued the order of the rewrite: "ok i concede my
  position." The order after U2: U3 lands the seam and the surface whole and makes one thin path real (a plan
  renders, the runtime boots, a trigger runs a pipeline that sets an element's text); then one module a unit in the
  slice table's order, each unit owning its module's two halves and its pure tests, its browser tests turning green
  and failing on their planted defects in that unit; then Native; then Fusion. The argument that decided it: every
  door that renders a plan lives in the last core row, so in a strict row-by-row order no framework browser test
  passes before that row; the runtime's code that touches the DOM has no proof but Playwright, since its pure tests
  run in node with no DOM; and a module's done, its tests green and each failing on its planted defect, is then
  checkable only once, at the end, for everything. This is the order the outside-in decision above runs in, and
  `spec/REWRITE.md` section 4 states it with its units.
- The lead, 2026-11-11, within the owner's order of the same day (the surface as signatures, then one module a
  unit) and the owner's decision of 2026-11-06 (fail loudly, no fallback): a door U3 declares ahead of its module's
  unit throws `NotImplementedException` until that unit builds it. An inert door, one that renders its page and
  writes no plan, is a default no line states. Its cost: a screen whose doors are not built answers 500, so the
  gate's sweep of the app states that case when U3 writes the views. A signature's proof is the doc ids of the
  built core compared with the ids the fluent probe prints for `spec/api`, namespaces mapped by REWRITE 2.2. The
  owner can overrule it.
- The owner, 2026-11-14 (verbatim in `spec/NOTES.md`), on the tests U3 cannot write: "Okay, yes, you have the TLA plus
  schema, you have a great deal of knowledge already proved." A browser test that waits on a later unit, a startup
  call that throws until its unit, a host its startup builds, a door or a harness verb it builds, or a fact no spec
  line states, is written, failing, first in that unit, before its code; each harness verb beyond seed and gate lands
  with the first unit whose test uses it, and U3 is closed. Of the 469 placed browser tests, 330 stand written; the
  139 that wait land with their units.
- For this folder, the root rule against other gates, coverage maps, checklists and proof artifacts does
  not apply, and the matrices are an upfront grid by the owner's decision.
- Facts here come from the code at a SHA, a command's result line, or an oracle's source. A pilot's or
  an agent's draft is a lead until its cites are re-read at the source.
