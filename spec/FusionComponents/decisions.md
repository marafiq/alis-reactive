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
- The owner, 2026-11-09: "the synfusion TS is loose ... for event payload, hook up in the code with javascript in
  browser, and see what they are - I would not go after fullest chain of dom calls there but only public props and
  methods or promises", and "focus on stable high quality framework, since depenancy is inverted and component can be
  onbarded, for the featuers where there is low confidence, developers can request it and onboard, but I would love to
  make it automated but with high confidence." A shipped declaration holds a vendor member only with high confidence:
  the vendor's TypeScript declares it public (neither `@private` nor `@hidden`) with a concrete type, or a browser probe
  (`spec/probes/ej2-payloads.mjs`) pins what the browser hands or takes where that TypeScript says `any`, `Object` or a
  loose union. Any other member is refused with its reason, carried by the doors an app onboards it with (M21.N2,
  M12.N1), and the probes rerun on every vendor upgrade.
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
