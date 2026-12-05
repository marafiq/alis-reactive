# Decisions: Plugins

Module 13 of `spec/CLAUDE.md`, which names every decisions file. A new entry is written at the top. Each entry dated
2026-12-02 or before stands word for word as `spec/CLAUDE.md` held it at 261fe87bc, in the order it had there; where
one says "above", "below", "here", "this file" or "this section", it means that file as it stood then.

- The owner, 2026-11-06: plugins are an integral part of the design, where customization is needed and a
  better developer experience can be offered; the request lifecycle calls into a plugin in a typed way,
  as every block does.
