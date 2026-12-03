# Decisions: Inputs and ids

Module 7 of `spec/CLAUDE.md`, which names every decisions file. A new entry is written at the top. Each entry dated
2026-12-02 or before stands word for word as `spec/CLAUDE.md` held it at 261fe87bc, in the order it had there; where
one says "above", "below", "here", "this file" or "this section", it means that file as it stood then.

- The owner, 2026-11-06: the framework controls every input's id. Without it the browser starts guessing,
  validation does not find its inputs, and views of different partials that share an id conflict; the
  declaring-class id is that decision.
- The lead, 2026-11-13, declaring N13.1, a container's typed read of a member as it sends it, designed by a Fable
  agent at xhigh and decided from its answer read at the source. No line and no compiled sentence wrote its form, so
  by G13 it is the owner's, and U3 declares the lead's proposal as a signature: `container.Read(m => m.Member)`, a
  member of `RequestContainer<TModel>`, the handle a block's `Container` holds and
  `pipeline.Container<TModel>(containerId)` returns, named `Read` as `PageUrl<TPage>.Read`, a payload's `Read` and a
  method result's are. It is no second door beside `pipeline.Input(m => m.Member)`, which reaches the input by its id
  and reads its component's members in their own types (D13.3, D7.2). D7.7 now puts the read in the live form, since
  the input that holds the value wrote it, as conversions.md's key for it already says. A page that reads a number a
  person types renders the field in a container block, X8.4's pain assessment the first; eight more pages wait on it,
  five of the record screen's, X7.11's two and X1.4. X7.7's first promise read none for a cleared int field, where
  D3.6 reads the member's start, so its opposite reads 0. The cost of another form: one line in each view that reads a
  typed member. The owner approved it, 2026-11-26.
