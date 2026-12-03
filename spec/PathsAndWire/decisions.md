# Decisions: Paths and wire

Module 15 of `spec/CLAUDE.md`, which names every decisions file. A new entry is written at the top. Each entry dated
2026-12-02 or before stands word for word as `spec/CLAUDE.md` held it at 261fe87bc, in the order it had there; where
one says "above", "below", "here", "this file" or "this section", it means that file as it stood then.

- The owner, 2026-11-06: dates and time zones were not done right or to the standards; the spec states each
  date form by the standard it follows and pins each host's reading and writing of it by a probe.
- The owner, 2026-11-06: culture is the server's, never the browser's: the server is the truth, and every
  culture-dependent read or write of a number or a date in the browser follows the culture the view rendered
  under.
- The owner, 2026-11-06: Syncfusion is one consumer of the framework, its dependency inverted. Syncfusion
  works with camel-case JSON and with other naming, so the framework supports the JSON naming an app
  configures, not camel case alone.
- The owner, 2026-11-06: "follows the server" means the framework allows the server to decide. Example to
  think through, never a framework concept: a company has many communities, each with its own configured
  time zone. The framework offers the time zone a view renders under as the app's choice, as culture is.
- Chosen within the owner's yes, 2026-11-07: a date or an instant that reads nothing writes no text, and a request sends
  it by D9.10's table: a `DateTimeOffset` is left out and binds its start, a `DateTimeOffset?` binds `null` (D3.8,
  `spec/PathsAndWire/DateWire.tla` NothingWritesNoText). The redesign's earliest moment was the start of a non-nullable member with no
  initializer, which leaving it out binds; sent always, it bound a nullable as that moment and overrode an initializer.
  The owner can overrule it.
- The owner, 2026-11-15: "Date - server is truth - I told u", "It will send timezone info", then "Date has eatn days
  worth of tokens". A date in the browser means what the server states: C# writes whether the value is a `DateTime`
  or a `DateTimeOffset` wherever the browser converts it, and the plan carries the view's time zone, so the browser
  chooses nothing. The runtime's conversions that stop because the shape does not say which (a `Date`'s text, a
  `Date`'s instant under a zone) take that statement from the plan, and no date question goes to the owner again.
- The lead, 2026-11-15, landing the owner's date line in the conversions, built by Codex from a scoped brief and read
  at the source: the string shape carries "date" ("none", "date" or "instant") and "negativeZero", the text the
  declared number type writes for minus zero on the rendering host under the view's culture; the instant shape carries
  "from"; the number shape carries "overflow" ("infinity" for net10's double and float, "nothing" for every other
  type and host); and each object field is a `FieldConversion` whose "nothing" is "omit" or "null", as the member's
  JSON binding reads it. An item that converts to nothing joins a list's text as empty text, as .NET joins a null. A
  wall time daylight saving skips or repeats takes the zone's standard offset, as .NET's GetUtcOffset gives it on
  net10 (D3.12 cites the probe), its net48 half resting on the same API's documentation;
  under the browser's clock the browser reads it, since the server names no zone then. The owner can overrule each.
- The owner, 2026-11-15, on P8's live form, given the lead's two options and its recommendation: "I'll go with your
  recommendation, though I don't fully understand the context yet. But let's go with your recommendation." The live
  form keeps the app's `RespectRequiredConstructorParameters` (`Alis.Reactive/PathsAndWire/AppJson.cs`), since the
  setting says what the data must hold, not how a value is written: a constructor parameter live data lacks stops a
  read through its holder, as the server's binding refuses it (D4.2, X4.10).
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
