# Decisions: Fusion components

Module 21 of `spec/CLAUDE.md`, which names every decisions file. A new entry is written at the top. Each entry dated
2026-12-02 or before stands word for word as `spec/CLAUDE.md` held it at 261fe87bc, in the order it had there; where
one says "above", "below", "here", "this file" or "this section", it means that file as it stood then.

- The owner, 2026-12-04 (verbatim in `spec/NOTES.md`), correcting the lead: the onboarding tool is stable only when a
  fresh checkout onboards every slice. `scripts/onboard-fresh.sh` runs `Alis.Reactive.Fusion/Onboarding/onboard-all.ts`
  twice in a new worktree that holds the toolchain and the npm lock alone, and ends on its last line only when both
  runs print 51 of 51 and neither changes a file. A run restores `Alis.Reactive.Fusion` from its lock before it
  probes or writes, and the gate runs the script for any change to the tool or to a slice script.
- The owner, 2026-12-04 (verbatim in `spec/NOTES.md`): Smart Paste's antiforgery token on MVC 5 takes no browser
  test, so M21.X803's second promise, the net48 intake page, leaves with its placement. Its first promise and its
  test prove the token on net10.
- The owner, 2026-12-03 (verbatim in `spec/NOTES.md`), on the Grid's open promises, with no change to the framework.
  A grid hands no rule to a column's editor: its changed rows post in a request container, whose validator checks
  each row in the browser before the request is sent, a conditional rule included (M21.X205, M21.X211), so M21.X203's
  refusals of a rule a column's editor cannot check leave with main's grid validation door. M21.X201's three promises
  of the status at the instant a download starts leave, since M21.X241 to M21.X243 prove each download and the step
  after the Grid's promise.
- The owner, 2026-12-03 (verbatim in `spec/NOTES.md`): a member EJ2 types with no closed set keeps the door the
  onboarding tool generates, and no enum is written for it by hand. Position's X and Y stay a string door and a number
  door, since EJ2 types them string or number and lists no value; keyConfigs' keys stay strings, since EJ2's one list
  of them is a protected member; ModuleDeclaration's args, an Object[] that holds the component itself, gets no door.
- The owner, 2026-11-27 (verbatim in `spec/NOTES.md`), on the ward Grid: the unconditional Beds rule is checked when
  staff edit the cell. Zero shows the validator's message under Beds and a positive count saves (M21.X211).
- The owner, 2026-11-09: "the synfusion TS is loose ... for event payload, hook up in the code with javascript in
  browser, and see what they are - I would not go after fullest chain of dom calls there but only public props and
  methods or promises", and "focus on stable high quality framework, since depenancy is inverted and component can be
  onbarded, for the featuers where there is low confidence, developers can request it and onboard, but I would love to
  make it automated but with high confidence." A shipped declaration holds a vendor member only with high confidence:
  the vendor's TypeScript declares it public (neither `@private` nor `@hidden`) with a concrete type, or a browser probe
  (`spec/probes/ej2-payloads.mjs`) pins what the browser hands or takes where that TypeScript says `any`, `Object` or a
  loose union. Any other member is refused with its reason, carried by the doors an app onboards it with (M21.N2,
  M12.N1), and the probes rerun on every vendor upgrade.
- The owner, 2026-12-01 (verbatim in `spec/NOTES.md`), on EJ2's DataManager: it leaves 1.0. The framework's HTTP
  feeds a component, and DataManager has done its work, proving that members typed with promises onboard. No generated
  door takes or holds it, and the pages and tests that use it are deleted in a unit of their own. Where a string takes
  a stable closed set, a typed enum is preferred, as the onboarding skill's `literals` state one.
- The owner, 2026-12-01 (verbatim in `spec/NOTES.md`), answering two questions of the onboarding skill. A member EJ2
  types as one row or a list of them, as Grid's RowSelected data, is two doors on every slice, `Data<TRow>()` for one
  row and `DataRows<TRow>()` for the list, and the page reads the one its grid hands. A type EJ2 marks `@hidden` with
  a method or a function member is never mirrored as a live object, so Grid's IGrid, IEditCell, IFilter and data
  module get no door; one of plain data keeps its record and its mirror, as `FusionGridIndex` and
  `FusionGridDataResult` do.
