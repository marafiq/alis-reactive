---
name: onboard-native-web-components
description: Regenerate and verify the typed UI SDK Razor builders and Alis.Reactive declarations. Use for a NativeWeb component recipe, a UI SDK version change, or a reported contract mismatch.
---

# Onboard a native web component

Run the repository tool with the pinned Node toolchain and the packages installed from the root lockfile.

```bash
node Alis.Reactive.NativeWebComponents/Onboarding/onboard.ts inventory
node Alis.Reactive.NativeWebComponents/Onboarding/onboard.ts write select
node Alis.Reactive.NativeWebComponents/Onboarding/onboard.ts check
```

Inventory lists vendor elements including parts. A named write verifies that component's recipe and regenerates its C# declaration and Razor helpers for both hosts. Check compares the generated files and their SHA-256 records for all reviewed recipes. An unnamed write retires generated output for a removed recipe. It refuses to delete edited or unrecorded files.

For a new component read its installed declarations, custom-element manifest and docs. Identify the element owning each member, its event detail, the input value committed, the render parts and the native markup each part needs. Record those facts in `Alis.Reactive.NativeWebComponents/Onboarding/recipes.ts` and add the builder template under `Alis.Reactive.NativeWebComponents/Onboarding/templates`. Exercise any new generation rule with the tool tests. Regenerate, read the public API diff and compile the package for both MVC hosts. A vendor upgrade requires matching exact npm pins for web and core and a regenerated root lockfile.

The NativeWeb prefix names application-facing builders. A model-bound helper takes an MVC expression. Use a typed Alis.Reactive request for remote data, and a model's key and display label for an off-page initial selection. The remote select's element owns scrolling and row mounting.
