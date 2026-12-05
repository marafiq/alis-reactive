# Alis.Reactive

A module is one folder and one namespace of the same name, and `SliceTree.txt` orders them: a slice uses only the
rows before its own. `spec/REWRITE.md` section 2.3 says why each row stands where it does.

## The standard

- A door is public only when a view, validator or component author needs it; everything else is `internal`. A new
  door is a line of `PublicAPI/<tfm>/PublicAPI.Unshipped.txt` in the commit that writes it, with its XML doc
  (`.claude/rules/docs.md`).
- U3 declares every door `spec/api` compiles, and a door's module's unit builds it. A door that is declared and not
  built throws `NotImplementedException`, so it is built or it fails loud: none renders a page it wrote no plan
  for. Its XML doc states what the spec decides for it, and its unit holds the doc true of what it builds. U3 builds
  the thin path's doors itself, the plan's two first. The same rule holds inside a built door: a part it has not
  built throws.
- The grammar's nodes are sealed, with `internal` constructors, and a unit never changes the grammar. They are
  `Schema/`'s, written from `spec/Core/schema.md`: a union is an abstract class that names each kind's class, a
  kind's class is its kind and then its union (`SetStatement`), a constructor takes every field and none is
  nullable. `Schema/PlanJson.cs` holds the options the plan is written with.
- The core discovers and invokes no member at run time. `BannedSymbols.txt` is what the build refuses in both hosts:
  a use of `System.Reflection`, `Activator`, a type found by its name, a compiled expression and a regular
  expression. A read of a type's identity is the owner's, listed by file and member in
  `tests/Alis.Reactive.ArchitectureTests/WhenTheCoreIsCompiled.cs`, which fails on any other and on an entry the
  core no longer reads; a read enters that list with the owner's yes (`spec/TypeKnowledge/decisions.md`). The ban reads uses, so a
  reflection type named in a declaration is the list's to refuse. The list reads the files the net10 host
  compiles; a file of the net48 host alone is read from U4 on, by N18.1's analyzer in each host's build.
- A module's two halves are written against the schema (`spec/Core/schema.md`): this folder writes the nodes, and
  the folder of the same name under `Alis.Reactive.Assets/runtime/` executes them.

## One rule for two hosts

A member whose signature or body differs by host is a partial member, declared once in the file both hosts compile
and implemented in each host's file; a type only one host has lives in that host's file. A net48 language error
means rework to what PolySharp polyfills.