- The owner, 2026-12-02 (verbatim in `spec/NOTES.md`), on onboarding: each Fusion slice is onboarded by its slice
  script in its folder, as `Alis.Reactive.Fusion/FusionComponents/FusionRating/FusionRating.onboard.ts`, over one
  tool, `Alis.Reactive.Fusion/Onboarding`, whose `Alis.Reactive.Fusion/Onboarding/onboard-all.ts` onboards every slice
  and ends on how many of 51 it onboarded. A new Syncfusion version regenerates
  every slice and an app moves to its doors, with no previous version supported. The tool is compiler code in
  TypeScript checked by tsc, one responsibility a module, and a regular expression in it is an exception.
- The owner, 2026-12-02 (verbatim in `spec/NOTES.md`): a Fusion slice is proved by its primitives, the analyzers
  against EJ2's contract, the probe's record, the drift test and the tool's invariants, never by a page test of its
  own, and the pages that use it keep passing. The analyzers check each door's member, kind, promise, null and event;
  an analyzer unit after the tool adds the value types, the Argument doors and the members only the probe saw.
- The owner, 2026-11-09, on a Fusion slice's class name: "I prefixed with Fusion*" "to avoid name collision", and
  chose Syncfusion's name after the prefix. A slice's class is `Fusion` and the EJ2 class it renders, so an app that
  imports Syncfusion's own C# types (its MaskedTextBox in Syncfusion.EJ2.Inputs) meets no ambiguous name, and Syncfusion's
  documentation names the same component: FusionInputMask becomes FusionMaskedTextBox, and FusionFileUpload becomes
  FusionUploader; the other 48 slices already follow it.
- The owner, 2026-11-09: "html browser proof will actually be part of rewrite with high confidence where public
  members are not clear enough". Each browser fact a declaration rests on names the proof the rewrite ships with it:
  a sandbox page that shows the pinned member through the framework's own read (a payload member set as an
  element's text), and a Playwright test that makes the real gesture and reads that text. It reruns on every
  Syncfusion upgrade, so a vendor that changes a shape fails the upgrade before an app meets it. The probe's own
  listener (`spec/probes/ej2-payloads.mjs`) is the spec's oracle, never the rewrite's proof.
- The lead, 2026-11-12, declaring the reference Fusion slice as signatures (M21.N1, M21.N2), the exemplar of the
  other Fusion slices, each name read from EJ2 33.1.47's TypeScript. `FusionComponent` carries `FusionVendor` as a
  property, since `ComponentVendor.Define` throws until module 12's unit builds it and a static field would fail
  every Fusion type that loads. Both lines' `Fields<TItem>(text, value)` takes `Expression<Func<TItem, object?>>`,
  which ALIS009 refuses, so each member it selects is a type parameter of its own, `Fields<TItem, TText, TItemValue>`
  and `Fields<TItem, TText, TItemValue, TGroup>`, still an extension of EJ2's `MultiSelectBuilder`, which `build`
  hands (M21.D1); EJ2's builder carries no item type, so a view names the item's class in the first lambda's
  parameter. The items the view hands and the items `UpdateData` shows are an `IReadOnlyList<TItem>`,
  and `DataSource<TItem>()` a `Property<IReadOnlyList<TItem>>`. The tagging payload's `ItemData<TItem>()` reads the
  app's item, as the cell event.object reads `Read(d => d.Name)`, in place of EJ2's `FieldSettingsModel`. No member
  carries `name:`. No analyzer reads `[Mirrors]` until N17.2's is built, so the build proves these names compile and
  no more. The owner can overrule each.
