# Decisions: Elements

Module 5 of `spec/CLAUDE.md`, which names every decisions file. A new entry is written at the top. Each entry dated
2026-12-02 or before stands word for word as `spec/CLAUDE.md` held it at 261fe87bc, in the order it had there; where
one says "above", "below", "here", "this file" or "this section", it means that file as it stood then.

- The lead, 2026-11-12, declaring the door five bench cells, M5.F1's sentences and X3.8's page call, an element's
  text set from a source that is no text: `Text` and `Html` are each an `ElementContent`, a class of `Elements`
  that reads as a source of text and whose `Set` takes a text literal or a source of any type. M5.N1 named each a
  string property "taking a literal or any source of D7.2", and a string property takes a source of text alone
  (D7.3), so its own sentence did not compile; both older lines take a source of any type there, and an overload
  on the string property would reach every component's. D7.3 and M5.N1 state it. A literal that is no text at an
  element's text, X3.13's and X3.14's dates, is declared with the first of their pages. The same commit gives
  the bench its component's builds: a world names one (`ComponentVersion` of the world contract, the versions
  `spec/Reference/native.json` lists) and the page starts its component as that build. The owner can overrule each.
- The lead, 2026-11-14, declaring the append to an element's text or HTML on `SlotHolds.tla`, from the form
  TEXT-VERIFY-FABLE.md of the handoff folder gives, read at the source: `ElementContent.Append` takes a text or a
  source of any type, as `Set` does, and writes the content again with the value after it, the `set` a `Set` of
  `pipeline.Concat(content, value)` writes, so it is a content write and stops over a held slot as `Set` does (M5.N1,
  D12.9). It throws until module 5's unit builds it. Both `Text` and `Html` take it, as M5.N1's one `ElementContent`
  gives both, and `Html`'s append makes the element's children again, which the owner decides: keeping it costs
  nothing, and refusing it on `Html` splits `ElementContent` into two classes. The append's own case is M5.X4, a value
  that reads nothing adds nothing and the step after it runs; an append to an element the page lacks stops as every
  element step does, M5.X1's meaning (D4.1), so it has no page of its own; the append over a held slot is X12.12's
  sixth page. The owner can overrule each.
- The lead, 2026-11-14, deciding the append's form by the owner's answer to keep or split `Html`'s append, verbatim in
  `spec/NOTES.md`: "i would opt for two things, better experience of dev, and quality". Neither: in Chromium 156 a
  write of `textContent` or `innerHTML` to the content with the value after it made new nodes, so a listener, a
  mounted component, a typed value and the focus were lost, while `append` and `insertAdjacentHTML("beforeend", ...)`
  kept all of them. From a Fable agent's design at xhigh (APPEND-FORM.md and PROMISES.md of the session's scratch
  folder, read at the source), `Text.Append` and `Html.Append` keep their place and signatures and write a `call` of
  the element's `insertAdjacentText` and `insertAdjacentHTML` at "beforeend", the value's joined text, run only where
  that text is not empty, since an empty insert adds a text node of no length in that browser. It removes nothing, so
  it is no content write and no hold stops it; what it adds holds the slot for no one and leaves at that slot's next
  load or unload. `SlotHolds.tla` gains the add, its sixth invariant AStepOverWhatAStepAddedWrites and the mutant
  AddedContentHolds, TLC green with each of the six mutants failing its own invariant alone. X12.12's sixth promise
  becomes M5.X5's first, the hour log, whose append adds where a set from Clear the hour stops, and M5.X5 gains three:
  a set over a slot that holds only what a step added writes, what a step added leaves at its slot's unload, and an
  append beside a typed box and a button keeps both. This reverses the lead's line of 2026-11-14 that declared the
  append as a content set. The owner can overrule each.
