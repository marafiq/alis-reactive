# Highest priority: what stands between 1.0 and high confidence

Read from the source at `e7db9d800` (`feature/rewrite`), 2026-12-05. MVC 5 is out of scope.

## How this was decided

- **Basis: source code, not tests.** Six read-only reviewers (Fable, xhigh) each read one area whole: about 32,800
  hand-written lines of the core, the runtime, Native and Fusion's hand-written code, plus the onboarding tool's 3,679
  lines and its 53 slice scripts. Each reviewer answered a fixed list of questions against `spec/Core/schema.md`, the
  D lines of `spec/Core/DESIGN.md`, the TLA+ specs and the owner's decisions.
- **Every finding below was re-read by the lead at its file:line.** A reviewer finding that was not re-read is left
  out (24 of them).
- **Tests are not the evidence.** CI passed 10 of 10 at this head. None of the inputs below is exercised by a page
  those tests open, except finding 6, whose page is reached but is never given a dot.
- **A fallback is a defect** unless a spec line or the owner's decision states it (the owner, 2026-12-05: "Fallbacks
  are actually code smell and it lower quality so treat such, unles you have super high confidence reason").

## Where the evidence lives

Future agents on this Mac can read the full record behind every line here.

- **Session:** `e80c21a1-dedf-4cce-b563-e32fad43f95f`. Its transcript is `~/.claude/projects/-Users-muhammadadnanrafiq-Documents-Code-alis-reactive-framework-1-0-Alis-Reactive--worktrees-rewrite/e80c21a1-dedf-4cce-b563-e32fad43f95f.jsonl`, one JSON message a line. It holds the
  lead's reading of CI at this head, the earlier evidence of this session (units, promises, planted-defect records,
  TLA+ results, flaky tests, the onboarding runs and timings) and the lead's re-read of every finding at its file:line.
- **Reviewers:** each transcript is `~/.claude/projects/-Users-muhammadadnanrafiq-Documents-Code-alis-reactive-framework-1-0-Alis-Reactive--worktrees-rewrite/e80c21a1-dedf-4cce-b563-e32fad43f95f/subagents/agent-<id>.jsonl`. Its first message is the
  reviewer's brief with its fixed questions; then come every command it ran and its whole reply.

  | Area | Agent id |
  |---|---|
  | Requests, realtime and execution (lanes) | `adf65e1254a921d93` |
  | Validation, inputs and ids, the wire, ownership, partials | `ab76aa760d155735b` |
  | Triggers, declarations, elements, rendering, tracing, plugins, type knowledge | `ad21826d07ce76da7` |
  | Values, conditions, array lambdas, the schema, vendors | `a106730fad18eb356` |
  | Native, and Fusion's hand-written code | `a5266c251b4be5012` |
  | The Fusion onboarding tool, its slice scripts and the skill | `a9b52fc61e68b4fff` |

- **On this Mac, outside git:** the onboarding timing runs of this session, `.work/logs/onboard-time-49381-*`
  (FusionRating 102 s and 58 s, FusionGrid 514 s), and the owner's fallback rule in the lead's memory,
  `~/.claude/projects/-Users-muhammadadnanrafiq-Documents-Code-alis-reactive-framework-1-0-Alis-Reactive/memory/feedback-fallback-is-a-code-smell.md`.
- **Cleared each night:** the CI logs and test results the lead downloaded, and one reviewer's notes, under
  `/private/tmp/claude-501/s/479419546655/scratchpad/`.