- The lead, 2026-11-12, landing twelve Fusion slices of the admission-clinical screen as signatures, two forks'
  work, and settling what they read into. The multi-column combo box's helper is written with every type argument,
  `FusionMultiColumnComboBox<TModel, TMember, TValue>`, since C# takes all of a method's type arguments or none and
  its line writes TValue alone. An event whose payload EJ2 types as an object of no shape (a drop-down's focus and
  blur) is the core's `Event`, with no payload declared. A payload member EJ2 marks optional whose line gives no
  nullable type is optional and not nullable (the check box's checked, the radio button's value). A slice keeps
  its line's members and no more: the combo box declares no items property, and the multi-column combo box's value
  and text are text that admits null, as M21.X511 states. A render helper that takes the view's HTML helper is
  split by host (the radio button's, the stepper's, the smart paste button's); the uploader's take the file members
  `MultipartBody.File` takes on each host (M21.X710), and the date range picker's take a list of dates that admits
  null alone, since two overloads cannot differ by an annotation. The uploader's files-changed event and its
  payload are the framework's (M21.D701) and mirror no EJ2 type. A gap, raised for the core: the uploader's input
  is its files, the browser files EJ2's public list of files holds (M21.D701), and `ComponentInput.Of` takes a
  declared `ReadOnly`, while no door reads one from the members of a returned list, so the uploader's `Files`
  throws until module 7's unit designs that door. A promise's "FusionRadioButtons" is the plural of the radio
  button, no door. The owner can overrule each.
- The lead, 2026-11-12, landing twenty Fusion slices of the record-contacts and handover screens as signatures,
  three forks' work, and settling what they read into. A data class a slice hands EJ2 or reads from a payload (a
  split button's or a drop-down button's item, a Kanban column, an in-place editor's action data) names each member
  by `JsonPropertyName` with EJ2's name (X17.48), and a member EJ2 marks optional admits null; a Kanban column's key
  is required, typed by the cards' key (M21.X303). An enum a slice hands EJ2 (the text box's icon place, the
  button's icon position, the Kanban's dialog action) carries a string enum converter and each member's EJ2 name
  by `JsonStringEnumMemberName`, which an app's own enum converter honors too (M21.X602, M21.X301). A method keeps
  the arguments its line or the older lines' door gives: the Kanban's card and dialog methods as the redesign's,
  the accordion's expand with both its arguments; an overload for an argument EJ2 marks optional waits for a
  promise that needs it. A member EJ2's TypeScript does not type and a probe pins (the in-place editor's payload
  names and action data) is declared from the probe. A render helper's element id is `elementId` in every slice,
  where a line writes id; a position in pixels is a double. A slice's component code under the runtime's
  components folder (the mention's) is its unit's. The owner can overrule each.
- The lead, 2026-11-13, landing seventeen Fusion slices of the handover, bed-board and fusion-layout screens as
  signatures, three forks' work read at the source, and settling what they read into. Four forms are the lead's,
  each read at EJ2 33.1.47's source: the scheduler's `DataBound` is the core's `Event`, since EJ2 raises it with
  null (crud.js:59) and a payload read at the first argument would stop its handler; the context menu's open
  payload writes `Top` and `Left` as the menu's does, since EJ2 reads both back for either (menu-base.js:1107,
  :1145); and an enum whose line refuses integer values carries a converter of its own that refuses them, the
  carousel's slide direction and the button's icon position, which wave 9 had landed with the converter that
  takes them. The forms the forks took stand as written: a data class a method returns where its line names a JSON
  name (the chip list's `Indexes`); text where a line names no enum (the scheduler's view, the pivot view's
  display); a payload its line names and reads nothing of as an empty class; the smart text area's options with
  no `Value`, since its helpers start at the member's value (M21.X605); a helper over a member of any type where
  its line names none, as the text area's; a menu item's items as a list that admits null. Raised for U13: the
  pivot view's `DataSourceSettingsModel`, which its line mirrors, is exported by no index of its package. The
  owner can overrule each.
- The lead, 2026-11-13, landing FusionGrid (M21.N23) as signatures from a fork's work read at the source. The forms the
  fork took stood until the generated declaration replaced them on 2026-12-01, `FusionGrid.coverage.tsv` naming each
  door now: a member beyond the line where a renamed door needs one (`GetCurrentViewRecords<TRow>()`,
  `GetRowIndexByPrimaryKey<TKey>`); `Page<TRow>()` holding `FusionGrid.DataResult<TRow>`, EJ2's `DataResult` nested; a
  row's key as the view's `TKey`, since EJ2 takes text or a number; the filter operators of text alone; a payload's
  `Name` optional only where EJ2 marks it, and `Cancel` only where EJ2's type declares it; the edit templates returning
  the text EJ2's builder takes; `where TRow : class`, as EJ2's builder requires. Two doors of the line wait on gaps,
  each named with its use case. The line's grid validation door, From over a validator's rules and Field over a column,
  gives a grid column EJ2's rules from the app's validator (M21.X203 to M21.X205); the core's surface holds no value
  that carries a validator's browser rules, since N16.2's registration is internal, so the door waits on a core door U17
  names with that registration; M20.N1's exemption already covers the dictionary EJ2's column takes. A filter
  predicate's value, `FusionGrid.Predicate`'s, is EJ2's union of text, number, date, boolean and lists, which no type of
  the line names; it waits on its form, U26's. The owner can overrule each.
