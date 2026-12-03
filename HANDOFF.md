# Handoff

Written at `date`: Wed Dec  2 21:29:21 EST 2026

## State, as `scripts/state.py` reads it from git
note: open: 57, each in the notes block below
note: closed 2026-11-25 | direction | the queue of this file | RowContainers | "1 seems more aligned, but make sure that : its follow-up RowContainers landed
unit: landed (125): OnboardIR, BodilessCheck, CheckoutTrap, SpecCiCold, MacTlc, ContainerOnly, CoreLeads, NarrowedPlan, CoreStatus, DefinitionOfDone, DesignCounts, DesignedAsks, DesignerClaims, EmptyTextItem, FormDataBoundaryNet48, FlagsAttribute, FormDataBoundary, MultipartFileList, NativeDateValue, FreshAppSlice, FusionAudit, FusionComboBoxFollowThrough, FusionOnboardingNotes, FusionComboBoxPayload, G13Forms, InputForm, InputSent, InputSentForms, JsonNoContent, ListFromSources, ListPosition, MarkdownLand, MistakesAsRules, MistakesCarried, MistakesShort, MoveInDoorMap, MoveInAvailability, MoveInContacts, MoveInCoordinators, MoveInDefaults, MoveInDepositDiet, MoveInDiscard, MoveInDocuments, MoveInDraftAdmission, MoveInMedicationsPharmacy, MoveInNavigationReadiness, MoveInOwners, MoveInPayerPricing, MoveInReception, MoveInReviewAcceptance, MoveInSessionScope, Mvc5JsonNames, Mvc5Razor, Mvc5Roster, Mvc5ViewsCompiled, Net48BrowserHost, Net48TwinFollowThrough, NpmAudit, OnboardBatch1, OnboardBatch2, OnboardBatch3, OnboardBatch4, OnboardBatch5, OnboardingDecisions, OnboardingForms, OnboardingJudge, OnboardOwners, OnboardProbe, OnboardingRaise, OnboardTool, OnboardingTools, EventTrusted, OneDoor, Operators, QueueReach, RetirePicomatchException, FusionCareInputs, FusionCheckBoxWave, FusionDatePickerWave, FusionDateTimePickerCare, FusionEditorsWave, FusionFullOnboardingHandoff, FusionGridDownloadEvidence, FusionInputsWave, FusionComponentLanding, FusionLeanRating, FusionMaskedTextBoxCare, FusionNumericStep, FusionOnboardingConfidence, FusionOnboardingPilotFollowup, FusionRadioButtonWave, FusionScopedPush, FusionBreadcrumb, FusionConfirm, FusionMenu, FusionSidebar, FusionToast, FusionToolbar, FusionSmartPasteButton, FusionSwitchContinuation, FusionSwitchFull, FusionTextAreaCare, FusionTextBoxWave, GridBedsRule, GridScreenModules, FusionGridSmartPaste, GridSupported, SmartPasteSupported, RowContainers, Section4Close, SentPosition, SkillChildModel, SkillModelInstance, SkillLicenseNotice, SkillStable, SplitValue, StateSpecUnits, TextBodyCheck, UnitsClosed, UnitsReread, ValidationForms, WorldRecords, WriterMove, X37Net48, ZshModifier
unit: unbriefed (23): SlicesViews, SlicesInputs, NativeDateInput, FreshAppDocs, FusionApiOperations, IntegrationPrep, FusionFormBuilder, FusionGridApi, GridBulkActions, GridCellReview, FusionGridColumns, FusionGridContract, GridEditorApi, FusionGridExports, GridLargeCensus, GridQueryApi, FusionGridRemote, FusionGridSelection, GridWardTransfer, FusionQueryBuilder, OnboardInputs, TanStackCharts, TanStackTable
unit: returned (6): FusionComboBoxDataManager, FusionComboBoxEquipmentAvailability, FusionComboBoxLiveCatalogue, FusionComboBoxOnboardingReplay, FusionComboBoxServerSearch, FusionNumericDecrement
unit: building (2): MoveInOwners, FusionSwitchLunaExperiment
unit: ready (3): FusionDropDownListWave, FusionNumericDecrementApi, FusionNumericTextBoxWave
Each unit's worktree, reason and next command: `python3 scripts/state.py`.
lane: pushing at f24099376 on feature/rewrite
  leaves by: the last line `scripts/push.sh` prints
  exit line: "remote equals HEAD"
  goes to: lane: pushed
