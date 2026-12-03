# The World area

The conformance app's own standard is `tests/Alis.Reactive.Conformance.App/CLAUDE.md`; this is its World area's.

- The World area scopes data, gates and caches to a test's world by the cookie `"world"`, in Development alone. A
  document's request that carries no world gets a new one, so a person runs the app as a test does; any other request
  with no world gets none. Its host endpoints stand for a component's host (`HostOrders.cs`):
  `../Components/component-host.ts`, on every page the conformance script runs, waits for an element's id at
  `WorldEndpoints.HostOrders`, restarts the component the conformance library mounted there, destroying the object,
  emptying the element and building a new object from the element's start one generation on, and reports to
  `WorldEndpoints.HostDone`, an empty report when the element holds the new object and the sentence of what failed
  otherwise; `TestWorld.Restart` posts the order to `WorldEndpoints.HostRestart`, which answers when the report comes,
  409 with its sentence when it names a failure, and the world's end answers a waiting page with no order.
- `WorldData.cs` keeps a world's gates by action and endpoint: an endpoint's filter reaches its gate with its own
  address, and takes the first hold not yet held that names it before one that names none; a second arm at one action
  and endpoint queues a hold behind the first, and the arm's answer numbers it. An MVC action a test holds at the
  answer gate carries the filter `AtTheAnswerGateAttribute.cs`, which reaches the gate with the action's own address
  (`WordDeskController.cs`); another gate gets its filter with the first page whose test holds it. The word slip, an
  action of the same controller, writes the world's word with MVC's JSON options, which the host sets, since the World
  area's minimal endpoints write with the HTTP options, which no host sets.
- The host `tracing` (`../AppHost.cs`, `CollectorArea.cs`) exports the page's spans through the OpenTelemetry adapter
  and the server's activities of the source Alis.Reactive to `Collector.cs`, which keeps them by world.
  `RendersSampler.cs` records a request that carries no traceparent only when it renders a page of a world whose seed
  leaves its render recorded, so every fetch follows its own header's flag. The host listens on two addresses, and the
  second is another origin (`SecondOrigin.cs`) that allows the page's origin and the trace headers by CORS and logs
  each request it receives. The collector's page lists a world's spans as a tree, a line a span with its outcome,
  status and resend count, the validator, rule set and failure count of a check, and each event with its attributes; a
  server activity sits under the nearest span it descends from through activities of other sources, so an endpoint's
  check sits under the attempt it answered (`CollectedSpan.cs`). Its search lists the lines of the spans whose name,
  attributes or events hold the text, beside a status that counts them, and the page redraws as spans arrive
  (`collector.ts`); the echo page lists each attempt's traceparent by the span it names, and baggage.
- `WorldCache.cs` is the app's distributed cache in Development, each key under its world, and `CachedRounds.cs` is
  the fragment a seed puts there, as a release of the framework rendered it.