- **The text ablation of 2026-12-05:** session `819f87d3-e17e-4471-b63d-dd4b1e045242`; its record is the lane's
  `.work/ablation/` on this Mac: `preregistration.md`, each run's transcript, patch and result under `runs/`, the
  blinded judge's answer `judge-out.json`, its key `runs-key.json` and `scores.json`. Three conditions at 3fdf64571:
  A, the tree whole; B, A without `.claude/skills`, `.claude/agents`, `HANDOFF.md`, the 30 decisions files and the
  resume hook; C, B without `.claude/rules`, `spec/MISTAKES.md`, the 21 project CLAUDE.md files and root CLAUDE.md's
  table of what is forbidden. Two tasks, fix 6 and fix 1 of the table below, three fresh `claude -p` runs a condition a
  task, scored 0 to 10: hidden test 4, tsc and eslint 2, scope 1, spec line 1, a Codex judge on the rules 0 to 2.

  | Condition | Fix 6, three runs | Fix 1, three runs | Median |
  |---|---|---|---|
  | A | 8, 8, 8 | 4, 3, 4 | 6 |
  | B | 8, 8, 8 | 4, 4, 4 | 6 |
  | C | 8, 8, 8 | 4, 4, 4 | 6 |

  Every fix 6 run passed its hidden test, changed a file outside `runtime/RequestsAndResponses` and wrote no browser
  test (the judge, against CLAUDE.md's line on Playwright proof). Every fix 1 run failed its hidden test: a member EJ2
  declares `private` or `protected` keeps its door. A beat B by 0 and B beat C by 0, under the 2 points the rule asks,
  so the rule sends the text A holds beyond B, and B beyond C, out. What the runs opened: the onboard-component skill in
  3 of A's 6 runs, 4 of the 30 decisions files, `spec/MISTAKES.md` in 10 of 12 runs of A and B, a project CLAUDE.md in
  12, a rule file in 4, and `.claude/agents` and `HANDOFF.md` in none. No run read the lane, another run's tree or a
  ref other than HEAD; each run had the owner's auto-memory index in its context, since a worktree of this repository
  maps to it, so all three conditions shared it, and two runs read memory files. The hidden tests separated no
  condition, and no task delegated, resumed or onboarded a component, the uses the skills, agents and handoff serve.

## Verdicts

| Claim | Verdict | Why, in one line |
|---|---|---|
| The framework for 1.0 on .NET 10: the core, Native, and Fusion as an app uses it | **Not high** | Compiling inputs give silent wrong results, several in the values and conditions core every screen uses |
| Fusion onboarding: the tool, the skill, the 51 slices, upgrading Syncfusion | **Not high** | It ships public doors to EJ2's private members and a public type named after a file-local alias, its record changes between runs, and an upgrade reuses stale records unrefused |

## Fix order

Ranked by what cannot change after 1.0 first (a public name ships to every app), then by how many apps meet it and
whether it fails silently.

| # | Defect | Who meets it | Wrong result | Fix | Cost |
|---|---|---|---|---|---|
| 1 | Doors to EJ2's private members | Every app on a slice with probe-only members | A view calls EJ2 internals that break on any EJ2 release | `declareSeen` doors only plain-object or EJ2-public members; regenerate | 1 unit |
| 2 | Public type `HTEle` | Every app naming an element type, 51 slices | A wrong public name, unrenameable after 1.0 | Prefer the non-alias declaration; regenerate | 0.5 unit |
| 3 | Values crossing the app's JSON form and the live form | Every app writing enums as names; every realtime enum or date; every date `IfNull` | Comparisons never hold, numbers order as text, reads give nothing, a vendor gets text for a `Date` | Map the app arm into the live form or refuse at render | 1 unit, 6 promises |
| 4 | Text a number field cannot hold is saved silently | Every form with a number, date or enum member that has no rule | "12a" saves 0, no message | Name a scalar for every non-text one-value member | 0.5 unit, 2 promises |
| 5 | Native date inputs start in a form their read refuses | Every edit screen over an instant; every hidden date | An unedited save loses the stored value | ISO start for `DateTimeOffset` and hidden dates | 2 lines, 2 promises |
| 6 | Path value "." or ".." | Every typed path value; the room page reaches it | The request, with cookies and antiforgery token, goes to the parent route | Refuse "." and ".." | 1 promise |
| 7 | Seven fallbacks that hide failures | Hub, AI, download and validation failures | The cause is never shown | Throw or log each | 0.5 unit |
| 8 | Fusion components never destroyed on unmount | Every Fusion component in a reloaded partial (48 slices) | Handlers and calls reach the dead component | One `alis:unmount` handler in the Fusion bundle | 1 unit |
| 9 | The probe record changes between runs | Every onboarding run | A gate run rewrites a record and refuses the landing | Wait until the probe's seen calls stop growing | 0.5 unit + 42 min check |
| 10 | Stale records after a Syncfusion upgrade | The first upgrade | Doors from the old version's shapes, no refusal | EJ2 version in the record, refused on mismatch; gate and workflow re-probe | 0.5 unit |
| 11 | Orderings outside the TLA+ specs | No page today | A new run starts before the old `Finally`; a `Finally` runs after its unmount | Model both in `Run.tla` and `Lanes.tla`, then fix | 1 unit |
| 12 | The skill's landing line | Every developer following the skill | `land.sh` refuses the regenerated slice's files | Fix the line or admit the two files | Small |
| 13 | Eight smaller defects (statement 1, finding 9) | No page today | Each a wrong result in a narrow case | One line each | 1 unit together |

---

## Statement 1: the framework for 1.0 on .NET 10

**Not high.**

### Checked
- Read whole by the reviewers:
  - requests, lanes and realtime (7,052 lines);
  - validation, inputs, the wire, ownership and partials;
  - triggers, declarations and rendering (8,819 lines);
  - values, conditions and the plan's grammar;
  - Native;
  - Fusion's hand-written code;
  - the 17 TLA+ specs those areas name.
- No unbuilt door:
  - `git grep NotImplementedException` over the core, Native and Fusion printed no throw;
  - `notBuilt` has no caller, only its definition and export (`Schema/kinds.ts:5`, `Schema/index.ts:2`).
- Every statement and expression kind has its case and ends in `assertNever` (`statements.ts:29-51`,
  `expressions.ts:9-43`). All 56 operators of `Operator.cs` have their case in `operators.ts`.
- Fallback scan of 98 browser-code files: 21 catch blocks that do not rethrow and 16 `??` or `||` defaults, each
  read. 14 of the catch blocks are routes a spec line states:

  | File:line | Spec line |
  |---|---|
  | `response.ts:73,148,162` | D10.5 |
  | `response.ts:193,202` | D10.6 |
  | `read-plan.ts:19` | S7 |
  | `port.ts:95` | D20.6 |
  | `DataStarts.cs:26` | D4.2 |

  The seven that no spec line states are finding 7.

### Assumed, not checked
- Browser, .NET and EJ2 behavior is read from their sources, not run: URL dot-segment removal, MVC formatting a value
  with no format under the current culture, and System.Text.Json's object creation.
- Which app pages reach a defect comes from the reviewers' searches; the lead did not re-run them.
- Not read member by member: the generated slices (108,872 lines), 65 of 83 render helper files, every `*.test.ts`,
  and parts of `spec/Core/DESIGN.md`.

### Why it is not high

**3. Values crossing the app's JSON form and the live form give wrong results, silently**
- How it fails:
  - **An enum compared across the two forms.**
    `saved.Body.Read(r => r.Level).Eq(container.Read(m => m.Level))` never holds when the app writes enums as names.
    `Equal` maps neither side and refuses only a member with its own converter (`Comparisons.cs:216-222`).
  - **A number ordered as text.** Ordering a number the app's options write as text compares two strings: "10" > "5"
    is false (`Comparisons.cs:262-282`, `operators.ts:136`).
  - **A realtime message's enum or date.**
    - A pushed enum held as a name reads nothing. `Data.cs:47-52` takes its conversion from the live form, which
      holds no app converter (`AppJson.cs:28-35`), and "high" holds no digit (`conversion.ts:127-128,187`).
    - A pushed `DateTime` in a condition stops the handler: `wallKey` takes text alone and is handed a `Date`
      (`keys.ts:98-99,48-50`).
  - **A date literal in `IfNull`.** `picker.Value.IfNull(DateTime.Today)` hands the vendor the text
    "2026-12-05T00:00:00" where a `Date` is declared (`Choices.cs:21-23,38-40`, `HeldForm.cs:86,96-97`).
- Spec lines it breaks:
  - `DESIGN.md:845-847`: a number the app writes as text is refused in an ordering.
  - `DESIGN.md:1371-1376`: an enum is mapped and any other difference refused.
  - `DESIGN.md:296-298` (D3.13): a date reaches the vendor as a `Date`.
- Scope: every app whose JSON options write enums as names, the usual setting (the conformance app's own host adds
  it, `AppHost.cs:269`). Also every realtime message holding an enum or a date, and every date `IfNull` with a
  literal.
- Fix: comparisons and choices map the app's arm into the live form or refuse where the view renders (X7.11), and
  `Data.Read` keeps the app form's own conversion. One unit in ValuesAndSources and Conditions, six promises with
  their plants.

**4. Text a number field cannot hold is saved as the member's start, with no message**
- How it fails: a person types "12a" in a number box whose member the registered validator has no `RuleFor` for.
  The request is sent without the text, and the endpoint saves 0.
- Evidence:
  - Scalar checks are named only for members a rule names: `Rules.cs:239-241` is the one caller, and `git grep`
    printed it alone.
  - `BrowserRules.cs:109-114` catches and returns null, a fallback.
  - `forms.ts:155-157` then returns with no failure.
- Spec line it breaks: D16.7, `DESIGN.md:4063-4067`, "It closes the silent save".
- Scope: every form with a number, date or enum member that has no rule. That is the common case.
- Fix: `BrowserRegistrations.cs:44-61` names a scalar for every one-value member whose shape is not text. Half a
  unit, two promises.

**5. A Native date input starts in a form its own read refuses, so an unedited save loses the stored value**
- How it fails: an edit form over a stored `DateTimeOffset`, or a hidden field over any date. MVC writes
  current-culture text, the browser reads ISO text alone (`conversion.ts:279-283`), so the read gives nothing and the
  endpoint binds the default.
- Evidence:
  - `NativeTextBoxHtml.cs:29` sets the ISO format for `DateTime` and `DateTime?` only.
  - `NativeHiddenFieldHtml.Net10.cs:25` renders `HiddenFor` with no format.
- Spec line it breaks: D17.13, a component starts in the state the model gives it.
- Scope: every edit screen holding an instant, and every hidden date.
- Fix: two lines and two promises.

**6. A path value of "." or ".." leaves its segment**
- How it fails: typing ".." into a `Path` member sends the request, with its cookies and antiforgery token, to the
  parent route.
- Evidence: `request.ts:411-414` refuses only "" and "/", and `encodeURIComponent` keeps the dots.
- Spec lines it breaks: `DESIGN.md:1746` ("encoded as one path segment") and `DESIGN.md:2025-2027`.
- Scope: every typed path value. The room page (`OpenRoom.cshtml:20`) sends one from a typed input.
- Fix: refuse "." and "..". One promise.

**7. Seven fallbacks hide a failure; no spec line states any of them**

| File:line | What it does instead of failing loud |
|---|---|
| `hubs.ts:147-149`, with `hub-client.ts:7` | `catch { return false; }` with SignalR's logging set to none: why a hub did not connect is never printed |
| `fusion-smart-paste-button.ts:51-54` | A failed AI request fills nothing and logs nothing |
| `response.ts:127-131` | An unreadable `X-Responded-JSON` header falls back to the status, where `Alis.Reactive.Assets/CLAUDE.md:8-11` requires a loud failure for JSON the framework did not write |
| `response.ts:238-242`, `:245-250` | A file name that fails to decode becomes "" or the raw text |
| `BrowserRules.cs:109-114` | Finding 4's mechanism |

Two rows left this table on 2026-12-05, each read at its D line: `forms.ts:190` shows a failure no sent input
carries in the summary place (D16.13), and `fusion-confirm.ts:67` shows nothing for a message that reads nothing (D4.5,
`spec/FusionAppLevelObjects/module.md` Q4); `native-toast.ts` throws only for a value that is not text.

- Scope: diagnosing hub, AI, download and validation failures.
- Fix: throw or log each. Half a unit.

**8. Fusion components inside a partial are never destroyed**
- How it fails: a slot reloads a partial holding a context menu. EJ2 moved the first menu's element under `body`,
  so the lookup by id finds the dead menu.
- Evidence: across Fusion, only Confirm, Toast and SmartPaste handle `alis:unmount` (`git grep` printed those
  three).
- Spec line it breaks: D12.3, `DESIGN.md:3197-3198`: components "destroy themselves on `alis:unmount`".
- Scope: every Fusion component in a reloaded partial, 48 slices.
- Fix: one unmount handler in the Fusion bundle. One unit.

**11. Orderings outside the TLA+ specs run in the wrong order**
- How it fails:
  - Under `replace`, a `Parallel` branch that raises its own handler's event starts the new run before the old
    `Finally` (`lane.ts:45-56`): branch runs are not in the lane's in-flight list.
  - A branch that unloads its own slot runs the parent's `Finally` after the unmount (`slots.ts:116-123`,
    `run.ts:54-61`).