ci: unread at f24099376
  leaves by: `python3 scripts/ci.py`
  exit line: "ci at" the commit, with each job
  goes to: ci: running, ci: failed or ci: passed
file: over CLAUDE.md: holds 201 lines, its limit 200
  leaves by: a unit that splits or cuts it; the mistakes are condensed, kinds merged, each line short enough to follow
  exit line: "landed"
  goes to: gone
file: over .claude/rules/process.md: holds 154 lines, its limit 150
file: over spec/CLAUDE.md: holds 2181 lines, its limit 150
file: over HANDOFF.md: holds 181 lines, its limit 150
file: over tests/Alis.Reactive.Conformance.App/CLAUDE.md: holds 201 lines, its limit 150
file: over tests/Alis.Reactive.Conformance.PlaywrightTests/CLAUDE.md: holds 237 lines, its limit 150
machine: review due : 20 units have landed since .claude/rules/process.md last changed
  leaves by: a unit that changes this file, the lead's without waiting for the owner, the framework's quality bar never lowered
  read first: the units sent back, the kinds of mistake that grew, the states no unit met
  exit line: "landed"
  goes to: gone

## Where it stands
- Branch: feature/rewrite
- HEAD: f24099376 Name each type only the probe describes under its slice's EJ2 class, so no two records describe one type
- Full check: spec check at f24099376: 40 of 40 checks pass
- .work/last-run.txt: 20261202-211006-80232 f24099376

## Landed since the commit before the last spec: STATE commit
f24099376 Name each type only the probe describes under its slice's EJ2 class, so no two records describe one type
9d660088b spec: STATE and handoff at 5c344fdf3

## Open
open: 9 promises with no browser test, 0 runtime cases not built, 0 doors not implemented
Each, by file and line: `python3 scripts/open.py`.

## The owner's latest decisions
spec/CLAUDE.md:563: - The owner, 2026-12-02 (verbatim in `spec/NOTES.md`), on onboarding: each Fusion slice is onboarded by its slice
spec/CLAUDE.md:569: - The owner, 2026-12-02 (verbatim in `spec/NOTES.md`): a Fusion slice is proved by its primitives, the analyzers

