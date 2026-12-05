# Alis.Reactive.TestRules

## The standard

`.claude/rules/analyzers.md` holds how a rule is written and proven, and loads with any file here. What this project
adds:
- A rule's row and its reading are in section 2.10: what it refuses, what a test method, a file of the harness, a
  constant and a gesture are, and where it reports. A rule decides nothing that section does not state; a reading
  the section lacks is written there first.
- A rule reads what its row names and no more. `TestCode.cs` holds what every rule reads alike: what a test method
  is, which file is the harness's, which member is Playwright's. `Taken.cs` holds section 2.10's closed lists once,
  as data, each member by its interface and its name; a rule never writes a list of its own.
