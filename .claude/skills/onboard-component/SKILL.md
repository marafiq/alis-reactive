---
name: onboard-component
description: Onboard or regenerate a Syncfusion EJ2 component in Alis.Reactive.Fusion with its slice script. Use to onboard a Fusion component, regenerate every slice after an EJ2 upgrade, find why a member has no door, or mirror a plugin or app object by hand.
---

# Onboard a Fusion component

The script states the facts EJ2's types cannot. Nothing generated is edited by hand.

## How do you run it?

```bash
node Alis.Reactive.Fusion/FusionComponents/FusionRating/FusionRating.onboard.ts
node Alis.Reactive.Fusion/Onboarding/onboard-all.ts
node Alis.Reactive.Fusion/Onboarding/onboard-all.ts --from-records
scripts/onboard-fresh.sh
```

The first onboards one slice, the second every slice, and the third generates every slice from the records committed,
without the probe. A new Syncfusion version is pinned by `scripts/pin-syncfusion.mjs`, installed by "npm ci", the
step the pin script prints next, and taken by `onboard-all.ts`: every slice regenerates and the app moves to its
doors, with no previous version kept (the owner, 2026-12-02). The NuGet lock files take the new pin by the forced
restore gap 5 of `spec/gaps.md` names, a step no pin move has run yet. A run refuses each slice while the EJ2 installed
is not the pinned one, naming both. A record opens with the EJ2 version its probe loaded, and a run refuses a record
of any version but the pinned one, naming both, so the third refuses every record a pin move leaves until the second
probes again.

The fourth command is the tool's proof: in a fresh checkout it runs `onboard-all.ts` twice and ends on its last line
only when both print 51 of 51 and neither changes a file.

## What does a slice hold?

| Rating's file | Written by | Holds |
|---|---|---|
| `FusionRating.onboard.ts` | you | the slice script: the EJ2 root, the probe page, options, one gesture per event, the slice's facts |
| `FusionRating.probe.tsv` | the probe | what EJ2 passed to each event, template and method the probe ran |
| `FusionRating.cs` | the tool | the declaration: every member's door, nested types, enums, records |
| `FusionRating.coverage.tsv` | the tool | each member's door, or the rule that gave it none |
| `FusionRatingHtml.cs` | you | the render helper, unchanged by onboarding |

## What does a slice script say?

`FusionRating.onboard.ts` is the smallest; `FusionDropDownList.onboard.ts` adds a generic value, `arguments`,
`takesNull` and `unraisable`; `FusionGrid.onboard.ts` adds modules, `returns`, `literals`, `fixed` and gestures on
pages of their own.
An event a public method also raises is raised by that method in its gesture as well as by a person: EJ2 passes no
browser event then, and a payload member the probe only saw filled is declared non-null. `FusionRating.onboard.ts`
raises valueChanged by a click and then by reset. The shared gestures run again on a page without the input's value,
unless that value is generic, and a gesture that throws refuses the slice on every page but one that probes a template
or a callback alone. A gesture that acts on what only the value shows, as DateRangePicker's clear icon or
RichTextEditor's image, takes a page of its own, which keeps the value. `FusionDatePicker.onboard.ts` opens, closes and navigates by mouse, by keyboard and by
`probe.call` with show, hide and navigateTo.
`FusionUploader.onboard.ts` adds `files` and `handPart`: its hand part, `FusionUploader.Input.cs`, holds the owner's
exception of 2026-11-17 alone, and `Alis.Reactive.Fusion/.editorconfig` exempts that file from ALIS020 alone.

| Key | Says | Checked by |
|---|---|---|
| `root` | the EJ2 class, its module and its global | the contract table and the probe page |
| `summary` | the declaration's one sentence for IntelliSense | the build |
| `html` | the probe page's markup, holding the element with the id "subject" that EJ2 renders into | the probe page |
| `generic` | `"TValue"` when the component's value has the caller's type | the build |
| `input` | the member a request sends and the event that commits it | the tool stops unless the member has a door `ComponentInput.Of` takes and the event a door |
| `inject` | EJ2 modules the class needs, as `"grids.Page"` | the probe page |
| `options` | the probe page's options; rows in `dataSource` let the probe recognize a row | the probe |
| `gestures` | per event or template name, a real gesture that raises it on the shared page, or `{ options, inject, act }` on a page of its own | the probe |
| `unraisable` | per event or template no gesture can raise, the reason | the probe refuses an unraised one with no reason, and a reason for one it raised |
| `arguments` | an EJ2 options type mapped to a landed data class, as `FieldSettingsModel` | the build |
| `valueTyped` | members that hold a value of the component's value type, as a numeric box's `min` and `max` | the build |
| `takesNull` | members EJ2 resets with null although its types refuse null | the probe writes null |
| `returns` | a method EJ2 types as returning `Object` or a union, with the EJ2 type it answers | the probe calls it on every page it opens |
| `literals` | a string parameter's closed values, C# name to EJ2 value, and the EJ2 table they come from | the probe reads the table |
| `fixed` | a trailing parameter the door always sends, as `HideColumns` sends "field" to name a column by its field | the build |
| `files` | members EJ2 types Blob or File that hold the browser's File, each read as the core's `BrowserFile` | the probe sees each hold a File, and the tool refuses one EJ2 types neither Blob nor File |
| `handPart` | the file of the slice's folder that declares an owner's exception beside the generated class, which is then written partial | the tool refuses a file the folder lacks, and the build |

## What does a refusal mean?

A refused slice's line names the reason. An unraised event takes a gesture, or its reason under `unraisable` when no
gesture can raise it. A build error placed on the slice is a fact of the slice script or a rule of
`Alis.Reactive.Fusion/Onboarding/invariants.md` to fix in the tool with its test, after which every slice regenerates.

## How is it proved?

A slice is proved by its primitives: the analyzers against EJ2's contract and the probe's record, the drift test and
the tool's invariants, never by a page test of its own (the owner, 2026-12-02).

## How does a regenerated slice land?

On the Fusion path of `scripts/land.sh`, with ALIS_FUSION_TESTS set to the component and the fixtures of the pages that
use it. The path takes the slice's regenerated files: the component folder's C#, its `FusionRating.coverage.tsv` and
`FusionRating.probe.tsv`, and the PublicAPI files. Its gate holds each slice to what its record generates, by
`Alis.Reactive.Fusion/Onboarding/slices.test.ts`, then builds both hosts and runs those fixtures. A slice script, a
file of the tool or a file of the Syncfusion pin takes the full path, whose gate onboards every slice in a fresh
checkout.

## What about a plugin or an app object?

A plugin, a native object or an app service has no EJ2 types to generate from: write its declaration with the same
doors the invariants name, as `tests/Alis.Reactive.Conformance.App/Care/AdmissionClinical/WardRoundCatalogueController.cs`
does for `WardRoundQueries`, and let the project's own vendor contract hold it.