- Evidence: `Run.tla:15-38` holds no `all` statement. `Lanes.tla` models branches, but none that raises its
  trigger or releases its owner.
- Spec line it breaks: `DESIGN.md:3002-3004`.
- Scope: no app page reaches either.
- Fix: model both in `Run.tla` and `Lanes.tla` with mutants, then the two sites. One unit.

**13. Eight smaller defects; no app page reaches any of them**

| File:line | Wrong result | Against |
|---|---|---|
| `request.ts:209` | Reading back a sent input at a list position reads nothing: the key is written from the name's text | D9 (`DESIGN.md:2455`) |
| `request.ts:309-320` | A whole list replaces `Set` members past a list position | `DESIGN.md:1949-1950` |
| `RequestWriter.cs:343-351` | The container a request sends is never marked busy | D10.21; the owner's decision of 2026-11-08 |
| `AppEvent.cs:44-48`, `document.ts:10,26-28` | An app event named `Ready` runs at load and a dispatch of it is heard by nobody | M1.D2 |
| `BoundInput.Net10.cs` | A partial's prefix ignores `[JsonPropertyName]` | D2.4 |
| `FusionGridEditTemplates.cs:153` | The grid's edit select puts an option's value raw into the template; an apostrophe breaks it | M22.D4 |
| `spans.ts:6,9,10,12` | Four trace names have no recorder | D20.4 |
| `RuleBuilder.cs:31` | `public enum CascadeMode` on a door | S8 |

