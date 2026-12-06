# The Fusion onboarding tool

`.claude/skills/onboard-component/SKILL.md` says how to use it; this file says how it is written.

The tool is stable when `scripts/onboard-fresh.sh` ends on its last line: in a fresh checkout, `onboard-all.ts` prints
"51 of 51 slices onboarded, 0 without a slice script, 0 refused" twice and neither run changes a file (the owner's
corrections, 2026-12-02 and 2026-12-04).

## How is it written?

- As compiler code: one responsibility a module, named for it, and no helper module or helper function; a function
  lives in the module whose one job uses it (the owner, 2026-12-02: "it really is a compiler level code").
- The folder holds no JavaScript module and no declaration file.

## The modules

| Module | Its one job |
|---|---|
| `slice.ts` | run a slice script that is the main module |
| `onboard-all.ts` | run every slice folder's script |
| `onboard.ts` | order the stages over the slices against the EJ2 version the repository pins, and print the outcome |
| `facts.ts` | the slice script's keys and types, the slice they name, and its arguments read once as C# types |
| `repository.ts` | the repository's paths |
| `contract.ts` | EJ2's type table, rebuilt when the hash of its inputs changes |
| `table.ts` | parse and query EJ2's type table |
| `probe.ts` | run a slice's scenes in Chromium and write its record |
| `page.ts` | open a probe page: the slice mounted, its events watched, every request but the page's own answered empty or aborted, and the EJ2 version it loads |
| `settle.ts` | end a gesture in the page once the calls the probe saw stop growing, and refuse a page whose calls still grow |
| `scenes.ts` | the pages a probe opens and the events and templates it watches, from the slice script |
| `checks.ts` | check the slice script's stated facts in the page: nulls, literals, returns, fluent methods |
| `describe.ts` | describe one value in the page |
| `record.ts` | the record format both ways: its rows from what the probe saw, in no order of calls or keys, and its rows read back |
| `ej2.ts` | EJ2's facts its types cannot state: its plumbing, the names of rows, fields and integers, the shared DataManager |
| `names.ts` | a C# name from an EJ2 name |
| `docs.ts` | an XML doc sentence from EJ2's doc text |
| `reasons.ts` | the closed table of skip reasons and refusals, each an id and its text |
| `ir.ts` | the slice model: C# types, the door kinds, skips, owners, records and enums, and the clash and input checks |
| `context.ts` | one slice's classes, verdicts and used keys while it is decided |
| `shapes.ts` | a declared type's parts and branches as C# types, and a number's int or double |
| `enums.ts` | an enum, and the name of each union of literals |
| `records.ts` | a record the page builds |
| `properties.ts` | decide a data member's doors |
| `methods.ts` | decide a method's overloads |
| `events.ts` | decide an event, a callback, a template and its arguments |
| `seen.ts` | decide a member only the probe saw |
| `generate.ts` | walk the root and the class queue, bind the value type, run the checks and return the slice model |
| `emit.ts` | write the declaration and the coverage from a slice model |
| `declaration-file.ts` | write a slice's declaration and coverage |
| `unenforced.ts` | take a slice off the unenforced list of `Alis.Reactive.Fusion/.editorconfig` |
| `publicapi.ts` | write the slices' public API lines on both hosts |
| `build.ts` | restore `Alis.Reactive.Fusion` from its lock, and build it |
| `report.ts` | place build errors on slices, the lines a run prints and its exit code |
| `generate.test.ts` | each rule of `invariants.md`, as a test of that name |
| `slices.test.ts` | each slice's committed declaration and coverage, and the names in every slice's model |
| `tool.test.ts` | the slice script's checks, a run's outcome, the record's order, and the rules over the folder's syntax and imports |
