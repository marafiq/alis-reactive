# The browser tests

## A good test

A good test fails when its promise breaks and passes only when it works:
- it does what a user does, on a page a developer would write;
- it checks what the user sees, written out by hand.

The rules TEST001 to TEST013 (`tests/Alis.Reactive.TestRules`) refuse at build what they can of this.

## Running

- `scripts/test.sh --browser` runs every browser test under this machine's hosts.
- `scripts/test.sh --browser "FullyQualifiedName~FusionDropDownList"` runs those a `dotnet test` filter names.
- Its result is dotnet test's last line: `Passed!  - Failed: 0, Passed: N`.