- The lead, 2026-11-13, on the owner's "make the decision that give quality, and TLA+ covers it and roll with it"
  (verbatim in `spec/NOTES.md`): N13.1's read is what the endpoint binds from what its container sends, read in its
  step (D13.3). One input reads its value, a blank or unconverted one the member's start (D3.6); a member no input
  inside the container binds reads its start (D4.2); two inputs under the name, or a container the page lacks, stop
  it, as they stop the container's request (D13.4, D9.15). `ContainerRead.tla`, module 7's, checks it over slot loads,
  unloads and typing between reads: six invariants, each killed by a mutant (main's page-wide read by name, the read
  Q13's evidence cites that takes the last matching input, a body that leaves with two inputs under one name, a blank
  read as nothing as X7.7's first opposite had it, a read that keeps the inputs it first found, a missing member read
  as nothing), and four witnesses. A spec's mutant fails its own invariant wherever it fails any, read by running the
  mutant under the invariant that every other holds or its own fails, since TLC's workers find states in no fixed
  order and the tlc check reads the first invariant violated (the lead's mistake, 2026-11-13). X8.4's and X7.7's pages
  test ReadIsWhatTheEndpointBinds and X13.2's OneValueOnEveryHost; X13.6 and X13.10 test ReadStopsWhenItsSendStops, a
  slot's second input under the name and a container the page lacks, X13.7 AnUnsentMemberReadsWhatTheEndpointBinds,
  X13.8 ReadSeesTheSlotThatJoinedOrLeftBeforeIt and X13.9 ReadFindsWhatItsContainerSends, each test red. The owner can
  overrule it.
- The lead, 2026-11-13, landing the eight pages that read a typed value through its container (N13.1), a fork's work
  read at the source, and settling what it read into. X8.14's promise names the check endpoint the doctor's
  SettleCheck() awaits and the answer the harness seeds it, so the world holds it at the settle gate, answering yes
  where no seed does, and native.json's Settle behavior names it beside the record endpoint SettleRecord() awaits.
  X7.7's second promise read a cleared target after a check that had shown Within target, an outcome a handler that
  stopped would also leave, so its cleared case opens a fresh record, whose badge starts empty, and its opposite, a
  target of 400, reads Over target there. X7.11's second promise names no test for its `Choose`, so the page's is a
  check box, Seen at the bedside, read by the container's `Read`. X8.13's page writes which button's branch ran, so
  the calls are read after the handler returned. The owner can overrule each.
- The lead, 2026-11-15, writing N13.1's plan form, which no line and no compiled sentence wrote, from two consults of
  Codex read at the source, the second an adversarial reading under which `ContainerRead.tla`'s six invariants hold: a
  container read is a `data` read over `alis.model`'s `sent`, called with the container's id and the key of its model,
  which returns the body the container sends, built in the read's step (D13.3, D14.8, schema.md). Its steps are the
  member's by wire name, each absence as D4.2 writes it, in the live form (D7.7); a list position between them is a
  `get` of the item with `optional`, so an item the body lacks reads nothing, and a dictionary entry is a data step of
  its key, which reads nothing when the body lacks it, since a new instance's dictionary holds no entry. `Live.body`
  and a request's `Inputs(container)` read the same method, so a container's send has one reader. No node kind and
  no field is added. The owner can overrule it.
- The lead, 2026-11-15, before U16's third piece, deciding two forms the lines left apart: a blank input's literal
  is written in the live form, since an input's value is (D7.7) and the two meet in one `coalesce`; written in the
  app's form, a cleared number read "0" as text under an app's number handling while a typed one sent a number. A
  number shape's blank is a JSON number, which System.Text.Json reads under every number handling (D3.6). And R14.6's
  error names each plan by its id and its place, the page or its slot, since a plan carries no view outside a trace
  (D20.7) and a slot's partial of the page's model shares the page plan's id (X14.7). The owner can overrule each.
- The lead, 2026-11-16, U23's gap G1: a render helper learns whether its member binds a list from the input field's
  `BindsAList`, read from the shape the core's one finder gives the input, so NativeCheckList renders a list
  member as boxes the browser submits under one name; a test of the member's C# type in the helper would send a
  flags enum by the boxes. The shape is the live form's writing of the member's type, so a converter the member
  names, which D7.7 keeps in the live form, does not reach it; no page binds such a member, and the first that does
  decides it. The owner can overrule it.
- The owner, 2026-11-17, answering the lead's ask on a container's read of a member the app's JSON options leave
  out, verbatim: "2-yes, if its ignored ofcourse. it can not be in plan." Read by the lead: such a read stays
  refused where the view renders, and validation reads such a member from the field the form posts under its C#
  name, never its value from the plan.
- The owner, 2026-11-17, answering the lead's ask B (an input bound to a whole object, a list of objects or a
  dictionary), verbatim: "B - approved but note down improvement to be made." Read by the lead: such an input is
  refused where its field renders, naming the doors that carry it (an input per member, `Html.PartialFor(m => m.Member)`,
  or `Set` from the component in a JSON body); InputShapes.Of's last arm refuses, after the uploader's file arm lands.
  The improvement to be made, after 1.0, from the investigation of 2026-11-17 (complex/reply.md, part C): an input whose
  value is an object, a list of objects or a dictionary, sent in a query or form data as MVC binds it
  (`Location.Lat=..`, `Items[0].Name=..`, `Doses[morning]=..`). Five pieces: a wire form in the grammar for an object's
  fields (JSON name, C# name, form; a list's item and a dictionary's value as one); the C# writer naming each field's C#
  name on both hosts (a second use of the type-information read on the owner's list, WrittenMember.cs); the runtime's
  fields with D9.10's rows nested; Validation showing a failure under the input's path at that input and re-checking it
  live; probes and browser tests on both hosts (a dictionary of objects, a key holding a dot or a bracket, empty list and
  dictionary, MVC 5's short form, number, enum and Guid keys). Its trigger: an app that brings such a component.
- The owner, 2026-11-24 (verbatim in `spec/NOTES.md`), to the design of an input's binding in the plan, put as one
  family with its model run under TLC: "yes to both - please re-orient on quality to make this change, quality can
  not be lowered". The two decisions: `sent`, the bug fix, in which `InputBinding` carries the form its input is
  sent in and the request's table of forms leaves; and the split of its `value` into `converted` and `blank`. They
  land smallest first, each to the full bar: the check of a text or file body, which D16.5 states and no decision
  needs (X16.46); the writer's move, with `as` writing its own kind and the plan's bytes unchanged; the split; then
  `sent`.
- Chosen within the owner's yes, 2026-11-24, building `sent` from its consult's read: a start the field's form cannot
  write, an enum's that no value names or a date's, is left out while the input holds it, by the binding's
  `whenBlank`, since an empty field binds a nullable member null where the approved meaning binds the start; an enum
  input's rows are what its component's value holds (text: the C# name, the number as text and the live form's text;
  the enum: its live form), matched exactly as every enum shape is, so another casing of a C# name, which both hosts
  bind, reads the start; a list input whose item reads nothing where the item admits none stops the container's read
  with its send (`ContainerRead.tla`, ItemNothingStopsTheSendAlone). The owner can overrule each.
