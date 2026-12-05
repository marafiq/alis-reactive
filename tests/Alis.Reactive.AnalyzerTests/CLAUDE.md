# Alis.Reactive.AnalyzerTests

`.claude/rules/analyzers.md` holds the standard of a case and loads with any file here.

- Every message has a refused case and every condition an accepted one.
- A fixture is named `When` and its situation, in the folder of the module whose rule it proves.
- A rule is done when each defect planted in it fails a case named for that defect. A planted defect that does not
  compile proves nothing, and one that no case fails on names a missing case or code no case reaches. The sweep
  runs on a copy of the projects outside the worktree.

```bash
dotnet test tests/Alis.Reactive.AnalyzerTests
```
