# Decisions: Native components

Module 24 of `spec/CLAUDE.md`, which names every decisions file. A new entry is written at the top. Each entry dated
2026-12-02 or before stands word for word as `spec/CLAUDE.md` held it at 261fe87bc, in the order it had there; where
one says "above", "below", "here", "this file" or "this section", it means that file as it stood then.

- The owner, 2026-11-10: the Native components are great consumers and are written for real, with the dependency
  inverted: NativeToast, NativeDrawer (main's panel) and the common components (text box, check box, drop-down, radio
  group, check list, text area, button, hidden field, action link) are production components on the core's public
  surface only.
  The app-level components serve a legacy app's layout, where a drawer, toast or confirm appears in a target the layout
  holds, as main designed them; the rewrite keeps that meaning and decides its form from the facts. The Native
  components are written to the highest bar: a component-writing expert's review, and the strictest TypeScript lint
  the repo can hold, so the code is held to it.
- The lead, 2026-11-12, where two more lines of the plan meet: U3 writes every screen's view, and U23 writes the
  Native components. A view that holds a Native component does not compile without its declaration and its
  render helper, so U3 declares each slice with the first view that holds it: the declaration member for member
  from its line of `spec/NativeComponents/module.md` and its feature's proposed sentences, the render helper as
  a signature that throws until U23 builds it, as a core door does. `NativeTextBox` is the first (M24.N1, M24.N9),
  with the core's doors it stands on: `IInputComponent` and `ComponentInput.Of` (M7.N3) and the field's options,
  `InputFieldOptions` (M7.N2), in `InputsAndIds`, placed by P1; a field's `Render<TComponent>` takes an input
  only (M7.X2). The text box's `Type` is not declared: N18.4 sent its form to gate 2, its line writes none and
  neither the POC nor `spec/api` compiles one, so by G13 it comes to the owner with a form before U23. The owner
  can overrule each.
- The lead, 2026-11-12, landing the seven remaining component slices of module 24 as signatures, a fork's work
  read at the source: `NativeButton`, `NativeCheckBox`, `NativeCheckList`, `NativeDropDown`, `NativeHiddenField`,
  `NativeRadioGroup` and `NativeTextArea`, each from its line of `spec/NativeComponents/module.md`, to the text
  box's exemplar. They are declared ahead of their first views, since the validation cells, the refusal pages
  that wait and every care screen hold one. A member whose parameters no line states takes the form both older
  lines share, a parameter named as the text box and the core name theirs. Three things are left out, each
  reported, none invented: `Type` of the button and of the text box (N18.4, the owner's form); the three methods
  of the click's payload, whose declared form no line gives; and `[Mirrors]` on the check list, whose element
  type no line gives a TypeScript module. The click payload's numbers are `int` where the DOM
  standards type a long and `double` elsewhere, lib.dom's `number`, to be held by the contract check in U23. The
  owner can overrule each.
