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
- The lead, 2026-11-14, building `Choose` (N7.4): C# binds `test.Choose(first, second)` over two sources of a class that
  derives from `TypedSource<T>` (an element's `Text`, a declared `Property<T>`) to the form for two values, its `TValue` the
  source's class, an identity conversion that beats the form for two sources, so the plan would write each source as a
  JSON value. No type stages it apart, so that form refuses a value that is a source where the view renders, naming the
  type argument that binds the form for sources (`test.Choose<string?>(first, second)`). An analyzer refusing it at build
  and its X line wait for the owner.
