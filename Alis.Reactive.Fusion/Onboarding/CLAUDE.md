# The Fusion onboarding tool

The tool onboards each Fusion slice from its slice script: it probes EJ2 in Chromium, generates the slice's declaration
and coverage from EJ2's types and the probe's record, and refuses what the analyzers or the build refuse.
`.claude/skills/onboard-component/SKILL.md` says how to use it; this file says how it is written.

The tool is stable when `scripts/onboard-fresh.sh` ends on its last line: in a fresh checkout, `onboard-all.ts` prints
"51 of 51 slices onboarded, 0 without a slice script, 0 refused" twice and neither run changes a file (the owner's
corrections, 2026-12-02 and 2026-12-04). A run restores the project from its lock before it probes or writes.

## How is it written?

- As compiler code: one responsibility a module, named for it, and no helper module or helper function; a function
  lives in the module whose one job uses it (the owner, 2026-12-02: "it really is a compiler level code").
- In TypeScript, run by Node directly and checked by tsc under `tsconfig.json` here and by the lint of
  `eslint.config.js` (the owner, 2026-12-02: "what produces better ourcomes choose that"). The folder holds no
  JavaScript module and no declaration file.
- Deciding and writing are separate: `generate.ts` returns a slice model of typed doors, `emit.ts` alone writes text,
  and no decision reads text it or `emit.ts` wrote.
- A regular expression is an exception (the owner, 2026-12-02): each one is an entry of the exception list in
  `tool.test.ts`, by module and text, five at most and all in `docs.ts`, where EJ2's doc text is prose with inline
  markup.
- No comment, in any language.

## The modules

| Module | Its one job |
|---|---|
| `slice.ts` | run a slice script that is the main module |
| `onboard-all.ts` | run every slice folder's script |
| `onboard.ts` | order the stages over the slices and print the outcome |
| `facts.ts` | the slice script's keys and types, the slice they name, and its arguments read once as C# types |
| `repository.ts` | the repository's paths |
| `contract.ts` | EJ2's type table, rebuilt when the hash of its inputs changes |
| `table.ts` | parse and query EJ2's type table |
| `probe.ts` | run a slice's scenes in Chromium and write its record |
| `page.ts` | open a probe page: the slice mounted, its events watched, every request but the page's own answered empty or aborted |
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

## What holds it

| Rule | Held by |
|---|---|
| a slice script holds the keys of `SliceFacts` alone | tsc, and `sliceOf` at run time, tested in `tool.test.ts` |
| a slice is named Fusion and its root's name, in a folder of that name | `sliceOf`, tested in `tool.test.ts` |
| an arguments entry is a C# type, read once, and a text that is none is refused | `sliceOf`, tested in `tool.test.ts` |
| a run ends on the count line and exits 1 while a slice is refused | `tool.test.ts`, over `fixtures/FusionMisnamed` |
| each committed declaration and coverage is what the tool writes from the record | `slices.test.ts` |
| each rule of `invariants.md` is a test | `generate.test.ts` |
| a regular expression is an entry of the exception list | `tool.test.ts`, over the syntax of every file here, its fixtures and every slice script |
| each module is a row of the table above and each row a module, and every export is imported | `tool.test.ts`, over the imports of every file here, its fixtures and every slice script |
| only `build.ts`, `contract.ts`, `declaration-file.ts`, `onboard-all.ts`, `onboard.ts`, `page.ts`, `probe.ts`, `publicapi.ts`, `slice.ts` and `unenforced.ts` reach the file system, a child process, Node's module loader, Playwright or the process, directly or through an import | `tool.test.ts`, over the imports a module loads when it runs |
| no decision reads emitted text: no module `generate.ts` reaches imports `emit.ts` | `tool.test.ts` |
| each type and parameter of a slice model is named by an identifier, and no field of a door but its doc holds a less-than sign, an opening parenthesis or a space | `slices.test.ts`, over every slice's model |
| a record does not depend on the order of calls or keys | `tool.test.ts` |
| a type only the probe describes is named under its slice's EJ2 class, so no two slices' records describe one type and the analyzers read each slice's own | `nestedMirror` of `record.ts`, which `seen.ts` reads with, tested in `tool.test.ts`; `slices.test.ts` over every record |
| the tool imports its own files, and a slice script `slice.ts` and `facts.ts` alone | the lint |