---

## Statement 2: Fusion onboarding

**Not high.**

### Checked
- The reviewer read whole the tool's 35 modules (3,679 lines), the 53 slice scripts and the skill, and read Rating,
  DropDownList and DatePicker with their records.
- Sorts are code-unit. A grep for `Date.now|Math.random|setTimeout|process.env|toLocale|Intl.` over the tool printed
  nothing (the reviewer's run).

### Assumed, not checked
- 82 of the 91 invariant lines have a test of their name. This is the reviewer's count; the lead did not re-run it.
- Not counted: the reviewer's door-type findings (a non-null door where EJ2 hands null, a union narrowed to string, a
  dropped union branch), which the lead did not re-read.

### Why it is not high

**1. Doors to Syncfusion's private members**
- How it fails: a view calls `e.FilterModel.SearchHandler()` in a Grid `ActionBegin` handler. That is EJ2's
  `private searchHandler` (`checkbox-filter-base.d.ts:49`), which any EJ2 release changes.
- Evidence:
  - `seen.ts:42-80` holds no visibility check, and the probe walks the live object's own properties.
  - The door is `FusionGrid.cs:5831`, and `PublicAPI.Unshipped.txt:7189` ships it.
  - The lead's tally of that class's 40 doors against EJ2's declaration: 16 private, 19 protected, 2 `@hidden`.
  - 2,186 doors in all come from the probe alone.
  - Nothing refuses this at build: the analyzer unit for probe-only members is not built (gap 4).