## The owner's notes that are open: date | kind | home | follow-up | the owner's words
<!-- notes -->
- 2026-12-02 | decision | spec/CLAUDE.md, Fusion: the onboarding engine is TypeScript checked by tsc, and an analyzer unit for value types, Argument doors and probe-only members follows the tool | the onboarding tool units, then the analyzer unit | "what produces better ourcomes choose that"
- 2026-12-02 | quality rule | Alis.Reactive.Fusion/Onboarding, a regular expression is an exception on a list a test holds, and no helper: each function in the module whose one job uses it | the onboarding tool units | "i would encourage one qualty rules, use of regular expression is an exception, never use helper like things. it just means u do not understand what you doing"
- 2026-12-02 | quality rule | Alis.Reactive.Fusion/Onboarding, compiler-level code: one responsibility per module, an intermediate representation between deciding and emitting, judged by a Fable designer before it is built | the onboarding tool units | "its implementing modular concept, and S in solid where things are well designed, this is the highest level of risk to mitigate for framework success, so treat it such. consule with fable judge, once you have exact implemenation sketchd out not in theory"
- 2026-12-02 | correction | .claude/skills/onboard-component, the skill called stable only when one command probes and generates every slice and prints how many of 51 pass, its second run changing no file | the all-slices runner unit | "again, this is emergency response, you have not considered anything when responding. we agreed that we will not repeat past mistakes, and yet here we are"
- 2026-12-02 | decision | spec/CLAUDE.md, Fusion: a slice is proved by its primitives, the analyzers, the probe's record, the drift test and the tool's invariants, never by a page test of its own; the pages that use it keep passing | the all-slices runner unit | "for consuemers i do not care about their own tests, because as long you can gurantee correct reactive permtives are used, we already know frameowrk works"
- 2026-12-02 | decision | spec/CLAUDE.md, Fusion: a new Syncfusion version regenerates every slice and consumers update, with no previous version supported; a lean skill over one tool, one deliberate script per component | the all-slices runner unit | "If a delibrate script is required per component then we keep skill lean, and write a proper tool that has vertical slice script for each component, and shared determistic way to determine where it needs to be. Then run anytime for all components of fusion, it will onboard. 2nd goal, if ran on diff version of fusion, it will re-generate all vertical slices, and consumers will be forced to udpate, no prvious version support is the decision(mine)."
- 2026-12-02 | decision | .claude/skills/onboard-component, the probe reads an EJ2 model object by its properties and the generator stops on two members of one class with one C# name | the skill unit ChildModel | "Fix the cause (Recommended)", to the DropDownButton itemTemplate gap batch 3 found
- 2026-12-02 | direction | the queue of this file | queue | "lets not worry about if it pass on isolated run the browsers is tricky"
- 2026-12-02 | correction | .claude/skills/onboard-component, every family the sweep finds when every page compiles against all 51 generated slices, fixed in one skill unit with a test each | the unit that stabilizes the skill | "i am asking you again, please stablize skill."
- 2026-12-02 | correction | .claude/skills/onboard-component, each EJ2 type form the framework carries, decided by the census | the unit that closes every EJ2 type form (7d9aa9808, landed) | "yes, why ur skill still got it worng, i need you be inhigh confidence dude, skill is production code, repated it manytimes"
- 2026-12-02 | correction | .claude/skills/onboard-component, the framework's features mapped onto each EJ2 type form up front | the unit that closes every EJ2 type form (7d9aa9808, landed) | "but you knew framework feature exactly spelled out like after i forced your write clearly."
- 2026-12-02 | direction | the queue of this file | queue | "yes get rid of those, if those written, must be poor onboarding, regardless if mistakes are there, we only need to run skill again"
- 2026-12-02 | direction | the queue of this file | queue | "widthinpixes is such super low value thing to put in test anyway"
- 2026-12-02 | direction | the queue of this file | queue | "I mean, i want the skill to be the default, i wont care what exist already, but architecgure of course, so that will be fresh onboarding so we spend less and get correct results"
- 2026-11-26 | direction | the queue of this file | queue | "please note down you can not change framework code now. let me  know if that ever become a case."
- 2026-11-26 | direction | the queue of this file | queue | "yes, you should use the skill for onboarding with, with explicit scope and outcome, continusoly improve skill if it do not pass the quality bar."
- 2026-11-26 | direction | the queue of this file | queue | "why bring that to me, framework is complete for now, skip it if you can not onboard sir. Either previous sessions were wasted but agents spent 2 days covering that"
- 2026-11-26 | direction | the queue of this file | queue | "lets hold on tracing, finish every other framework, and then leave handoff codex will take over"
- 2026-11-18 | direction | the queue of this file | queue | "Think of real domain, which has all these complexities. Get rid of this desk thinking. Keep other pages, other browser tasks, but write this complex app from ground up with full scale complexity. This framework has features to handle it."
- 2026-11-18 | direction | the queue of this file | queue | "I want you to build a skill out of that TLA plus and schema, which will be used by every consumer as well." "This skill you are building should be a guiding principle for any developer to write any complex app by simple decisions, because it has a map, right? It has clear names, right?"
- 2026-11-18 | decision | spec/CLAUDE.md, the conformance app's decisions | MoveInSpec | "This should not be in the skill. This is for you to use the skill to write the app, but you have to first list down every feature the app will have ... The specs of the apps are a separate thing, but you should get help from the specs and the TLA plus that how that app should be written." "Why you need to do inventory again? You have TLA+, you have schema."
- 2026-11-18 | decision | spec/CLAUDE.md, the conformance app's decisions | MoveInSpec | "The framework is not getting new code except the current module in progress. You gotta build the features of the app, and you are already building a skill that will help you write quickly. What decision you are talking about?"
- 2026-11-18 | decision | spec/CLAUDE.md, the conformance app's decisions | MoveInSpec | "Yeah, I'm fine with the native packages." "Are you going to write components from scratch? That is what the TypeScript component was written for, right? So we can exercise the framework with conformance app, so it stay faster."
- 2026-11-18 | quality rule | spec/Reference/native.json and tests/Alis.Reactive.Conformance.App/CLAUDE.md | ConformanceMembers | "Does it have a property returning a complex object, method, multiple parameters? You know, all those combinations have been repeated like 100 times by me." "does conformance has promise. So you can test the lanes of sync and async."
- 2026-11-18 | quality rule | tests/Alis.Reactive.Conformance.App/CLAUDE.md | MoveInSpec | "Build an app which has all possible combinations." "Where is chain request? Where is parallel request? Where is complex conditions within each module? Where is header? Where is query string? Where is hidden fields? Where is getting value from other component?"
- 2026-11-17 | process rule | .claude/rules/process.md | queue | "your whole goal is to get the tooling, the process, the quality rules, how to engage agents, how to scope their work, how to explicitly state what done means, and even for yourself, handoff before compaction notes, keeping it live, how to update status, the whole harness has to be reviewed." Left of it: a planted-defect line for each promise read by the landing script; the conformance app's coverage of the core's doors as a number; the independent inspection of the runtime and the core.
- 2026-11-18 | decision | spec/CLAUDE.md | DecisionsByModule | "where you're gonna keep the decisions. So it cannot be one bulky file."
- 2026-11-18 | quality rule | .claude/rules/views.md, and an analyzer of Alis.Reactive.Analyzers that refuses a plan opened over dynamic or object | TypedDoors | "Dude, why would you use dynamic? The whole point of the framework is tight, and you end up using dynamic. What a pity."
- 2026-11-18 | quality rule | tests/Alis.Reactive.Conformance.App/CLAUDE.md | MoveInSlice1 | "For the app, you need to build fake data ... Sending request isn't enough. It has to send the correct payload so you can observe what is being returned, what is being changed ... you gotta build the domain model of the apps in memory so that you can observe real behavior rather than just assume, oh, I sent the request."
- 2026-11-18 | direction | the queue of this file | queue | "I don't need acceptance numbers, sir. I need that complex app behavior asserted and proved. I am done with hearing excuses or fake numbers."
- 2026-11-19 | direction | the queue of this file | queue | "please do not do patch fix, do proper root cause fix with proof, this is super important quality bar" for Fusion member and payload onboarding.
- 2026-11-19 | direction | the queue of this file | queue | "Produce the Fusion audit first." Then "we should be doing audit, and fixing skill, and checks, so we do not re-work like crazy all the time."
- 2026-11-19 | direction | the queue of this file | queue | "how about implementing server side search in combobox as 5th one" and "use multiple events on one comobobox as well - infact all complex". The server-search unit follows the four-choice payload unit.
- 2026-11-19 | direction | the queue of this file | queue | "i would be curious to add more combox where we use some of its useful meethods" and "some props as well, especially complex ones.." and "use diff comoboxes so u do not get confused or future readers". Keep the transport catalogue properties and methods, interpreter search, and real vendor Promise examples distinct.
- 2026-11-19 | direction | the queue of this file | queue | "showspinner of compobox and hide when it succed" and "comobobox has methods showspinner and hidespinner". The interpreter-search fixture holds a request and checks the actual ComboBox spinner.
- 2026-11-19 | direction | the queue of this file | queue | "use this as refereces to the skill so it works" and "and then test the skill actually" and "yeah lets make skill perform with very high confidence so you can onboard other components". The replay checks the pinned ComboBox and held-out NumericTextBox.
- 2026-11-19 | direction | the queue of this file | queue | "lets onboard datamanager only for combobox and leave it for the rest, but have it in skill so if i ask onboard for that component". The direct, component-local DataManager example builds in ../fusion-combobox-data-manager.
- 2026-11-20 | direction | the queue of this file | queue | "please priortise framework over mvc5 or other. Framework, then fusion or mvc should go in parallel. The validation is built to work regardlessof consumers. But if consumer need something specific, we should design it like row level action which has same framework permitives"
- 2026-11-20 | direction | the queue of this file | queue | "If you image if i decide to onboard *IF* TanStack components pure JS Table... then validation still work." "adapter is not default choice, i would prefer if none is needed for any consumer"
- 2026-11-20 | direction | the queue of this file | queue | "new session will re-discover, bring concrete and fully thought through one proposal to do which aligns with framework vision, and not add lower quality or hacks." "We stay on same branch, and follow the process. Quality bar will be never be lowered. But I am okay to adapt modern LLM patterns to arrive at correct, and well designed solution"
- 2026-11-23 | direction | the queue of this file | queue | "keep worktree around"
- 2026-11-23 | direction | the queue of this file | queue | "nah splitting inputbinidng now is such a huge change, explain in more detail, that could set us back to zero", then "yes, on input i will not approve that change in isolation, must have thought through design so prepare that, adhoc recommondations are forbidden"
- 2026-11-24 | direction | the queue of this file | queue | "never lower the quality - just reminder"
- 2026-11-25 | direction | the queue of this file | RowContainers | "1 seems more aligned, but make sure that all use cases are satified, including where bulk edit say row gets validated. I would like to see each use case form here before you action it." "Its very critical to get this right with high quality code and keep grammer and dev experience." "Bulk Edit is not about checking one row alone, it has two use cases, if action is in row, then row validate, if its applying to all rows then all validate." "write these use cases a md document, take this to fable xhigh designer, ask it to deliver on correctness, grammer consistency, quality, typed and your document must contain small but complete use examples. so design from fable is expected to be complete, then it gets tla+ and then it lands without loosing quality"
- 2026-12-01 | direction | the queue of this file | queue | "Framework is complete in current shape. The onboarding has been stalled because of the onboarding skill for fusion components has been performing poorly in scoping what to onboard with high confidence ... We onboard public members, and do target browser verification for features where confidence is low to get high. Access the situation, where onboarding of one component is done within 5 mins, and stable 1.0 can be shipped. I expect a clear headed plan with exact defination of done. Know that its green field project." Then "what if we do not test the fusion components because framework behavior is already tested. The only gap is how accurate the skill onboards, and some parts for sure can be determistic."
- 2026-12-01 | correction | .claude/skills/onboard-component/SKILL.md, a line that the framework freeze of 2026-11-26 leaves the onboarding skill and its tools open | the unit that switches the vendor contract on for Fusion | "how the build tooling is frozen, framework itself is frozen but onboarding skill and its tools are wide open sir"
- 2026-12-01 | direction | the queue of this file | queue | "Find the optimal path to 1.0 that proves high quality, correctness and determistic onboarding (where applicable) with high confidence"
- 2026-12-01 | direction | the queue of this file | queue | "Ok before you start. List the features of framework that will be used in onboarding fusion components public members. I want to make sure that the following are covered. 1- Nest complex Event Payload as Nested clases, in vertical slice. 2- Vertical slice is maintained. 3-If there are promises in the public API, framework support that. From my memory, framework support all public members of JS, that includes props, methods, callbacks, events, nested props, a method call nested in complex object as dot path, return values etc. If you can reliable prove for one component, I am willing to nuke the existing onboarding of fusion and use this skill to do it in jiffy"
- 2026-12-01 | direction | the queue of this file | queue | "i know for sure Promise is supported in framework, but i do not understand your callback line. well promise is supported, not sure if its for property. Lets build a list of exact knowns so onboardding skill can written that works detemeristically ...so on - stop hedging. this is critcial to success of it. If you prove on a component, yes nuking does not cost us anything"
- 2026-12-01 | direction | the queue of this file | queue | "once you have the whole skill and its tooling done. use fable xhigh judge to solidfy the process, so we move forward and not stuck in procastinate mode"
- 2026-12-01 | correction | .claude/skills/onboard-component/SKILL.md, the per-component browser probe that settles each member EJ2's types leave open | the unit that rewrites the onboarding skill | "I do not agree with Always skipped: That part is non-determistic, because almost every event payload is any, meaning none of it will be onboarded. That is why the skill must have a per component html based tooling to get the JS Members and onboarded. It will become near determistic, if you are thinking clearly. That is exactly where existing trashed/bad skill went wrong."
- 2026-12-01 | direction | the queue of this file | queue | "totally re-write the skill as per claude best practices and then use skill after nuking one simple, medium and complex component. Do not bloat or repeate previous attempts on skills. This is critical to the success of framework."
- 2026-12-01 | direction | the queue of this file | queue | "please ensure the focus on the skill. we have to achieve high confidence in it."
- 2026-12-01 | direction | the queue of this file | queue | "the skil is the critical piece, please make sure you are writing a high quality code that is maintainable, and provide us the determistic high confidence."
- 2026-12-01 | direction | the queue of this file | queue | "If you find yourself going into edge cases for the skill, bring it up to me with concerte example, i can help you decide if you can not yourself"
- 2026-12-01 | direction | the queue of this file | queue | "the existing skill migh have onboarded wrongly, so do not use as your correction benchmark sir"
- 2026-12-01 | direction | the queue of this file | queue | "yeah in special cases, enum is prefered if it offer typeness and stable, but i will drop Datamanager altoghter, and delete tests cases that use datamanger. The reason is that datamanager is special case and can be onboarded as shared on every component where it support since its api stays same."
- 2026-12-01 | direction | the queue of this file | queue | "another reason is that we have first class support of http, datamanager was onboarded to push framework to see if promises types...members can be onboarded which is proven from datamanager"
<!-- /notes -->

