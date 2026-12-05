---
paths:
  - "**/*.cs"
---

# C#

## Formatting

A guard clause stays on one line, and CA1822 looks only at private members, because the plan's
`Version` must stay an instance member for the serializer to write it. Never
format by hand or by script. A rule raised in the root `.editorconfig` reaches code the solution does not hold, `poc/` and what `spec/api`
compiles against it: a newly raised rule is built over `spec/api` too before its commit (the lead's mistake, 2026-11-11).

## The public surface

- Before a change to the surface, read every caller and every affected file.
- Making an internal member public widens the surface: it needs the same reason and review as any
  other surface change (root `CLAUDE.md#what-governs-what`).
- A Fusion class is Fusion and the EJ2 class it renders; a Native class is Native and what it renders
  (`spec/REWRITE.md`, section 2.4).
- No member exists only to refuse a call: an overload or an operator marked obsolete as an error, or any member whose
  one purpose is to fail when a view calls it, is a door no author needs. A defect no type stages is refused by an
  analyzer, one line of the spec (`.claude/rules/analyzers.md`). The owner, 2026-11-13, verbatim: "why obsolete code
  is in re-write - get it right sir - it seems like u did not think through design - or have analyzer right".

Callback parameter naming convention (locked):

| Callback type | Parameter name |
|---|---|
| `Pipeline<TModel>` | `pipeline` |
| `BodyParts<TRequest>` | `request` |
| `QueryParts<TRequest>` | `request` |
| `JsonBody<TRequest>` | `body` |
| `MultipartBody<TRequest>` | `body` |
| `UrlEncodedBody<TRequest>` | `body` |
| `RequestDefaults` | `requests` |
| `Response<TRequest, TReply>` | the app's word for what it holds |
| `Failure<TError>` | the app's word for what it holds |
| `RowActivated<TRow>` | the app's word for what it holds |
| `ObjectMembers<T>` | the app's word for what it holds |

The rows name the types the callbacks hand (gate 2, `spec/NOTES.md`). A nested callback's `pipeline` hides the
enclosing one, since every pipeline writes to the block it is written in; no other parameter hides an enclosing
name, since nested callbacks read the replies around them.

## Fail-Fast, Not Fallback

Default thinking is throw, not fallback. Fallbacks hide bugs for hours because wrong
values propagate silently. A fallback exists only where the C# states it and the plan carries it, each the owner's
decision with its reason; none is an agent's.

- No string matching on type names (`GetType().Name.Contains(...)`) — create proper interfaces.
- No reflection hacks — use compile-time type safety.
- No "backward compat" shims — if the contract changes, update all consumers.
- If a third-party library lacks the interface you need, write your own.
- If it feels like a workaround, it IS a workaround — find the clean solution.

## Code Hygiene

Revealing names, variables close to use, no nesting, small single-purpose methods.
