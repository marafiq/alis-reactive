---
name: onboard-native-web-components
description: Generate typed Alis.Reactive declarations, Razor helpers for both MVC hosts, and member coverage for the installed UI SDK. Use for a single SDK entry, the complete catalog, or an SDK upgrade.
---

# Onboard UI SDK elements

From the repository root, load the pinned toolchain, install the dependencies from the npm lockfile, and restore the .NET solution. Install the Chromium revision for the repository's playwright-core package. Onboarding needs Chromium to inspect the custom elements the vendor actually registers.

```bash
. scripts/toolchain-env.sh
node Alis.Reactive.NativeWebComponents/Onboarding/onboard.ts inventory
node Alis.Reactive.NativeWebComponents/Onboarding/onboard.ts onboard tree
```

The onboard command writes the entry, refreshes both public API surfaces, builds both MVC targets and exits nonzero for unresolved contracts. Omit the entry name to regenerate the catalog. Use write for source generation alone, api for the public surface and check for drift. A tag such as `ui-tree-group` selects the entry that registers it, including its other parts. Every entry comes from the installed custom-element manifest and the package's public exports. Specialized form and virtual-select helpers supplement those generated from the catalog.

## Read the results

The tool checks project, lockfile and installed versions for both vendor packages. It resolves element interfaces and event maps with the TypeScript compiler and tests member descriptors on real elements in Chromium. Each family owns its generated C# and the two host helpers in `Alis.Reactive.NativeWebComponents/Components/NativeWeb*/Generated`. Razor authors get a NativeWeb-prefixed helper for each tag. One overload renders an element inside another builder. The overload with a plan and id also registers the typed reactive declaration.

`check` compares generated source, bundle imports, receipts and contract reports. `coverage` performs that check and exits nonzero for unresolved contracts. Read the precise member, argument or return in `spec/NativeWebComponents/coverage/<entry>.tsv`. An absent row records a declaration missing at runtime or a value typed as absent in that alternative. An emitted event row covers subscription. Its payload members have their own rows.

Keep all declarations, builders and vendor adapters inside the consumer package. Use the existing public Alis.Reactive API. Report a signature that cannot be represented there.

For an unfamiliar signature, read its source in the installed declarations and the actual browser implementation. Extend the corresponding type or attribute rule and its test, regenerate the affected entry, run `api`, compile both hosts and exercise the consuming behavior. The public API command uses the two real Roslyn builds and updates only the unshipped surfaces. Check its diff.

For an upgrade, change the two exact npm pins, regenerate the root lock, install it and run the unnamed commands. Review additions, removals, changed signatures and unresolved rows for that version. Use the current package's names in consumers.
