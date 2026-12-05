# Decisions: the harness and its tools

A file no module owns, named by `spec/CLAUDE.md` with every decisions file. A new entry is written at the top. Each
entry dated 2026-12-02 or before stands word for word as `spec/CLAUDE.md` held it at 261fe87bc, in the order it had
there; where one says "above", "below", "here", "this file" or "this section", it means that file as it stood then.

- The owner, 2026-11-06: the TLA+ work must be good in code, not hypothetical. A model invariant that restates its
  own action proves nothing; a model earns its place only over interleavings, and each of its invariants is a named
  Playwright test on the code it models.
- The owner, 2026-11-10: the TLA+ specs and every tool the spec built carry over to the rewrite, so a feature asked for a
  month later starts from what the repo holds, never from rediscovery. The spec is the repo's feature workflow: its
  living checks run in CI, its test specs are bound to the tests and its TLA+ actions to the harness's gates by name.
- The owner, 2026-11-11 (verbatim in `spec/NOTES.md`): "use latest stable versions sir except where sf is pinned for a
  reason", and of the tools, "i m shocked that tooling quality was not addressed". Section 2.7's pins had been copied
  from what the tree held. The lead's holds, each the owner's to lift: the
  analyzers compile against Roslyn 4.14.0, Visual Studio 2022's last compiler, since a compiler below an analyzer's
  Roslyn refuses to load it; what runs in a host follows the net10 host's 10.0 line (the net48 references, the hub's
  client); TypeScript and Microsoft.AspNetCore.Mvc.Testing are held by a peer range and by net10.0. The SDK is
  11.0.100 and Node 26.13.0. Dependabot proposes every newer stable version, majors among them, and the nightly
  workflow compares the tools it does not read; a finding of either package audit fails the checks.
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
- The lead, 2026-11-12, on the clause REWRITE 2.5 had U3 add to the bindings check, a view's module namespaces held
  to its test's feature and parts: it is left out. As worded it refuses the view of 430 of the 452 placed tests,
  since every view that opens a plan names the two namespaces P2 and P3 fill with every module's doors, and
  app.json names no view for a test, so it reads a screen and one test's part clears every view. A test landed
  before a door its page calls fails its unit's run, since a door that is not built throws, and the cure is a part
  in its placement. It was put to the owner as one line and not taken up, and it is no principle, closed rule or
  scope: a guard no view needs yet. The exact form, a page named by each placement and a reader of the doors each
  view calls, is a new check, which the owner's yes of 2026-11-14 below lets in.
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
