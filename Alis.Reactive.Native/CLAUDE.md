# Alis.Reactive.Native

A consumer of the core: the plain-DOM components and the app-level objects, PackageId AlisReactive.Native. It stands
on the core's public surface alone, as an app's own component does, and gets nothing an app does not. It references
no other consumer.

## The standard

- A slice is one folder named for its class, `Native` and what it renders: the declaration, the render helper and
  its TypeScript. `SliceTree.txt` orders the slices, and a row enters it with the first file of its folder; a slice
  shares code with no other slice, and duplication between slices beats a shared base class.
- A declaration mirrors the object's typed API member for member, by its JavaScript names. A slice needs no change
  to the core's runtime: one that seems to need it means the plan is missing information.
- The slice's browser code is held to the strictest lint and TypeScript options of `spec/REWRITE.md` section 2.7,
  with no exemption. It reaches the page through `native.ts`, the bundle's entry, which calls each slice's mount;
  `NativeComponents/mounted.ts`, the tree's first row, mounts a slice once on each element its marker names, and an
  app-level object once on the element its fixed id names, on `alis:mount`. `build.mjs` writes the bundle,
  alis-reactive-native.js, which git ignores, and the conformance app's layout links it before the framework's script.
- A slice's tests prove only what its declaration adds: its members' names and shapes, its browser facts and its
  own defects.
- A file compiles for both hosts or for one, by the core's rule (`Alis.Reactive/CLAUDE.md`).
- U3 declares a slice with the first view that holds its component, and U23 builds it: the declaration is written member
  for member from its line of `spec/NativeComponents/module.md`, and its render helper throws `NotImplementedException`
  until then (`spec/NativeComponents/decisions.md`, the lead's lines of 2026-11-12). The eight component slices of module 24 are declared.
  The text box is the exemplar: its declaration is `NativeComponents/NativeTextBox/NativeTextBox.cs`, and its render
  helpers with their builder are `NativeComponents/NativeTextBox/NativeTextBoxHtml.cs`. A member that differs by host is
  in the slice's host file (`NativeComponents/NativeDropDown/NativeDropDownHtml.Net10.cs` holds the drop-down's `Items`,
  MVC's own options). A file's namespace is its first folder's: a component slice is in the namespace of
  `NativeComponents/`, whose own file is the base the slices share, `NativeComponents/NativeComponent.cs`, and module
  25's app-level slices, written from their lines of `spec/NativeAppLevelObjects/module.md` and built by U24, are in
  that of `NativeAppLevelObjects/`: the drawer, the confirm, the row actions and the render helpers of the loader, the
  toast and the reconnect offer, whose contracts the core calls and no view reaches (D10.21). The reconnect offer's
  helper is net10's alone, as realtime is
  (`NativeAppLevelObjects/NativeReconnectOffer/NativeReconnectOfferHtml.Net10.cs`).

## Commands

```bash
dotnet build Alis.Reactive.Native -c Release
npx tsc -b Alis.Reactive.Native
npx eslint Alis.Reactive.Native --max-warnings 0
node build.mjs
scripts/check.sh --no-spec
```