## Next
<!-- next -->
### Open Fusion promises

The 2026-11-26 tracing hold stands. PR #247 ships the core, Fusion and selected Native slices.
Use the landed shared API. Land on `feature/rewrite` and retain worktrees.

**1. Start.** Read `AGENTS.md` and `.claude/rules/process.md`, source `scripts/toolchain-env.sh`, set
`JAVA_HOME=/opt/homebrew/opt/openjdk`, and run `scripts/doctor.sh` and `python3 scripts/state.py`. Read this handoff whole. Use
`/Users/muhammadadnanrafiq/Documents/Code/alis-reactive-framework-1-0/Alis.Reactive/.worktrees/rewrite` with uppercase Code.

**2. Core.** U1 to U6 and U8 to U22 are closed in `spec/REWRITE.md` section 4. The last core landing passed
853 of 853. CI at 39de1909b passed 10 of 10 jobs, including net48 and both consumer hosts.

**3. U7, held.** Eight tests and code stand. The open wiring, span docs, console harness and net48
traceparent proof are in `.worktrees/fresh-app-docs/.landing/FreshAppDocs/design.md` sections 2.1 and 2.2.
The design is unrun at 3a8ec7120 and backed up on origin at `backup/rewrite/fresh-app-docs`. Await the owner.

**4. After the core: Fusion and Native (U23 to U27).** U23 has 307 of 307 placed tests, U24 57 of 57, U25 38 of 38,
U26 402 of 411, and U27 is closed with all 4 placed browser cases passing. M23.X1 and X4 prove literal notes
and oldest-first dismissal. M23.X2 and X3 prove the confirmation text and localized layout.
   1. The shell proves X1032, X1024, X1002 and X406. M21.X1110 proves explicit and configured NumericTextBox steps.
   2. Eight FusionGrid cases remain. M21.X201’s three filenames matched on the Evening Handoff page at 724901000,
      but all three diagnostics saw Exported when expecting Exporting. On EJ2 33.1.47, XLSX resolves before save
      starts the download, while CSV and PDF dispatch their links before settlement. Blob mode only returns data.
      A later browser read misses initiation and D11.3 stops a sync declaration at Exporting.
      On the bed board the unconditional Beds rule runs on edit. Saving 0 shows the validator's message under
      the cell, and correcting the count to 1 saves (M21.X211). That case, two M21.X203 refusals and the two
      M21.X205 edits need a typed way to supply the app validator's rules to GridColumn.ValidationRules.
   3. Smart Paste net10 proves the protected POST and late mount. M21.X803_1 still needs Fusion assets and a
      protected MVC 5 intake route and fixture under IIS Express.

