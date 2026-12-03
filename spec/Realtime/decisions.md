# Decisions: Realtime

Module 10 of `spec/CLAUDE.md`, which names every decisions file. A new entry is written at the top. Each entry dated
2026-12-02 or before stands word for word as `spec/CLAUDE.md` held it at 261fe87bc, in the order it had there; where
one says "above", "below", "here", "this file" or "this section", it means that file as it stood then.

- The owner, 2026-11-06: "Let's drop real time from .NET 4.8." Realtime is net10's alone: its doors are on net10's
  surface only, the net48 realtime rows of the inventory stay, marked out, and no check counts them as lost.
- The owner, 2026-11-17, answering the lead's ask on the hub's client, verbatim: "yes on hub.clinet." Read by the
  lead: a hub's plugin data carries its `waits` (D21.13) and its `client`, the versioned URL of SignalR's client,
  which the C# writes, and the core loads that client once, when the first plan that names a hub starts, where D21.1
  said the view links it; a page whose plans name no hub loads no SignalR client (X21.5), and a load that fails is a
  failed try of the hub's start (Realtime.tla's Connect); a grammar change, the owner's.
