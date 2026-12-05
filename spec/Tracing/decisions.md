# Decisions: Tracing

Module 26 of `spec/CLAUDE.md`, which names every decisions file. A new entry is written at the top. Each entry dated
2026-12-02 or before stands word for word as `spec/CLAUDE.md` held it at 261fe87bc, in the order it had there; where
one says "above", "below", "here", "this file" or "this section", it means that file as it stood then.

- The owner, 2026-12-03 (verbatim in `spec/NOTES.md`): U7's open pieces stay out of 1.0: README.md's startup example
  setting console from the host's development setting (N20.3), the span docs, the console harness and D20.8's net48
  fact. Its landed pieces and their 8 browser tests stay.
- The owner, 2026-11-06: OpenTelemetry tracing is in scope and baked into the design (Q20): it records how the
  framework processes a request from start to end, helps while developing, and is optional, never always on.