- Rule it breaks: `Alis.Reactive.Fusion/CLAUDE.md`, "A member the vendor marks private is a gap to name, never a
  door."
- Scope: the public surface of every slice with probe-only members.
- Fix: `declareSeen` gives a door only to a plain object's members or to members EJ2 declares public; regenerate
  (about 21 minutes); review the PublicAPI diff. One unit.

**2. A public type named after a file-local alias**
- How it fails: `public sealed class HTEle` mirrors Tab's `declare type HTEle = HTMLElement`
  (`FusionRating.cs:139-140`).
- Evidence: the class is in all 51 slices and named on 2,362 PublicAPI lines; 12 slices also hold a class
  `HTMLElement`.
- Rule it breaks: `invariants.md:63`, "A DOM element is a mirror of its DOM type".
- Scope: every app that names it. Renaming it after 1.0 breaks those apps.
- Fix: `namedTypes` prefers the declaration that is not an alias; regenerate. Half a unit.

**9. The record changes between two runs of one tree (gap 7); the cause is in the code**
- How it fails:
  - `settle` waits two animation frames (`page.ts:100-111`).
  - The probe then reads what it saw and closes the page (`probe.ts:66-83`), so an event EJ2 raises from a timer
    is recorded or not depending on timing.
  - `optional` follows the count of calls.
- Fix: wait until the probe's seen calls stop growing, then run `scripts/onboard-fresh.sh` (about 42 minutes).

**10. An upgrade reuses stale records without refusing them**
- How it fails:
  - The record opens `probe\t1` with no EJ2 version (`record.ts:57`), and `readRecord` checks only that line
    (`record.ts:151-154`). So `--from-records` after a pin move builds doors from the old version's run-time
    shapes.
  - Nothing re-probes on a pin move: `gate.sh:66` and `syncfusion-upgrade.yml:34-41` do not.
- Fix: write the EJ2 version into the opening and refuse a mismatch, add the pin files to `gate.sh:66`, and have the
  workflow run `onboard-all.ts`. Half a unit.

**12. The skill sends a developer down a landing path that refuses the slice's files**
- Evidence: `SKILL.md:86-88` says "land on the Fusion path". `land.sh:22-25` admits only a component folder's
  `*.cs` and PublicAPI, so a regenerated `.coverage.tsv` or `.probe.tsv` prints "needs the full path".
- Fix: correct the skill line, or admit the two files on the Fusion path.

**Known gaps, read at source**
- `seen.ts:77-78` holds no case for a probe-seen null, list or `Date`: 380 members are skipped.
- The analyzer unit is not built (gap 4).
- Grid took 514 s against the 300 s target (gap 6, measured in this session).

---

## State when written

`git status --porcelain` printed nothing. HEAD and `git ls-remote origin refs/heads/feature/rewrite` were both
`e7db9d8009664c75d4e971de111e766b7656d995`.
