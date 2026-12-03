# Decisions: Rendering and delivery

Module 19 of `spec/CLAUDE.md`, which names every decisions file. A new entry is written at the top. Each entry dated
2026-12-02 or before stands word for word as `spec/CLAUDE.md` held it at 261fe87bc, in the order it had there; where
one says "above", "below", "here", "this file" or "this section", it means that file as it stood then.

- The owner, 2026-11-07 (verbatim in `spec/NOTES.md`): the official default is C# 7.3, most of C# 8 works on net48 with
  few gotchas, so assume C# 8. An MVC 5 app is assumed at C# 8, so nothing the framework writes into an app needs
  C# 9 (no module initializer); generated code is written in C# 7.3 syntax, which compiles in an app left at the default.
- The lead, 2026-11-16, deciding U22's forms no line writes, by the line of 2026-11-15 above, from a Fable designer's
  design read at the source. (1) U22 builds `plan.Component`, `ReactiveComponent`'s four `Reactive` and
  `pipeline.Component` from M25.D6, and the antiforgery filter from D9.22, each proven by module tests of what it
  writes; their browser tests land where check.py lands them. (2) `Rows<TModel, TRow>`'s members are fixed by a
  designer from D17.15 and N17.12 before U22 builds them, proven by a module test whose helper the test project writes
  on the public surface, as an app's would be. (3) A net48 app registers its JSON options with a startup call
  AddReactiveJson(json => ...) on a class JsonServices in `RenderingAndDelivery`, beside the four startup calls; a
  view reads them through MVC's resolver and is refused where it finds none, by an X line worded with the twin's
  piece. N10.6 is this.JsonResponse(body), an extension of the action's `Controller` in a net48 file
  JsonResponses.Net48.cs of `RequestsAndResponses`, which writes the body under those options. (4) The twin links the
  app's views and models; a controller of a page placed on net48 has a file beside it named for its host, Net48, which
  the twin alone compiles and the app's project leaves out; the twin holds its own layouts, which link with
  Url.AppendVersion. (5) Visual Studio's MSBuild builds the fresh MVC 5 app (`msbuild /restore`, MSBuild found by
  vswhere in a step of the job's own, which hands its full path to the build step, run by PowerShell: bash on the
  Windows runner printed "msbuild: command not found" after the setup-msbuild action and again after that step put
  the folder on the PATH: the lead, 2026-11-18, from the job's logs at af5ad37a9 and 5ed0e0a5e); the twin is SDK-style on net48 and builds
  with `dotnet build`. (6) A script delivery.sh beside the others is the delivery proof's one command: it packs at a
  version of the run's own, builds the fresh net10 app from the packs, and runs WhenAConsumerAppIsBuilt and the
  browser tests under consumerNet10; `scripts/check.sh` leaves WhenAConsumerAppIsBuilt out by name. (7) A fixture
  under two hosts carries each host as the category of its own instance. (8) One harness door opens a person's page
  with JavaScript off. (9) M19.X2 keeps the redesign's message whole, the physical path among it, since that path
  tells a developer where the server looked; its promise reads the message whole, the physical path built from the
  folder the harness serves the twin from (the designer recommended dropping the path). (10) As the design writes
  them: M19.N1's parameter is appRelativeUrl, what it holds; the net48 copy target is packed in the package's build
  and buildTransitive folders for net48; a fresh app and the twin take the run's version through a NuGet config of
  their own that maps the AlisReactive ids to the packs' folder and keeps the restored packages under the app's own
  obj folder, beside an empty `Directory.Build.targets`; the twin's resolver wraps the one MVC starts with;
  verify-net48 sets the runner's zone to UTC before the twin starts. The owner can overrule each.
