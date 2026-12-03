# Decisions: Schema

Module 14 of `spec/CLAUDE.md`, which names every decisions file. A new entry is written at the top. Each entry dated
2026-12-02 or before stands word for word as `spec/CLAUDE.md` held it at 261fe87bc, in the order it had there; where
one says "above", "below", "here", "this file" or "this section", it means that file as it stood then.

- The lead, 2026-11-11, landing the grammar (U3) within D19.1 to D19.9 and the owner's decision of the same day
  that the schema is done and only its bugs are addressed. The grammar's classes are `Alis.Reactive/Schema`'s, the
  module table's name, where N19.1 and N19.2 name the redesign's `Grammar`. A kind's class is its kind and then its
  union (`SetStatement`, `LitExpression`), which the contract generator holds. A path that takes no `each` is a list
  of `PathStep`, a member or an index, and a registration's path is a list of `RegistrationStep`, which adds `each`:
  one type for both would give `each` a second handler in every path walk (S4, S5). Two gaps met in schema.md are
  the owner's to settle, each built at the reading that adds no kind and no null: a `lit`'s value is the JSON C#
  wrote, since schema.md's `includes` writes the view's list as a `lit` where the `lit` row says a scalar or null;
  and a container's `live`, "none, or the `Live`", is a list of at most one `Live` (S2). The owner can overrule each.
- The owner, 2026-11-17 and 2026-11-23 (verbatim in `spec/NOTES.md`): the seven operators no C# writes, `add`, `sub`,
  `mul`, `mod`, `neg`, `finite` and `merge`, leave the grammar so the framework reaches 1.0. The table "After 1.0" of
  `spec/NOTES.md` holds each, what the rewrite writes in its place and what brings it back: an arithmetic operator
  returns with .NET's meaning for each number type, as the sums are written (D6.11), through `spec/Schema/Schema.tla`'s
  `Operators` first.
