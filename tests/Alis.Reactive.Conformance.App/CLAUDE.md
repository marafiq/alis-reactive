# Alis.Reactive.Conformance.App

The care home conformance app: every browser test runs on one of its screens (`spec/Reference/app.json`). It is
built on the shipped projects as an app builds on the packages, and `.claude/rules/views.md` holds the standard of
its views.

- The app proves the framework as an app uses it: the doors together on one screen, and never one door alone on a
  page of its own as the whole proof (the owner, 2026-11-18: "Can you write one complex test page with combinations?
  That is what Conformers app was supposed to", after 798 views proved each door apart; 2026-11-07: "an http request
  goes out and return complex object which involve complex operations with conditions"). A care screen is a combined
  screen. It holds, together, what the owner listed: a chained and a parallel request; GET, POST, PUT and DELETE; a
  header, a query and a hidden field; a value from another component, one another plan rendered among them; if, else
  if and else, nested, joined by and, or and not; a reply's body and an error's body read members deep, a condition
  on each, and a request that condition issues; conditional, server-only, nested, per-item and two-member rules; a
  partial that joins the screen's validation, one loaded under a condition, one unloaded, one that holds its own
  validation; a cascade, where one input's change loads another's choices; and the conformance component's members,
  sync and async, as the values. `Care/Admission/ArrivalDesk.cshtml` is the first such screen. A behavior joins a
  combined screen before it gets a page of its own; `Bench/` keeps the reference cells, one member a page.
- A care screen's endpoints read and change a domain model held in memory, one test world's own and seeded: none
  answers a constant. A test observes what the server received, the values the person entered as the server stored
  them, and what changed, by the next read of that model (the owner, 2026-11-18: "Sending request isn't enough ...
  you gotta build the domain model of the apps in memory so that you can observe real behavior").
- A screen's inputs sit in a request container, `Html.BeginRequestContainer`: containers nest, sit inside a form the
  view writes itself, and send only by a request (the owner, 2026-11-08: "forms are not always possible -- could be a
  container"; 2026-11-25: "we agreed to use container instead of form").
- A screen reads as a product's: it holds what its user does, a model of its own that no other screen shares, and
  nothing that exists only to be asserted.
- `SliceTree.txt` orders its slices, so no screen reaches into another's model, and the framework's analyzers read
  its controllers and models as they read an app's.
- The app starts under the host its argument `--host` names, a host of `spec/Reference/app.json`, and `AppHost.cs`
  sets the JSON options that definition gives it: net10's camel-case members and enum names, and for each of
  numbersAsText, dateConverter, snakeCase, pascalCase, enumsAsNumbers and enumNamesAlone, those options with the one
  change its definition names; jsonContract's are net10's that ignore a member holding its default and respect required
  constructor parameters, and its resolver lands with the page that reads an admission's pharmacy; siteHeader's
  request defaults are net10's with the app's header Care-Site beside them, antiforgeryField's send the antiforgery
  token in a form field where net10's send it in a header, noShowValidationErrors's are net10's without
  ShowValidationErrors(), so a 400 takes the catch-all, classNames's fields render AddReactiveClassNames's choice of
  Bootstrap's invalid-feedback and is-invalid beside net10's defaults, and no host's defaults send X-Requested-With (the owner, 2026-11-15). The app's cookie authentication answers a challenge as net10 does, 401 at
  an API endpoint and a redirect to the record's sign-in page elsewhere (`Care/Record/SessionNotesController.cs`). No host's
  startup names a flags enum: the conformance library's `CareDays`, the care rota's `CareDays` and `RotaDays` and the
  move-in's `DietaryNeeds` are flags by the `FlagsAttribute` each declares (the owner, 2026-11-26). An app started under no host, or under one it does not serve, stops and names the hosts it serves.
  The harness passes the host a fixture runs under, `scripts/run.sh` passes net10, and the page sweep sets it. What
  else a host's definition names lands with the door or the page that needs it.
- A request names the culture the app binds and renders it under in its query "culture": "en-US", "de-DE",
  "tr-TR", "haw-US", "de-DE_phoneb" or "invariant", the invariant culture, whose plan collation is "en" (D3.11). A
  request with none takes "en-US", so no page reads the machine's culture, and one that names another, or two,
  answers 400. `RequestCultures.cs` sets both current cultures from that closed list before MVC reads the request:
  ASP.NET Core's request localization picks a culture by its name, and the German phonebook sort is named "de-DE" and
  the invariant culture "". Each request names its own, a slot's load and a form's send among them; the world's seed
  and the browser's locale choose none. Invariant globalization mode is a process setting the query cannot reach, and
  no host of `spec/Reference/app.json` runs it.
- A request names the time zone the app renders it under in its query "zone": "America/New_York" or
  "Asia/Kolkata". A request with none chooses none, so its plans show and send each instant on the browser's
  clock, and one that names another, or two, answers 400. `RequestZones.cs` chooses it by
  `RequestTimeZone.RendersUnder` before MVC reads the request; each request names its own, a slot's load among them.
- The World area (`World/`) scopes data, gates and caches to a test's world by the cookie `"world"`, in Development
  alone; `World/CLAUDE.md` holds its standard: its host endpoints, its gates, the tracing collector and its cache.
- `Components/` holds the conformance library (`spec/Reference/native.json`), a folder for each component with its
  declaration, its payloads, its live objects and the data classes its members name; what several components
  reach sits in `Components/` itself. Its busy indicator and its notice are no declarations
  (`Components/ConformanceBusy/`, `Components/ConformanceNotice/`): each is a render helper a layout calls once and a
  script that provides its contract's plugin, "busy" or "notice", when the helper's element mounts, since the core
  alone calls a contract's members (D10.21); each shows what the core told it in one status, Busy or Notices, as
  `spec/Reference/native.json` states it. A declaration mirrors its component member for member, each by its C# name and
  its door as that file states them; none is edited by hand to differ from it. A data class's member starts at what
  that file's type and every promise that reads the member lacking state, and a reference member the file holds
  non-null that starts at null is written null-forgiving, as `Components/ConformanceComponent/Binding.cs` writes its
  sealed spot; the nullable compiler chooses no start (the lead's mistake, 2026-11-13).
- A component's render helper sits beside its declaration and starts it from a class of its own
  (`Components/ConformanceComponent/ConformanceStart.cs`), written as the plan writes a literal; the class gains a
  member when a page first needs the component to start with it, each member named for the component's code by
  `[JsonPropertyName]`, so a start reads the same under every host's naming (D17.13), and what its payload's held object holds is
  `Components/ConformanceComponent/HeldStart.cs`, what its record holds `Components/ConformanceComponent/RecordStart.cs`. The component's code
  holds the data its start holds as that JSON holds it, adding and dropping no member, so a data member a promise needs absent is
  written absent in C#, `[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]` on a member whose null must read its start
  (`Components/ConformanceComponent/BindingStart.cs`, X4.8) (the lead, 2026-11-15). Its `Version` is the build of the component a
  world names, `ComponentVersion` of the world contract, one of the versions `spec/Reference/native.json` lists, and its endpoint members name the endpoints of
  `World/WorldArea.cs` its methods await, each at the settle gate and answering as a seed says: a 500, a count or the
  check's answer. A page's layout is `Shared/_Layout.cshtml`, which
  links the conformance library's script, then Native's bundle and the framework's script, unless the page renders
  something of its own beside its body, as the ward's does. A
  layout whose pages send a request renders `Html.ConformanceBusy()` and `Html.ConformanceNotice()` after its body,
  since the host's request defaults name both contracts and a request whose page lacks either stops before it sends
  (D10.21); the shell's layout renders the Native ones in their place, and the page of X10.20 takes
  `Care/Residents/_NoBusyLayout.cshtml`, which renders the notice alone.
- `Bench/` holds the component bench, a folder for each family of cells of `spec/Reference/native.json`, and
  `Bench/CLAUDE.md` holds its standard.
- `Refusals/Index/` is the refusals index, a page of links: a refusal page a promise reaches from the index has its
  link there, and so does the page that renders beside it. A module's refusal pages sit in a folder named for it
  (`Refusals/ArrayLambdas/` the first): a controller for each screen with its models, the refused page and the page of
  its opposite case, one view where only the data differs. A refusal whose opposite case holds under another host's
  JSON options is one page at one address, opened in both worlds, since the host changes the app's options and nothing
  else (`Refusals/ArrayLambdas/FridgeReadingsAtZero.cshtml`). An endpoint a page alone names is a constant beside its
  controller (`Refusals/ArrayLambdas/ArrayLambdaEndpoints.cs`); one a test names is a constant of `RefusalEndpoints`
  in the world contract.
- `Care/` holds the care screens, a folder for each screen of `spec/Reference/app.json` (`Care/Residents/` the first):
  a promise placed on a screen is proven on that screen's combined page, the first line of this file, and the pages
  that hold one promise each stay beside it, each with its controller, its models and its view, named for what a
  person does on it (`Care/Residents/CensusController.cs`, `Care/Residents/Census.cshtml`). Where the promise changes
  what the page or its server holds, the opposite case is a second address of the same view; a seed is for what a test
  changes while its page is open. A list a page reads is a response body of the page's own endpoint, named beside its
  controller (`Care/Residents/ResidentsEndpoints.cs`) unless a test names it. A Fusion screen's page takes
  `Shared/_FusionLayout.cshtml`, which links EJ2's Bootstrap 5.3 theme in its head and, after the body, EJ2's script,
  Fusion's templates script, EJ2's script manager, Fusion's bundle, then the conformance script, Native's bundle and
  the framework's, in section 2.5's order (`Care/AdmissionClinical/AllergyIntake.cshtml`); `build.mjs` copies the
  script and the theme from "@syncfusion/ej2" into the app's wwwroot, where git ignores them, and a partial a request
  loads ends with EJ2's script manager, which the slot runs (`Care/AdmissionClinical/AllergyCard.cshtml`).
  `AppHost.cs` registers Syncfusion's licence when the configuration holds "SYNCFUSION_LICENSE_KEY". A page that reads
  a value a person types or chooses, typed as its member, renders the field inside a container block and reads it by
  the container's `Read` (`Care/Record/PainAssessment.cshtml`). `Care/Shell/` holds the shell screen's pages, which
  take `Care/Shell/_ShellLayout.cshtml`: it renders the drawer and the confirm beside the body, as an app's layout
  renders its app-level objects. A page whose request sends no container shows that request's failed check in the
  notice its layout renders (D16.13), and it needs no pipeline door for it (the lead's reversal, 2026-11-13). A shell
  page that styles the drawer writes a style element in the layout's Styles section, which the layout renders in its
  head (`Care/Shell/ShiftNotes.cshtml`). A care page whose plugins are scripts takes its screen's own layout,
  `Care/Record/_ScriptedLayout.cshtml`, which links the scripts the page names before the framework's: the bench's
  own, `Bench/Plugins/_ScriptedLayout.cshtml`, sits on the same row of the slice table, so each keeps its own.
- A screen's files sit together in its folder, `Refusals/Schema/` the first: its controller, its model, its view
  and its layout, a view named by its path. A layout links the framework's script from the core's static web
  assets, last; the static files middleware serves it, which adds no route.
- A page the twin alone serves, placed under net48 alone in `spec/Reference/app.json`, sits in its screen's folder as
  a ".Net48.cs" controller and ".Net48.cshtml" views (`Care/Shell/NoticesController.Net48.cs`), which this project
  leaves out of its Compile and Content items by the one glob "**/*.Net48.*" and the twin compiles. A page both
  hosts serve keeps its models in a file of their own beside its controller (`Refusals/RequestsAndResponses/RoundsBoard.cs`),
  which the twin links with the page's views and its own ".Net48.cs" controller.
- The host `tracingSinkThrows` is the host `tracing` with the app's own trace object where the adapter stands:
  `AppHost.cs` registers the sink `Care/Round/TracedLayoutSink.cs` names for each host, and under this one
  `Care/Round/_TracedLayout.cshtml` links `Care/Round/throwing-trace.ts`, which provides the plugin "trace" whose ended
  throws on every span (M26.D1), in the place of the adapter's script.
- The app holds no static a request can change, since every world shares a static: none that can be assigned, and
  no read-only one that holds an array, a collection that is neither a read-only view nor an immutable or frozen
  one, or an object of the app's own that holds a member a request can assign. What a test changes lives in its
  world; a list that never changes is declared as a read-only view. `WhenTheAppHoldsNoStaticState` refuses each by
  its name.
- Every address the app answers to a GET, and every link its pages hold, answers the person who opens it:
  `WhenAnAppRendersItsPages` runs the app inside the architecture tests and opens each as a browser opens a
  document. `Program` is public for that run alone.
- An endpoint is written as an app writes one. What a test needs the server to decide, when an answer leaves or what
  it holds, goes through the harness's verbs, never through a control on a page.

```bash
scripts/run.sh
dotnet build tests/Alis.Reactive.Conformance.App -c Release
```
