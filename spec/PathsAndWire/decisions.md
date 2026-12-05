# Decisions: Paths and wire

Module 15 of `spec/CLAUDE.md`, which names every decisions file. A new entry is written at the top. Each entry dated
2026-12-02 or before stands word for word as `spec/CLAUDE.md` held it at 261fe87bc, in the order it had there; where
one says "above", "below", "here", "this file" or "this section", it means that file as it stood then.

- The owner, 2026-11-06: culture is the server's, never the browser's: the server is the truth, and every
  culture-dependent read or write of a number or a date in the browser follows the culture the view rendered
  under.
- The owner, 2026-11-06: Syncfusion is one consumer of the framework, its dependency inverted. Syncfusion
  works with camel-case JSON and with other naming, so the framework supports the JSON naming an app
  configures, not camel case alone.
- The owner, 2026-11-06: "follows the server" means the framework allows the server to decide. Example to
  think through, never a framework concept: a company has many communities, each with its own configured
  time zone. The framework offers the time zone a view renders under as the app's choice, as culture is.
- The owner, 2026-11-15: "Date - server is truth - I told u", "It will send timezone info", then "Date has eatn days
  worth of tokens". A date in the browser means what the server states: C# writes whether the value is a `DateTime`
  or a `DateTimeOffset` wherever the browser converts it, and the plan carries the view's time zone, so the browser
  chooses nothing. The runtime's conversions that stop because the shape does not say which (a `Date`'s text, a
  `Date`'s instant under a zone) take that statement from the plan, and no date question goes to the owner again.
- The lead, 2026-11-16, deciding N3.5's door, a form the line of 2026-11-15 gives the lead, from a Fable designer's
  work read at the source: `RequestTimeZone.RendersUnder` on the request's context, HttpContext on net10 and
  HttpContextBase on net48, keeps the chosen TimeZoneInfo in the request's Items under a key of its own, and each
  view's plan names that zone's IANA id where the view renders; a request that chooses none renders under the
  browser's clock (D3.12). D14.1 refuses plan state carried between views on the request; the zone is the app's
  choice for the request, as its culture is, which every view of the request reads and no view writes, so that line
  does not reach it. A zone passed to each view would let a partial render under the clock where its argument is
  left out. The net48 table is CLDR release-49's, pinned by its SHA-256 and written again by `scripts/check.sh`,
  and README.md carries the Unicode License V3 notice. M18.X1's first promise runs under net10 and the twin, where
  section 2.9 of spec/REWRITE.md places it. The owner can overrule it.
