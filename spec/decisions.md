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
- The owner, 2026-11-05: neither line's public surface is the contract. Main opened the core's internals to
  its own packages, and the redesign repeats the same mistakes; both lines are evidence of features, not of
  the design. A door is public only when a view author, a validator author or a component author needs it.
  A door that is an implementation detail is refused with that reason and the doors that carry its feature.
- The owner, 2026-11-05: the core takes as few dependencies as it can, and each one is the owner's decision.
  Dependency injection is one. Every dependency is pinned to one version; at gate 1 (C7) the
  DI abstractions take one exact version per target framework, set beside System.Text.Json's 10.0.12. The owner's
  rule of 2026-11-11 moves both to the 10.0 line's latest patch, section 2.7's.
- The owner, 2026-11-06: the framework's views are `.cshtml` MVC views, on MVC 5 and ASP.NET Core MVC, never
  Razor Pages; the spec says "view" or "MVC view", and "Razor" only inside a code path.
- The owner, 2026-11-06: the slices are vertical in an app as in the framework (the owner's words are in
  `spec/NOTES.md`). An action that needs a model has a model of its own, plain, shared with no other view; an app
  shares a base class only for abstract members it enforces. README.md and the component onboarding skill teach
  it as the app's standard; the framework refuses nothing for it.
- The owner, 2026-11-07, after the MVC views POC: "go always remember, we are holding quality bar high, developer
  experience matter". Each door is judged by what a developer types in a real MVC view and what they meet when it
  goes wrong: a mistake surfaces where the view renders when the framework can see it, and otherwise the browser's
  error names the member and the cure.
- The owner, 2026-11-08: parallel names are prohibited. One concept has one door, and a slice's door that repeats a
  core door (a link's own `Post` beside the pipeline's) is refused.
- The owner, 2026-11-08: every module works with every other, each HTTP thing is a typed JavaScript object whose members
  are sources and dot-walk (the response's status, headers and body, the page's URL, the request's fields), and main is
  the floor of features, never the bar of quality.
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
- For this folder, the root rule against other gates, coverage maps, checklists and proof artifacts does
  not apply, and the matrices are an upfront grid by the owner's decision.
- Facts here come from the code at a SHA, a command's result line, or an oracle's source. A pilot's or
  an agent's draft is a lead until its cites are re-read at the source.