- The lead, 2026-11-13, writing the Fusion exemplar, the admission-clinical screen's first page: M21.X2's allergy
  FusionMultiSelect over the items its view hands it, in a form whose Save sends the chosen codes. The app references
  Alis.Reactive.Fusion, and a Fusion page takes `tests/Alis.Reactive.Conformance.App/Shared/_FusionLayout.cshtml`, which
  holds what the app's other layout holds: U25 links EJ2's script and theme there, before the framework's, with the
  licence and the fixture's one way to take EJ2's script (`spec/REWRITE.md`, section 2.5); Fusion takes no startup call,
  since AddReactiveFusion leaves (M21.N2). The page answers 500 at the request form block, the first door it meets that
  is not built, and the multi-select's render helper is the next. EJ2 33.1.47's box, read in Chromium by the lead's
  probe, names itself "multiselect" and links no label, so the test finds it as the combobox inside the group the page
  gives the field. The owner can overrule each.
- The lead, 2026-11-13, landing the bed-board screen's fifteen pages from a fork's work read at the source. A template's
  opposite that changes the view's code is a second view
  (`tests/Alis.Reactive.Conformance.App/Care/BedBoard/WardRoomsBedsFirst.cshtml`); a row that lacks a member or holds it
  null is written by the page's endpoint as an anonymous object beside the row's record, since rows handed with the view
  hold every member; a carousel renders with AutoPlay off, so the slide shown waits on no time. A context menu renders with its animation off
  (its effect None), since EJ2 33.1.47's menu takes focus only when its opening animation ends, so a key pressed on
  the open menu waits on no time (the lead, 2026-11-17, from batch 4's red leg). The drop-down tree, the pivot, the
  Kanban board, the schedule and a multi-column combo box's columns name each field through their slice's door,
  `FusionDropDownTreeFields`, `FusionPivotViewFields`, `FusionKanbanFields`, `FusionScheduleFields` and
  `FusionMultiColumnComboBoxColumns`, each `Of<TItem>().Field(..)` as `FusionGridColumns` names a grid column's: each
  render helper writes the nodes, rows, cards or events a view hands EJ2 by the plan's writer after the view's build
  (M21.D1) and names each field the door returned as that writer names the member, so a renamed member, or one that
  carries [JsonPropertyName], reaches EJ2's fields with no string, where `nameof` named what EJ2's own writer writes,
  each member's C# name, which holds under Newtonsoft's process-wide defaults alone (M21.X3) (the lead, 2026-11-17,
  from U26's batch 5a; the owner, 2026-11-17, M21.X1050 to M21.X1057). M21.X201's three exports read
  Exporting while the export runs, which a test reads only while the export
  is held, and their placement names the seed alone: they wait on the harness's remaining verbs, the clock read against
  EJ2's export first. X15.5 waits on the pascalCase host. The owner can overrule each.
- The lead, 2026-11-13, landing the record-contacts screen's seventeen pages from a fork's work read at the source.
  The mention attaches to the note box a view gives it, a text area with its label, by EJ2's target, since a mention
  binds no member; a promise's opposite that the view's options change is a model member the builder reads, served at a
  second address; a test reads EJ2 33.1.47's rating as the slider it names itself, by its value, a list box's chosen
  item by EJ2's state class on the visible option, and a closed accordion panel by its hidden text. The fork's probe
  found no slider role on EJ2's slider rendered over an input, so U26 renders FusionSlider's host as the element EJ2
  gives that role. M21.X205's two rules wait on the grid's validation door, as the FusionGrid line says. The owner can
  overrule each.
- The lead, 2026-11-13, landing fourteen of the admission-clinical screen's pages from a fork's work read at the
  source. A drop-down list's choice in the opposite case is a key pressed on the closed list (X507), since EJ2 33.1.47
  drops an option clicked while the list opens; a multi-column combo box opens by Alt+ArrowDown on its combobox (X512),
  since its popup icon has no role or name, and its row is clicked by its grid cell; a radio button is clicked by its
  label, which takes the click meant for its input (X1022). The multi-column combo box names its columns through EJ2's
  own column objects by the members' JSON names, since M21.N31 declares no typed columns as FusionGrid declares its; a
  typed door for them is a gap the lead raises, as the drop-down tree's fields are. The uploader's test reads the first
  POST around the choice and Save (X1014), since a font or an image the page loads in that window is a GET and the
  uploader's send is a POST. The check box's test reads its role's checked state, which the input the view renders holds
  before EJ2 starts; U25's planted defect decides whether that state catches a box rendered with no starting value, and
  where it does not, the test reads the state class EJ2 sets on the box it shows. M21.X3 and M21.X505 are the lead's
  next piece; X803's first promise waits on the antiforgery startup call and the clipboard, its second on the net48
  host, and X804 on the clipboard, for which the harness grants no permission. The owner can overrule each.
- The lead, 2026-11-13, writing M21.X3's and M21.X505's pages. X505's gesture reads "Open the language box's popup.",
  as X512's reads, since EJ2 33.1.47 renders the combo box's popup button with no role or name; the box opens by
  Alt+ArrowDown on its combobox, and the opposite case chooses Punjabi by two presses of the down arrow on the closed
  box, since an option clicked while the list opens was dropped in three of three rounds of the lead's probe in
  Chromium, and the two presses chose it in three of three. Fusion takes no startup call (M21.N2), so its render helpers
  are the Fusion code that runs in an app's process: X3's page renders a Fusion text box before its preview, so a render
  that set Newtonsoft's process-wide settings shows in the app's own call. Its opposite case is a second address whose
  endpoint writes under the app's own camel-case settings; the app takes Newtonsoft.Json as Syncfusion's package brings
  it, with no reference of its own. X803's first promise and X804 wait on the clipboard, and X803's second on the net48
  host. The owner can overrule each.
- The lead, 2026-11-13, writing three of the fusion-refusals screen's pages. A Fusion refusal page sits in
  `tests/Alis.Reactive.Conformance.App/Refusals/` under its module's folder, on the Fusion layout, at an address of
  RefusalPages under the refusal area, so the sweep of the app's pages reads it as refused by design, and its test sits
  as a Fusion slice's or a template screen's does. M21.X805's heading is its X line's quoted message, whole, which ends
  with no full stop; the page of its rendering twin gives the button the text Smart Paste. A template's rendering twin
  is a second view, as the bed-board screen's are. M21.X203's three wait on the grid's validation door, as M21.X205's
  do. The owner can overrule each.
- The lead, 2026-11-13, landing the handover screen's thirteen pages from a fork's work read at the source. The
  numeric text box takes its format through the build callback M21.N32 declares (X1019). A list view's starting
  selection is a step the page runs when its document is ready, since EJ2 33.1.47's list view takes no selected item
  at start, and the opposite case of an unselection reads its outcome after the status that shows the handler returned
  (X509). The AI assist view's send button is the one button of its footer toolbar, which EJ2 names
  "assist-footer-toolbar" and renders with no name (X901). The drop-down button's items are the slice's own
  `FusionDropDownButton.ItemModel` (X1012). The Kanban names its key field, its columns' keys and its cards' header
  field through EJ2's own builder by the members' JSON names (X1017); a typed door for them is a gap the lead raises,
  as the multi-column combo box's columns are. The OTP input renders its boxes on a div, which U26's helper renders,
  since EJ2 33.1.47 renders none on an input (X612), and the time picker's value reads EJ2's default en-US format
  (X1031). The owner can overrule each.
- The owner, 2026-11-17, answering the lead's ask on FusionUploader's FilesChanged, raised by the slice's code
  through EJ2's trigger, which ej2-base 33.1.47 marks private (base.d.ts:98), verbatim: "yes, but let it be known
  somewhere explicigt, i will revist later on why u could not find the actual event that achieve the task, their
  file upload is quite modern". Read by the lead: the one private member a slice's code calls, held by M21.X1014's,
  M21.X1039's and M21.X1040's tests at the pinned version, and open for the owner's revisit. What the lead read in
  ej2-inputs' uploader.js: no public event fires once the list holds a chosen file; fileListRendering fires in
  internalCreateFileList (:1402) before filesData takes the file (:1407), change only after a server upload or
  removal (:1130, :2249), actionComplete only once every file's upload completes (:2306-2313), and selected,
  removing and clearing before the list changes (D701); a listener EJ2's public addEventListener holds is notified
  by trigger alone.
- The owner, 2026-11-17 (verbatim in `spec/NOTES.md`): "Rewrite must apply wherever it applies. That's the point of
  rewrite, that things become easier to maintain." Read by the lead: one pattern wherever it applies, in two pieces.
  (1) Each slice that takes an item's member names takes them through a typed door, each member named as the plan's
  writer names it, as FusionDropDownList's Fields names its text and value: FusionDropDownTree's fields,
  FusionPivotView's rows and values, FusionKanban's key and card fields, FusionSchedule's event fields and a
  FusionMultiColumnComboBox column's field, so a member that carries [JsonPropertyName] reaches EJ2 as the plan writes
  it, with no string in the view. (2) A template condition reads a view's value, or a literal, by D6.7's reader in the
  core, reached through ReactivePlan's public surface beside JsonPath and Json, and writes it as the plan writes the
  item's member it is compared with: an enum its number, or its name when its type or the member carries a string
  converter, and an ordering against a value written as text is refused as a list's lambda refuses one; Fusion holds
  no reflection and no compiled expression of its own, and the owner's list in WhenTheCoreIsCompiled does not change.
