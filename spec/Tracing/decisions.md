# Decisions: Tracing

Module 26 of `spec/CLAUDE.md`, which names every decisions file. A new entry is written at the top. Each entry dated
2026-12-02 or before stands word for word as `spec/CLAUDE.md` held it at 261fe87bc, in the order it had there; where
one says "above", "below", "here", "this file" or "this section", it means that file as it stood then.

- The owner, 2026-12-03 (verbatim in `spec/NOTES.md`): U7's open pieces stay out of 1.0: README.md's startup example
  setting console from the host's development setting (N20.3), the span docs, the console harness and D20.8's net48
  fact. Its landed pieces and their 8 browser tests stay.
- The owner, 2026-11-06: OpenTelemetry tracing is in scope and baked into the design (Q20): it records how the
  framework processes a request from start to end, helps while developing, and is optional, never always on.
- The lead, 2026-11-10, within gate 1's C8 and gate 2's G13: N20.2's default ships the OpenTelemetry adapter as one more
  id, AlisReactive.OpenTelemetry, beside the five of main's six that stay, since D20.2 keeps it out of the core, and the
  core's net48 references take System.Diagnostics.DiagnosticSource (D20.8). Every pin in `spec/REWRITE.md` section 2.7 is
  one exact version: the net48 references confirmed by a restore at those versions, the adapter's three npm packages by
  an install with every peer met.
- The owner, 2026-11-17, answering the lead's ask to mark a refused check's stop in the plan, verbatim: "yes
  approved". Read by the lead: the stop node carries its cause, a check that refused or a stop the view wrote,
  written by the C# that writes the stop, so the runtime records a refused check as the event alis.refused and a
  written stop as alis.stop, each with its reason (D20.4), and reads no reason's text to tell them apart; a grammar
  change, the owner's.
- The lead, 2026-11-17, correcting the ask above, the lead's mistake: no door writes a stop on any line (spec/api,
  spec/Fluent, main, the redesign); a check that refused writes every stop (FormChecks.cs, RequestChecks.cs), so a
  cause would hold one value no plan varies. No grammar change landed and the yes is unused: the stop's row says a
  check writes it, the runtime records it as alis.refused with its reason, and alis.stop names a pipeline the page or
  its data halts (D20.4). A door that writes a stop from a view is a new production, asked with its use case.
