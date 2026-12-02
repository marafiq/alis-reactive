# The Fusion onboarding tool

The tool onboards each Fusion slice from its slice script: it probes EJ2 in Chromium, generates the slice's declaration
and coverage from EJ2's types and the probe's record, and refuses what the analyzers or the build refuse.
`.claude/skills/onboard-component/SKILL.md` says how to use it; this file says how it is written.

The tool is stable when `onboard-all.ts` prints "51 of 51 slices onboarded, 0 without a slice script, 0 refused" and
a second run changes no file (the owner's correction, 2026-12-02).

## How is it written?

- As compiler code: one responsibility a module, named for it, and no helper module or helper function; a function
  lives in the module whose one job uses it (the owner, 2026-12-02: "it really is a compiler level code").
- In TypeScript, run by Node directly and checked by tsc under `tsconfig.json` here and by the lint of
  `eslint.config.js` (the owner, 2026-12-02: "what produces better ourcomes choose that"). A module still in
  JavaScript is typed at its edge by the declaration file beside it, until its unit moves it to TypeScript.
- A regular expression is an exception (the owner, 2026-12-02): no TypeScript file of the tool or a slice script holds
  one.
- No comment, in any language.

## The modules

| Module | Its one job |
|---|---|
| `slice.ts` | run a slice script that is the main module |
| `onboard-all.ts` | run every slice folder's script |
| `onboard.ts` | order the stages over the slices and print the outcome |
| `facts.ts` | the slice script's keys and types, and the slice they name |
| `repository.ts` | the repository's paths |
| `contract.ts` | EJ2's type table, rebuilt when the hash of its inputs changes |
| `declaration-file.ts` | write a slice's declaration and coverage |
| `unenforced.ts` | take a slice off the unenforced list of `Alis.Reactive.Fusion/.editorconfig` |
| `publicapi.ts` | write the slices' public API lines on both hosts |
| `build.ts` | build `Alis.Reactive.Fusion` |
| `report.ts` | place build errors on slices, the lines a run prints and its exit code |
| `probe.ts` | run a slice's scenes in Chromium and write its record |
| `page.ts` | open a probe page: the slice mounted, its events watched, every request but the page's own answered empty or aborted |
| `scenes.ts` | the pages a probe opens, from the slice script |
| `checks.ts` | check the slice script's stated facts in the page: nulls, literals, returns, fluent methods |
| `describe.ts` | describe one value in the page |
| `record.ts` | the record format both ways: its rows from what the probe saw, in no order of calls or keys, and its rows read back |
| `table.mjs` | parse and query EJ2's type table |
| `shapes.mjs`, `rules.mjs`, `records.mjs`, `generate.mjs` | decide each member's door |
| `render.mjs` | write the declaration and coverage text |

## What holds it

| Rule | Held by |
|---|---|
| a slice script holds the keys of `SliceFacts` alone | tsc, and `sliceOf` at run time, tested in `tool.test.ts` |
| a slice is named Fusion and its root's name, in a folder of that name | `sliceOf`, tested in `tool.test.ts` |
| a run ends on the count line and exits 1 while a slice is refused | `tool.test.ts`, over `fixtures/FusionMisnamed` |
| each committed declaration and coverage is what the tool writes from the record | `slices.test.ts` |
| each rule of `invariants.md` is a test | `generate.test.mjs` |
| no regular expression in a TypeScript file | `tool.test.ts` |
| a record does not depend on the order of calls or keys | `tool.test.ts` |
| the tool imports its own files, and a slice script `slice.ts` and `facts.ts` alone | the lint |
