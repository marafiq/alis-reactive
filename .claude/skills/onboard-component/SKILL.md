---
name: onboard-component
description: Generate the typed C# declaration of a Syncfusion EJ2 component in Alis.Reactive.Fusion from EJ2's types and a browser probe, then prove it on a page. Use to onboard a Fusion component, regenerate one after an EJ2 upgrade, find why a member has no door, or mirror a plugin or app object by hand.
---

# Onboard a Fusion component

A Fusion slice's declaration is generated, never written by hand. Two sources decide every member: EJ2's
TypeScript types, read into the vendor contract table, and a browser probe that records what EJ2 passes at run
time. The generator applies the rules in [references/invariants.md](references/invariants.md), and the analyzers
ALIS014 to ALIS022 refuse a declaration that disagrees with either source. A rule that writes a wrong door is fixed
in the scripts with its test, and every onboarded slice is generated again. EJ2's DataManager gets no door on any
component: the owner left it out of 1.0 on 2026-12-01, since the framework's HTTP feeds a component.

## What does a slice hold?

| Rating's file | Written by | Holds |
|---|---|---|
| `FusionRating.probe.mjs` | you | the EJ2 root, the probe page, options, one gesture per event, the slice's facts |
| `FusionRating.probe.tsv` | the probe | what EJ2 passed to each event, template and method the probe ran |
| `FusionRating.cs` | the generator | the declaration: every member's door, nested types, enums, records |
| `FusionRating.coverage.tsv` | the generator | each member's door, or the rule that gave it none |
| `FusionRatingHtml.cs` | you | the render helper, unchanged by onboarding |

## How do you onboard one?

Copy this checklist and tick each step. A step that fails goes back to the step it names; nothing is fixed by
editing the generated declaration, which the drift test refuses.

- [ ] 1. Write the slice's probe input from the keys below and the landed inputs they name.
- [ ] 2. Probe. It prints how many events and templates it watched and saw.
- [ ] 3. The probe refuses a run that leaves an event or template unraised with no reason under `unraisable`, and
  a reason for one it raised. Add a gesture for each one a person can raise, on the shared page or a page of its
  own, and probe again; only one no gesture can raise takes its reason under `unraisable`.
- [ ] 4. Generate. It prints the doors, the skips by reason, and enforces the analyzers on the slice by removing it
  from the unenforced list of `Alis.Reactive.Fusion/.editorconfig`.
- [ ] 5. Write the public API lines and build both hosts. An ALIS error is a fact of the probe or a rule to fix. A
  type of the slice's folder that the declaration now writes, an enum or a record, is deleted and its uses moved.
- [ ] 6. Run the skill's tests; the drift test compares every onboarded slice with what the generator writes.
- [ ] 7. Build the conformance app. Rename each consuming page's use to the generated door; a page that needs a
  door no rule gives is a gap to raise with its use case, never a hand edit.
- [ ] 8. Prove it on the pages, below.

```bash
dotnet build tests/Alis.Reactive.Conformance.PlaywrightTests -c Release -p:RestoreLockedMode=true
node .claude/skills/onboard-component/scripts/probe.mjs FusionRating
node .claude/skills/onboard-component/scripts/onboard.mjs FusionRating
node .claude/skills/onboard-component/scripts/publicapi.mjs FusionRating
dotnet build Alis.Reactive.Fusion -c Release -p:RestoreLockedMode=true
node --test ".claude/skills/onboard-component/scripts/*.test.mjs"
dotnet build tests/Alis.Reactive.Conformance.App -c Release -p:RestoreLockedMode=true
```

The probe drives Chromium through the Playwright package the browser tests build, so a fresh worktree builds them
first; `PLAYWRIGHT_PACKAGE` names another copy. The public API step reads the analyzers through `dotnet format`, so a fresh worktree is restored
first, and the step throws when the analyzers did not run.

## What does the probe input say?

