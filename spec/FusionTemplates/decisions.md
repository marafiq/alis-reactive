# Decisions: Fusion templates

Module 22 of `spec/CLAUDE.md`, which names every decisions file. A new entry is written at the top. Each entry dated
2026-12-02 or before stands word for word as `spec/CLAUDE.md` held it at 261fe87bc, in the order it had there; where
one says "above", "below", "here", "this file" or "this section", it means that file as it stood then.

- The owner, 2026-11-06: templates have a typed way to write HTML, with much room to grow; keep it. It relies on
  Syncfusion's compile, and it stays the Fusion module's, not rewritten: it brings a JavaScript dependency the
  bundle always holds and no server dependency. The owner, 2026-11-10, raised a core template engine at gate 2 and
  reversed it the same hour, so the rewrite proceeds (verbatim in `spec/NOTES.md`): Syncfusion's engine stays through
  the rewrite, and a core engine returns only as the owner's own decision.
- The lead, 2026-11-13, landing module 22's three template types as signatures from a fork's work read at the
  source. The forms the fork took from the redesign stand: `Render` takes the view's plan as its own type
  parameter and returns the text a slice's template option takes (M22.D3); `EventButton` takes the core's
  `AppEvent<TPayload>` with no constraint, as the core declares none; `Badge` keeps the optional class
  "e-badge"; the three-argument `Img` is the template builder's alone; `Create<TModel>()` names the item as the
  builder does. Two names are the lead's: `Div` takes its content builder as `build`, the name every render
  helper gives its builder, and the smart text area's helper takes its options as `options`, the name of every
  other options callback, where wave 10 had landed `configure` for both. `When`'s branches stay `then` and
  `else`, M22.N2's. The owner can overrule each.
