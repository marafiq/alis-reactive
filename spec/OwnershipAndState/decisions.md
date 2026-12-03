# Decisions: Ownership and state

Module 18 of `spec/CLAUDE.md`, which names every decisions file. A new entry is written at the top. Each entry dated
2026-12-02 or before stands word for word as `spec/CLAUDE.md` held it at 261fe87bc, in the order it had there; where
one says "above", "below", "here", "this file" or "this section", it means that file as it stood then.

- Chosen within the owner's yes, 2026-11-07, POC 14e: D12.9 follows D14.6, since D14.1 refuses a record shared by the
  views of a response: a plan that sets the text or HTML of its own slot is refused where the view renders, and across
  plans the step stops in the browser, on a held slot's element or on an element that holds it. A slot is held while a
  live plan names it and while content a load or the server put in it has a live owner. An element's text and HTML
  mark their `set` as a content write.
- The lead, 2026-11-14, landing `SlotHolds.tla`, module 18's, the ordering of D12.9's content write over a held slot,
  from a Fable agent's design at xhigh (SLOTHOLDS-FABLE.md of the handoff folder) read at the source and run by the
  lead. No spec held that ordering, which `Set` writes and every door that writes a content `set` shares, so it is
  written before such a door is declared, as root CLAUDE.md requires. It is a spec of its own, since Ownership.tla
  holds no slot outside its card, no element around a slot and no write, and module 18's Boundaries now give it the
  holds a slot keeps. A page and a card, the slot the card is loaded into, the card's own slot and a notes slot
  outside it, from three boots of what the server put there: five invariants, each killed by its mutant
  (OwnSlotUnchecked, ContentPlanHoldsNothing, SlotOwnerHoldsNoKey, OwnElementOnly, HoldSurvivesRelease), each mutant
  failing its own invariant wherever it fails any, and twelve witnesses. Three carriers stated the hold of a live plan
  alone, where D12.9 holds a slot by its content too: schema.md's `set` row, R14.7 and X12.12's last sentence say both
  now. R14.7's one error names the first held slot at or inside the element in document order, so an element that
  holds several names one. The owner can overrule each.
- The lead, 2026-11-14, writing the four pages that test `SlotHolds.tla`'s invariants beside X12.12's first, read
  against the agent's six cases in SLOTHOLDS-FABLE.md. Each promise is a page of its own on the record screen, as a
  care promise is: the shift tray, a card's step over the slot it was loaded into; the team board, a page's step over
  an element that holds a held slot; the visit desk, a page's step over an empty slot an open card's plan names; the
  night log, content a closed card loaded into a slot outside it, which stays held until that slot unloads. A step
  that stops is read by the status the step before it sets, which the step after it would overwrite, and the console's
  one error is read after that status, as a promise whose error words no line states is read; X12.12's first test
  reads its error now, which its promise named and its test had left out. The agent's fifth case, a slot whose only
  plan left, is the opposite case of the first, the visit desk's and the night log's, each a different way the hold
  leaves, so it has no page of its own; the team board's opposite is an element that holds no slot, since the page's
  own slot is held while the page lives. The append's case lands with its door. The owner can overrule each.
- The owner, 2026-11-15, asked for the grammar's 52nd kind with its example (a slot's plan listening to the page's
  pump by its id, whose host restarts it before the slot unloads): "approved", then "TLA+ must be updated". A `listen`
  on a component reached by its element's id carries the release `located`, which names the object id whose element
  the step reaches the object by: the release reads that element when the step listens and removes the listener only
  while it still holds the object where its vendor's `locate` finds it (D12.5, D12.8), so its vendor needs no element
  path and the runtime infers nothing from the step's object. D19.2 closes the set at 52, and `spec/Schema/Schema.tla`
  holds `located` among its release kinds, one handler each.
