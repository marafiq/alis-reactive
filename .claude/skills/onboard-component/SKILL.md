---
name: onboard-component
description: Expose a public JavaScript component or plugin member through typed C#. Use for Fusion onboarding, component audits and vendor upgrades.
---

# Onboard a component

## What will someone do on the page?

Start with a care page and its existing test. Name the gesture and the result the user sees or the server receives.
Find the component in the [pinned Fusion inventory](../../../spec/FusionComponents/audit/README.md). Reuse its rows
and landed evidence. Generate the component inventory if it is missing or the pin changed.

## Which member does the page need?

Read the installed vendor declaration. Match the JavaScript name, access direction, argument order, types,
nullability and return. For a weak type, check how the vendor constructs or consumes it. If the shape is uncertain
or the frozen framework lacks a typed operation, record the exact gap in the component spec and move on.

Extend the slice's declaration. Use `Property<T>` for a read/write property, `Method` for a void call and
`MethodAsync` for a Promise. For a new slice, follow a landed render helper on both hosts. Review the signature
in both Fusion manifests. Build the multi-target project and run the affected slice. For Rating, use the following commands.

```bash
dotnet build Alis.Reactive.Fusion -c Release
scripts/playwright.sh FusionRating
```

## What would the test catch?

Use the typed member on the real page. An existing test can prove several members it actually exercises.
For new behavior, see the assertion fail before wiring the view. Plant one compiling component mistake that
changes the user's result, read the failed assertion, then restore and run the slice and its consumers. Reuse a
landed fault result for the same pin, typed path and behavior.

Find other consuming views and the tests that open them. On the usual landing command, set ALIS_FUSION_TESTS
to the slice name followed by any additional consuming fixture or folder names. After that gate passes, run
`scripts/push.sh`. CI runs the full suite on the rewrite PR. Shared changes take the full local run.
In the component spec or existing coverage note, name the pinned signature, tested host, result and defect.
Measure brief to restored proof against ten minutes and report publication time separately.

For an audit, upgrade, complex payload, plugin or app-owned component, use the [full API reference](references/full-api.md).