The probe input is a JavaScript module whose default export holds the keys below. `FusionRating.probe.mjs` is the
smallest; `FusionDropDownList.probe.mjs` adds a generic value, `arguments`, `takesNull` and `unraisable`; `FusionGrid.probe.mjs`
adds modules, `returns`, `literals`, `fixed` and gestures on pages of their own.

Each key is a fact the types cannot state, and the probe or the build checks it; a `fixed`, `literals`, `returns` or
`arguments` entry that names no member stops the generator. A fact of EJ2 itself, such as which methods of its query
return their receiver, is stated once for every slice in `CONSTRUCT` of `scripts/rules.mjs`:

| Key | Says | Checked by |
|---|---|---|
| `root` | the EJ2 class, its module and its global | the contract table and the probe page |
| `summary` | the declaration's one sentence for IntelliSense | the build |
| `html` | the probe page's markup, holding the element with the id "subject" that EJ2 renders into | the probe page |
| `generic` | `"TValue"` when the component's value has the caller's type | the build |
| `input` | the member a request sends and the event that commits it; for a component with no generic value the probe reads the value, runs the shared gestures again with no starting value, and clears the value in code where EJ2 lets a page write null to it | the build stops unless the member has a door `ComponentInput.Of` takes, a readable value or a list of objects, and the event a door |
| `inject` | EJ2 modules the class needs, as `"grids.Page"` | the probe page |
| `options` | the probe page's options; rows in `dataSource` let the probe recognize a row | the probe |
| `gestures` | per event or template name, a real gesture that raises it, a function of the page and the probe on the shared page, or `{ options, inject, act }` on a page of its own whose options and modules join the input's; `probe.seen("printComplete")` waits until EJ2 raised that event | the probe |
| `unraisable` | per event or template no gesture can raise, the reason | the probe refuses an unraised one with no reason, and a reason for one it raised |
| `arguments` | an EJ2 options type mapped to a landed data class, as `FieldSettingsModel` | the build |
| `valueTyped` | members that hold a value of the component's value type, as a numeric box's `min` and `max` | the build |
| `takesNull` | members EJ2 resets with null although its types refuse null | the probe writes null |
| `returns` | a method EJ2 types as returning `Object` or a union, with the EJ2 type it answers | the probe calls it on every page it opens |
| `literals` | a string parameter's closed values, C# name to EJ2 value, and the EJ2 table they come from | the probe reads the table |
| `fixed` | a trailing parameter the door always sends, as `HideColumns` sends "field" to name a column by its field | the browser tests |

## How is it proved?

Behavior is proved on a page a developer would write, as `.claude/rules/tests.md` states. Run the slice and every
fixture whose page uses it, plant one compiling mistake in the slice with `scripts/plant-defect.sh` and read the test
fail, then restore. Land on the Fusion path with ALIS_FUSION_TESTS set to the slice and its consuming fixtures, then
publish with `scripts/push.sh`; a change to the skill's tools or an analyzer takes the full run. Time the work from
the probe input to the restored proof against ten minutes.

The fixtures that use a slice are the tests that open a page `git grep -l` finds the slice's class in, under
`tests/Alis.Reactive.Conformance.App`; a planted mistake names one test's promise constant and text that stands once in the file.

```bash
scripts/playwright.sh FusionRating
scripts/plant-defect.sh --test M21_F23.M21_X18102_0 --in Alis.Reactive.Fusion/FusionComponents/FusionGrid/FusionGrid.cs --replace "GetRowIndexByPrimaryKey(Arg<string> value) => Method<int>([value]);" --with "GetRowIndexByPrimaryKey(Arg<string> value) => Method<int>([value], name: \"getColumnIndexByField\");"
```

## What about a plugin or an app object?

A plugin, a native object or an app service has no EJ2 types to generate from: write its declaration with the same
doors the invariants name, as `tests/Alis.Reactive.Conformance.App/Care/AdmissionClinical/WardRoundCatalogueController.cs`
does for `WardRoundQueries`, and let the project's own vendor contract hold it.
