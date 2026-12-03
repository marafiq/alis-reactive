# Decisions: Values and sources

Module 2 of `spec/CLAUDE.md`, which names every decisions file. A new entry is written at the top. Each entry dated
2026-12-02 or before stands word for word as `spec/CLAUDE.md` held it at 261fe87bc, in the order it had there; where
one says "above", "below", "here", "this file" or "this section", it means that file as it stood then.

- Chosen within the owner's yes, 2026-11-07: a source carries the form its value is held in. A value written beside
  it (a condition's literal, `IfNull`'s fallback, `Choose`'s literal arm) is written in that form (D7.7, D8.10, POC
  13f-iii). Chosen within the owner's yes, 2026-11-09, gate 1's P8: who wrote a value decides its base form, the
  app's for what the server's JSON wrote and the live form for what a live object holds or hands, a payload declared
  as data included; the live form keeps the app's naming and its `RespectRequiredConstructorParameters` (the owner,
  2026-11-15) and nothing else its options set (every number a JSON
  number, every null written, no converter of the app's), so a live object takes a source in the app's form as held
  where the forms agree, a number held as text converted, an enum mapped by D9.13's rows, whose reads gate 1 granted
  (C37), and refuses anything else (X7.10); a literal JavaScript would read as another value is refused (X7.13); and
  the type check requires `[JsonPropertyName]` on a member it checks against a name the vendor declares (X17.48).
- The owner, 2026-11-06, confirming the scope of Decision 1: "that observation is correct", then "so having some sort of
  good explicit solution is needed". Every typed data read, not only a list's lambda, reads an absent member's start,
  and the plan states it: each step of a `data` read carries `start`, `nothing` or `unbound` (D4.2). The root CLAUDE.md's
  "Data reads as nothing when absent" describes main and the redesign, and changes when the rewrite lands.
- The owner, 2026-11-13, on the lead's line of 2026-11-12 that a door joining text waits for the owner's word
  (verbatim in `spec/NOTES.md`): "ok if its align with quality, specs tla+ covers it - then add it - consult fable
  xhigh to make sure its done right". A Fable agent at xhigh checked the form against the spec's lines, the schema and
  the TLA+ specs (TEXT-VERIFY-FABLE.md of the handoff folder), and the lead decided from its answer read at the
  source. A text joined from texts and sources is `pipeline.Concat(first, second, ..)` (N7.7), each part a `TextPart`,
  which C# converts a text and a source of any type to. The plan writes a `call` of the array's `join` over a `list`
  of the parts, so the grammar gains no kind and no operator: D6.6's array members gain `join` and D7.2's sources the
  joined text. The one premise no spec held, that C# hands `join` every part as a text, is Schema.tla's
  JoinedPartsAreTexts, which its mutant kills. An append to an element's text or HTML writes the content `set` that
  `Set` writes, whose stop over a held slot (D12.9, X12.12) no spec holds, so the append is declared after that
  ordering is written as a spec, as root CLAUDE.md requires, and the same spec covers `Set`. The lead's line of
  2026-11-12 on event.poc15's three cells stands: their promises read the source alone.
- The lead, 2026-11-14, building `Choose` (N7.4): C# binds `test.Choose(first, second)` over two sources of a class that
  derives from `TypedSource<T>` (an element's `Text`, a declared `Property<T>`) to the form for two values, its `TValue` the
  source's class, an identity conversion that beats the form for two sources, so the plan would write each source as a
  JSON value. No type stages it apart, so that form refuses a value that is a source where the view renders, naming the
  type argument that binds the form for sources (`test.Choose<string?>(first, second)`). An analyzer refusing it at build
  and its X line wait for the owner.
- The lead, 2026-11-15, landing a source's own form in a condition, a choice and a live write (D7.7, D8.10), from
  Codex's piece read at the source, under the owner's "I'll go with your recommendation" (2026-11-14): X7.10's
  message names the read and not its type, so no type's name is read and the owner's list is unchanged; a number a
  member's own number handling writes as text reaches a live member as its number by `as`, as the app's form's does;
  `In` over literal values compares a source in its own form by `Eq` (M3.D1); and a text test, an emptiness test or a
  list operation over a value its own converter writes whole throws `NotImplementedException` until a line states
  it. The owner can overrule it.
- The lead, 2026-11-15, building `Concat` (N7.7): a null list of parts throws `ArgumentNullException`, as the core
  throws for a null argument in four files, `Alis.Reactive/Validation/Checks.cs` among them; an
  `InvalidOperationException` stays the refusal of a meaning where the view renders (2026-11-14), and a null list
  states no meaning. A literal is judged at every depth against the contract it was written by, a member a derived
  type adds by the discriminator it is written under; an `object` member's number is written unjudged, since its
  JSON names no .NET type to judge it by. The owner can overrule it.
- The owner, 2026-11-17, on unit 3, a shape kind `enum` for `as`, the grammar production its design asks for, verbatim:
  "Okay, I'll go with your recommendation. Hopefully you have thought through the use cases where it is necessary.
  Don't lower the quality or bring stuff because you have short-sighted." Read by the lead: yes to the one
  production; the case list is settled before the build (the design's cases, checked by a read-only Codex
  inspection, each re-read at the source), and nothing is cut to land sooner. A source in the app's form set into a
  live object carries `as(value, enum)` wherever the two forms write an enum otherwise, the rows read from each
  form's own writing (D7.7, D3.13, X7.20); D19.2 closes the set at 53, and `spec/Schema/Schema.tla` holds `enum`
  among its shape kinds, one handler.
- The owner, 2026-11-18, answering the lead's ask on what an element's text shows for an enum, unit 3 as built having
  shown its number, since D7.7 counts an element's text a live write, verbatim: "Yes, I agree with the enum. If there
  is an intact ad, we'll see it later. Let's get back to the framework. So ship it." Read by the lead ("intact ad"
  is the dictation's rendering of "impact"): yes to the lead's recommendation. An enum set as an element's text or
  HTML shows the name the app's JSON writes, as before; the mapping to the live form is for a live object's members
  and for a method's or a plugin's arguments (D7.7, X7.20). Then the piece lands.