### Full Fusion onboarding

EJ2 `created` is excluded across Fusion. The [Switch pilot](spec/FusionComponents/audit/switch-coverage.md) and Luna replay are complete.
Switch added 13 cases in 61m40s to publication, including 37m13s in checks. The first three inputs added 62 cases in
138m46s with 117m57s in checks. [CheckBox](spec/FusionComponents/audit/checkbox-coverage.md), [RadioButton](spec/FusionComponents/audit/radiobutton-coverage.md)
and [TextBox](spec/FusionComponents/audit/textbox-coverage.md) passed 958/958 at e899e3db0. CI at 41d01e88e passed 10/10 after a Windows rerun.

[NumericTextBox](spec/FusionComponents/audit/numerictextbox-coverage.md), [DatePicker](spec/FusionComponents/audit/datepicker-coverage.md)
and [DropDownList](spec/FusionComponents/audit/dropdownlist-coverage.md) landed at 1f33c53ff. Ward stocktakes, arrival dates and ward
transfers added 158 net10 cases. Final selections passed 40/40, 71/71 and 53/53.
Both Release targets built. The landing passed 1116/1116 and the spec 40/40. Elapsed through full check was 305m30s with 278m28s in checks.
356 selective assertion failures were verified. The owner authorized 24 DropDownList sides to ship with their passing browser cases.
One side completed during the decision. The DropDownList record identifies all 23 remaining mutation-evidence gaps.

