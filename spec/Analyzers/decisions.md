# Decisions: Analyzers

Module 20 of `spec/CLAUDE.md`, which names every decisions file. A new entry is written at the top. Each entry dated
2026-12-02 or before stands word for word as `spec/CLAUDE.md` held it at 261fe87bc, in the order it had there; where
one says "above", "below", "here", "this file" or "this section", it means that file as it stood then.

- The owner, 2026-11-12 (verbatim in `spec/NOTES.md`), after the lead had put ALIS041's reach on MVC 5 to the owner
  three times: "I think it's a non-issue at this point", "I am not understanding why you are fussing over it. The
  MVC5 is compiled the way the documentation says." On MVC 5 ASP.NET compiles a view where it first renders, so no
  analyzer reads it at build. A view there that never renders its plan shows a page whose handlers do nothing, the
  first time its developer opens it, as on both older lines today; README says so with the net48 delivery, and it
  is no work of the rewrite. The lead's rule from it: a limit that shows itself the first time a developer opens
  the page, and that both older lines share, is stated once, in the notes and in the unit that documents it, and
  is no item for the owner.
- The owner, 2026-11-15, asked whether the analyzers that repeat a refusal where the view renders wait until after
  1.0: "I am okay for analyzers to wait. It was to drive quality." The analyzers no unit has built wait until after
  1.0, U11's and U13's among them; each meaning they would guard at build stays held by its refusal where the view
  renders and its browser test, and a unit whose open pieces are such analyzers closes on its browser tests.
