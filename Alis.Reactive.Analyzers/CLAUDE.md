# Alis.Reactive.Analyzers

The compiler's rules, packed inside AlisReactive: each analyzer is one line of the spec that the build runs. A folder
is named for the module whose lines its rules enforce; `Analyzers/` holds module 20's own, `ALIS009` to `ALIS013`,
`TypeKnowledge/` holds `ALIS023` to `ALIS025`, a declaration door's body and constants and an override's JSON name
and ignore, `PartialsAndSlots/` holds `ALIS041`, the plan a view opens and renders, and `ALIS044`, a door of the
framework handed `dynamic` or a plan opened over `object`, `ValuesAndSources/` holds `ALIS043`, a source .NET makes a
text of, and `ArrayLambdas/` holds `ALIS042`, a list's operation over a text, and the suppressors `ALIS026` and
`ALIS027`, a data lambda's read past a holder that holds null and a nullable's value.

## The standard

`.claude/rules/analyzers.md` holds how an analyzer, a suppressor and a test rule are written and proven, and loads
with any file here. What this project adds:
- A rule lands in the unit of the module whose line it enforces.
- A file's namespace is still the project's root namespace and its first folder.

## Refused here

| Forbidden | Refused by |
|---|---|
| A descriptor with no release row, or a row with no descriptor | the build (RS2000, RS2001) |