[MaskedTextBox](spec/FusionComponents/audit/maskedtextbox-coverage.md), [TextArea](spec/FusionComponents/audit/textarea-coverage.md)
and [DateTimePicker](spec/FusionComponents/audit/datetimepicker-coverage.md) landed at c849b3b96. Staff can prepare a formatted
contact slip or dialer digits, lock and reopen a care note, and choose check-in or assessment intervals. Six net10 cases
passed across the three slices, including their existing bound cases. Each of the six planted mistakes failed its own assertion.
Brief to restored proof was 10m47s, 7m21s and 9m42s respectively. The shared landing passed 1119/1119 and the spec 40/40.
Elapsed from the first brief through the pre-push full check was 39m37s.

[Grid](spec/FusionComponents/audit/grid-coverage.md) and [Smart Paste](spec/FusionComponents/audit/smartpastebutton-coverage.md)
landed at 5dc3defbf. The native care controls were assigned to their module at 1bdf23a95. The pages cover resident directories, service edits, selections, handovers, billing and referral intake.
The shared net10 run passed 1166/1166 and the spec passed 40/40. The coverage records identify the exercised signatures,
the limits of the pinned vendor shapes and both host manifests. Restored proof took 24m09s for Grid and 24m56s for Smart Paste.
The batch took 82m25s through the pre-push spec check.

**Fusion onboarding completed.** The [skill](.claude/skills/onboard-component/SKILL.md) and Rating pilot landed through ea87eedf4. Staff can show the lunch score and lower it from 4 / 5 to 3 / 5. Mapping ShowLabel to showTooltip lost the visible label. Restored net10 proof took 2m48s from the brief. Publication through the pre-push spec check took 29m25s after proof. Both Fusion targets built. The component gate ran the Rating fixture. The eight Grid promises, MVC 5 Smart Paste and U7 tracing remain parked.

**5. Gaps named, not built:** an object held as a dictionary's value in a JSON body on MVC 5 (no probe of MVC 5's
dictionary binding); `Console` false has no browser promise; the fresh MVC 5 app's net48 consumer fixture fails on this
Mac for "-tl:off" (CI's Windows job runs it). The net48 `OpenTelemetryExporter` belongs to the held tracing work.
<!-- /next -->
