# Decisions: Conditions

Module 3 of `spec/CLAUDE.md`, which names every decisions file. A new entry is written at the top. Each entry dated
2026-12-02 or before stands word for word as `spec/CLAUDE.md` held it at 261fe87bc, in the order it had there; where
one says "above", "below", "here", "this file" or "this section", it means that file as it stood then.

- The owner, 2026-11-06: conditions have had two syntaxes in views; there is one uniform syntax, a branch
  holds several statements, and a branch is a simple lexical scope, as a C# `{}` block is.
- The owner, 2026-11-06: branches that nest to any depth (D8.7, D8.8) are "golden".
- Chosen within Decision 2, 2026-11-06, on a probe: D16.11's reader refuses `IgnoreCase`, which D16.11 admitted with
  `CultureInvariant`. The sweep of the BMP's case pairs found no JavaScript flag that folds case as .NET does (166 pairs
  differ under "i", 100 under "iu", among them "s" against U+017F), and the "u" flag reads a negated class by code
  point. The door is both cases spelled ("[Aa]spirin"). The browser's copy carries no flag; its closed set of
  constructs, lookbehind among them, agreed in both engines on every probed input. The owner can overrule it.
- The lead, 2026-11-12, declaring M3.N1's text tests with the first views that call them: `Contains`,
  `StartsWith` and `EndsWith`, each with a literal or a source (N7.3), `Matches` with a literal pattern alone
  (D7.5), and `MinLength`, each an extension on `ITypedSource<string?>`, so a text without null is tested as it
  is, as a set takes one (D7.3 states it). The value tests and the membership tests are declared with the first view that
  calls each. The owner can overrule it.
- The lead, 2026-11-13, declaring M3.N1's value and membership tests as signatures, with the pages that first call them.
  `IsNull` and `NotNull` take a source of a nullable struct, so a test of an `int`, never null, is refused by the type
  (CS0452), and a source of any reference type, its non-nullable form as well, since the browser's data holds null where
  a declaration holds text: M3.X1 tests a record's Name, a `string`, that holds null. `IsEmpty` and `NotEmpty` take a
  text or a list; `In` and `NotIn` take the values or the source of a list, and `Between` two literals or two sources of
  a struct that orders, its nullable form as well, as N8.2's comparisons take theirs. The record's Name starts at null,
  as M3.X1 states, and the care panel's raise hands a record, none, or one with no member. M1.X10's third button
  raises a typed event from markup with no payload, the raise M1.N5 states, declared with its page. The owner can
  overrule each.
- The lead, 2026-11-14, building `Matches` (M3.N1) on D16.11's one reader, `Alis.Reactive/Conditions/BrowserPattern.cs`,
  the first row its three doors share: no X line writes a pipeline condition's refusal of a pattern, so it is X6.38's
  reason after "The pattern '{pattern}'", the subject X16.12 gives a rule's pattern, an `InvalidOperationException`
  as every refusal where the view renders. The owner can overrule it.
