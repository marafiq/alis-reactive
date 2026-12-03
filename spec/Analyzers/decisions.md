# Decisions: Analyzers

Module 20 of `spec/CLAUDE.md`, which names every decisions file. A new entry is written at the top. Each entry dated
2026-12-02 or before stands word for word as `spec/CLAUDE.md` held it at 261fe87bc, in the order it had there; where
one says "above", "below", "here", "this file" or "this section", it means that file as it stood then.

- The owner, 2026-11-06: "In the model, in the CSHTML, let's have a rule that both has to be same. Override cannot
  change it." An override keeps the JSON name and the write of the member it overrides. A read names the member as
  the class that declares it names it, and the class the read starts from must write that name. An override that
  changes either is the analyzer's to refuse at build (N18.5, built in POC 13f as ALIS025) (D18.3). The owner
  approved the solution the same day.
- The owner, 2026-11-11, as the next session read the POC's analyzers (verbatim in `spec/NOTES.md`): "i never said use
  poc analyzer as verbatim, do you know how to write good analyzers?" The handoff had asked for authoring rules read
  "from what the POC's analyzers already do"; that clause is void. An analyzer, a suppressor and a test rule are written
  as .NET's own are, and `.claude/rules/analyzers.md` holds how, loaded where an analyzer or its cases are opened: one
  id for one line of the spec, tracked in release files the build compares with every descriptor; semantic reads only;
  cases on Microsoft.CodeAnalysis.Testing, a refused case for each message and an accepted case one fact away for each
  condition. The analyzers of main, of the redesign and of the POC are evidence of the rules and their cases, and the
  unit that lands a rule writes it to that file.
- The lead, 2026-11-11, within the owner's decisions of 2026-11-06 (an analyzer is written as .NET's own are and
  enforces one line of the spec) and of 2026-11-08 (a rule the source states is the compiler's): ALIS009's conditions
  are M20.D7's. `dynamic` is refused as `object` is, and a delegate's and an expression's type arguments are read. A
  string is read by the words of its parameter's name, as .NET's CA1054 reads a URI parameter's, over a closed list of
  sixteen words that holds every name both lines matched whole and "param", from main's doors that key a request by a
  string. The build reads the name and never what the string means, so a member-naming string under another name
  passes it and is read in the package's PublicAPI text. The exemption is
  `Alis.Reactive.Declarations.TypedDslExemptionAttribute`, on the row below Vendors and Plugins. The rule's reach to a
  declaration and a render helper in a compilation with no slice table lands in U13, with the types it reads. The owner
  can overrule each.
- The owner, 2026-11-12 (verbatim in `spec/NOTES.md`), after the lead had put ALIS041's reach on MVC 5 to the owner
  three times: "I think it's a non-issue at this point", "I am not understanding why you are fussing over it. The
  MVC5 is compiled the way the documentation says." On MVC 5 ASP.NET compiles a view where it first renders, so no
  analyzer reads it at build. A view there that never renders its plan shows a page whose handlers do nothing, the
  first time its developer opens it, as on both older lines today; README says so with the net48 delivery, and it
  is no work of the rewrite. The lead's rule from it: a limit that shows itself the first time a developer opens
  the page, and that both older lines share, is stated once, in the notes and in the unit that documents it, and
  is no item for the owner.
- The owner, 2026-11-13 (verbatim in `spec/NOTES.md`), on the lead's proposal of an operator that would refuse a
  source joined into a text by `+`, and on D6.10's twelve overloads that refuse a list's operation over a text: "why
  obsolete code is in re-write - get it right sir - it seems like u did not think through design - or have analyzer
  right". No member exists only to refuse a call: a door no author needs is no door, and a defect no type stages is
  the analyzer's to refuse at build, by the owner's decision of 2026-11-08. The twelve overloads leave with the
  analyzer line that takes their refusal, and the text a source is joined into by .NET gets a line of its own; a Fable
  agent at xhigh designs both rules (TEXT-ANALYZERS-FABLE.md of the handoff folder), and the lead decides them from
  its answer read at the source.
- The owner, 2026-11-13 (verbatim in `spec/NOTES.md`), to the lead's recommendation from that answer: "Okay, go ahead,
  add it to recommendation. So it is right. I already said yes." ALIS043 (N18.17), a source .NET makes a text of,
  lands in U3, since the thin path's text door takes any .NET text and such a page shows the source's type name today;
  ALIS042 (N18.16), a list's operation over a text, lands with its door in U11, where every operation throws until
  then. The analyzer agent's line it numbered X7.17 is X7.19, since X7.17 and X7.18 hold the joined text's browser
  promises.
- The owner, 2026-11-15, asked whether the analyzers that repeat a refusal where the view renders wait until after
  1.0: "I am okay for analyzers to wait. It was to drive quality." The analyzers no unit has built wait until after
  1.0, U11's and U13's among them; each meaning they would guard at build stays held by its refusal where the view
  renders and its browser test, and a unit whose open pieces are such analyzers closes on its browser tests.
