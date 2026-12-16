# Alis.Reactive

Alis.Reactive lets developers author dynamic UI in ASP.NET MVC (.NET Framework 4.8 MVC 5 and .NET 10) with fluent,
fully typed C#. Everything the browser runs (a Syncfusion component, a native input, a plugin, an app service like
Toast or Drawer) is a JavaScript object with properties, methods and events, and the framework gives typed C# access
to them through one fluent API. A component is one declaration class that mirrors the object's API by its JavaScript
names, and one render helper, with no change to the TypeScript runtime.

The six framework folders are frozen: Alis.Reactive, Alis.Reactive.Assets, Alis.Reactive.Analyzers,
Alis.Reactive.Native, Alis.Reactive.Fusion and Alis.Reactive.OpenTelemetry.

## Build, run, test

| Command | What it does |
|---|---|
| `scripts/build.sh` | npm ci when needed, the promise constants, the browser bundle, `dotnet build` |
| `scripts/run.sh` | the conformance app at http://localhost:5220 |
| `scripts/test.sh` | every check and test, the browser tests last |
| `scripts/test.sh --no-browser` | every check and test but the browser tests |
| `scripts/test.sh --browser [filter]` | the browser tests, all or those a `dotnet test` filter names |
| `scripts/delivery.sh` | packs the six packages and builds the fresh apps on them |

Run the browser tests through `scripts/test.sh`, never `dotnet test` on the Playwright project. Commit when
`scripts/test.sh` passes, then push `feature/rewrite`.

## TLA+

Every async ordering is a TLA+ spec, `spec/<Module>/<Spec>.tla`, and it changes before the code that follows it.
- `<Spec>.cfg` and each `<Spec>.holds.<case>.cfg` must hold.
- Each invariant the `.cfg` lists has a mutant, `<Spec>.violates.<Invariant>.cfg`, that breaks that invariant alone,
  and each spec has a `Reach` witness.
- `python3 scripts/tla.py <Spec>` runs TLC on the configs whose content changed and records each outcome in
  `spec/tla.tsv`; commit that file with the spec. `scripts/test.sh` reads the recorded outcomes.

## Onboarding a Syncfusion component

A slice is a folder, `Alis.Reactive.Fusion/FusionComponents/<Slice>/`, with a slice script `<Slice>.onboard.ts`:
the EJ2 class it mirrors, sample options and HTML, and the gestures that raise its events.
- `node Alis.Reactive.Fusion/FusionComponents/<Slice>/<Slice>.onboard.ts` probes the component in a browser,
  records `<Slice>.probe.tsv`, and writes `<Slice>.cs`, `<Slice>.coverage.tsv` and the PublicAPI text.
- `--from-records` writes the same files from the recorded probe, with no browser.
- `node Alis.Reactive.Fusion/Onboarding/onboard-all.ts` onboards every slice.
- `scripts/onboard-fresh.sh` onboards every slice twice from a fresh checkout and fails when a file changes.
- The tool's rules are `Alis.Reactive.Fusion/Onboarding/invariants.md`, each held by a test in `generate.test.ts`.
