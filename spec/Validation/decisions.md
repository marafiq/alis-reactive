# Decisions: Validation

Module 8 of `spec/CLAUDE.md`, which names every decisions file. A new entry is written at the top. Each entry dated
2026-12-02 or before stands word for word as `spec/CLAUDE.md` held it at 261fe87bc, in the order it had there; where
one says "above", "below", "here", "this file" or "this section", it means that file as it stood then.

- The owner, 2026-11-26 (verbatim in `spec/NOTES.md`), closing the flags enum: an enum is flags to the framework when
  its own `[Flags]` marks it, on both hosts, and the startup names none. The core reads the mark once, in TypeKnowledge,
  a read on D18.1's list (N16.4); the startup door that named a flags enum leaves both hosts' surface, with its
  registry; ALIS038 keeps its two value rules where the build sees such an enum used, an `IsInEnum` over it and a
  request member that sends it (N16.5, X16.23 to X16.26). It reverses gate 1's P2 of 2026-11-09.
- The owner, 2026-11-26 (verbatim in `spec/NOTES.md`), on the forms gate 2's G13 left to the owner: yes to
  `container.Read(m => m.Member)` (N13.1), the endpoint's check `EndpointChecks`' `Validate` returning its result, which
  the action answers through `ToErrorResponse` (N16.1), `AbortSignal()` among a declaration's arguments, which only a
  component's author writes (N17.5), and `Validate<TValidator>(ruleSet)` on a request (D16.2). A handler's policy
  (N11.1) stands as built: a door with no policy runs overlap, so a view names `HandlerPolicy` only to replace or skip.
  A flags enum is the flags unit's (N16.4), decided the same day.
- The owner, 2026-11-25 (verbatim in `spec/NOTES.md`), choice C of the form-data boundary: a member a request sends
  outside its body is checked where MVC's binder reads it, on MVC 5 the body, then the path, then the query; on net10
  a body that binds members is read alone, and a text, a file or no body binds no member, so the check reads the
  members the path and the query send as form data and every other at its start (D16.5, X16.46). No query member is
  carried in the body too: on net10 a query member beside a body that binds members is read at its start, the quirk
  D16.5 and the `Query` doors' XML doc state.
- The owner, 2026-11-25 (verbatim in `spec/NOTES.md`), yes to lines 2 to 5 of ValidationForms' section 10, each in a
  container's terms. `pipeline.Validate(container, ruleSet)` checks a container with no request under the rule set it
  names (N16.3, X16.48). A check under a rule set its validator runs no rule under, a child validator's rules among
  them, is refused where the view renders and where the endpoint checks, and a check under the default set never is
  (D16.2, X16.49, X16.50). F7, a live check that names its rule set, builds nothing until a view shows a blur whose
  message differs by rule set; its form then is a closed choice the block door takes, LiveCheck.Under with the rule
  set or LiveCheck.None, written into the container's live field, with no PublicAPI line before that view. The core
  adds no door for a grid: the grid's own unit decides between M21.F23's adapter and the owner's words of 2026-11-20
  ("adapter is not default choice"), and the one thing it can ask of the core, a check over a value a source hands, is
  named in section 8 of that design. Line 1: a container under a field prefix is its view's model, which sends, reads
  and checks the inputs inside it under the names past the prefix, and an input inside it that the prefix does not open
  stops it (D14.8, X16.51 to X16.56).
- The owner, 2026-11-20, correcting the browser validation proposal: preserve existing use cases and establish the one shared operation before proposing a new overload. Each additional form needs a concrete case and a shown difference in meaning. The plan states what the browser reads and runs.
- The owner, 2026-11-06: validation that agrees on the server and in the browser is a must, and much time was
  lost on it. The module uses no reflection, has one uniform syntax, and supports conditional and complex
  validation on both sides.
- The owner, 2026-11-06: bad patterns start small and spiral, so each mechanism stays limited to its exact use
  case. Browser and server validation work from one fact, a rule written once and never twice.
- The owner, 2026-11-07, on the generators: "I think for validators it does make sense. Compile time JSOn i would defer
  it". A generator writes the app's validator list in the validation unit, replacing `Add<TValidator>()` per validator
  (D16's gate 1 exception); compile-time plan JSON is deferred, so 17b-ii measures no render-cost baseline for it.
  On `Set`: "Ok if Set is better than keep it. I will work with u on one example when ready"; the name stays until then.
- Chosen within the owner's yes, 2026-11-09, by precedent ("well solve 17c like you solve similar problems, it do not
  need me to give you decision"): D9.13's rows are written through HeldForm from the enum's values, never from a
  generated table, and the reads that list the values are D18.1's, granted at gate 1 (C37); a source's combination of
  an enum `[Flags]` does not mark stops; a JSON body's enum is the form its endpoint binds. The owner can
  overrule each. Chosen within the owner's yes, 2026-11-09, gate 1's P2, and reversed by the owner, 2026-11-26 (verbatim
  in `spec/NOTES.md`), which the standing decision above holds: an enum is flags to the framework when its own `[Flags]`
  marks it, which the core reads once (N16.4), and no startup call names it; a source's value of it is split as
  `Enum.ToString` splits it and sent as that text, and `IsInEnum` over it is FluentValidation's flags meaning on both
  sides; ALIS038 holds such an enum, where an `IsInEnum` reads it or a request member sends it, to values from 0 to
  2^53 - 1 that are disjoint or nested (D9.13, D16.10, N16.5).
- The lead, 2026-11-12, landing the validator grammar Q16's Doors keep as signatures of `Alis.Reactive/Validation`,
  a fork's work read at the source, each door throwing until U17, with `AddReactiveFluentValidation` in
  `RenderingAndDelivery` by P3. The redesign's source at 65fdf118d is the evidence of each signature, and where
  its docs and a line of Q16 differ the docs follow the line (`Matches`, `IsInEnum`, `PrecisionScale`). Four
  readings, each the owner's to overrule. The kept list's check `Add` names no door of either line's public
  surface, so nothing is declared for it. `Matches` over a `Regex` is not declared, since the core bans the type
  and the pattern's text carries it (D16.11). `RuleLevelCascadeMode`, a door of the redesign the inventory
  holds and the list does not name, is declared, so no door is lost; `ValidationFailure`'s `ToString` waits for
  U17, since a text that throws serves no reader. The untyped `ReactiveValidator` keeps a constructor no app
  reaches, as both older lines have it, so RS0022 is suppressed on the typed validator's constructor with its
  reason: the first suppression in the rewrite's shipped code, which the owner approves or replaces by an open
  constructor or by no untyped base.
- The lead, 2026-11-12, writing the six validation cells of the bench, read against D16.2, D16.13, D13.6 and G13.
  The forms of a field's message and of a form's summary are MVC's own pattern, as D16.13 writes them (a summary
  that lists the property errors, a message for each field), approved at that by G13; a test reads each in its own
  scope, as the Playwright project's file says, and a page groups each field it checks in a fieldset or a region of
  its own.
  No door names a rule set (D16.2 sends the sentence to gate 2; neither spec/api nor the POC compiles one), so the
  plain rule and the rule under `When` are two validators of one form, each named by the request's
  `Validate<TValidator>()`; whether U17 lets two registered validators of one model stand beside the condensed
  default is U17's question, raised here. The validators are written and not registered, since the startup call
  throws until U17; the form endpoints answer what they bound, since N16.1's door is not declared. The owner can
  overrule each. U17's catalog answered it: a model has one registered validator (D16.2), so the rule under `When`
  checks a model of its own, `StrictConformanceForm`, posted to its own endpoint, and the app registers each
  validator a request names, an endpoint resolves or a promise of the condensed default checks (the lead,
  2026-11-16).
- The lead, 2026-11-12, landing fifteen pages of module 8, two forks' work, and settling what they read into. A page
  shows a 400 by `ShowValidationErrors` in the request's error scope for status 400, as the admission screen's
  addressed move-in does, since the condensed default needs a validator registered at startup. An answer a
  placement has the harness seed is the endpoint's own rule (room 13 is closed), with no seed. X16.7's tabs are two
  exclusive native disclosure panels inside the container, since a tab its slot loads on a click holds no message
  element while closed and no door shows or hides an element (M5.N1); the placement's tab slot waits on that door.
  X16.2's container holds the Phone input alone and the lead's name stands outside it, so both saves send the
  container whose summary the promise reads (D13.6, D16.13). X16.3's validator names the deputy with the
  null-forgiving operator: FluentValidation 12.1.1 warns CS8620 on the promise's sentence over a nullable member
  and runs no child rule on a null one (a scratch probe), so the form is FluentValidation's own. "No message shows"
  reads as no summary item once the answer line shows. The owner can overrule each.
- The lead, 2026-11-13, declaring N16.1, the endpoint's check, designed by a Fable agent at xhigh (N16.1-FABLE.md of
  the handoff folder) and decided from its answer read at the source. No line wrote its form, so by G13 it is the
  owner's, and U3 declares the lead's proposal as a signature: `EndpointChecks` of `Validation`, in a file of each
  host, with `Validate` and `ValidateAsync`, extensions of the action's controller that take the request's model and
  name the request's type and its validator as type arguments, the validator under the request's own constraint. MVC's
  own binder binds the model, as the owner's line of 2026-11-07 keeps it; the door adds the binder's refusals (D16.4,
  D16.7) and checks under the default rule set, since no request door names a rule set yet (D16.2). It returns the
  result, and the action answers a failed one through N10.1, so one door writes D10.8's body. X16.16's endpoint checks
  through it in place of its hand copy of the rule, and X8.3's visitor sign-in stands on it, its test red. Three
  things waited for the owner: the form, approved on 2026-11-26, which checks and leaves the answer to N10.1 where N16.1's line says the door
  answers, so an action that ignores the result saves an unchecked model; how MVC 5's own validation stays out of the
  model state on net48, which no line states, read by an MVC 5 probe before U17 builds that half; and net48's hosts
  for X8.3 or X16.16, since no placed promise runs the net48 half. The bench's validation endpoints answer what they
  bound, which their promises read.
- The lead, 2026-11-13, declaring N16.4's flags enum named at startup and D16.2's rule set a request names, designed
  by a Fable agent at xhigh (N16.4-FABLE.md of the handoff folder) and decided from its answer read at the source. No
  line wrote either form, so by G13 each is the owner's, and U3 declares the lead's proposals as signatures:
  the door `Flags` on `ReactiveFluentValidationBuilder`, the builder `AddReactiveFluentValidation` hands its callback,
  since the registration names each validator and each flags enum once (spec/Validation/module.md); and
  `Validate<TValidator>(ruleSet)` beside each of the twelve request doors' `Validate<TValidator>()`, with N16.1's
  endpoint check taking the same name, a text as the validator's own `RuleSet` takes it. The callback keeps its
  parameter's name; the agent's rename is no door's. Three things wait for the owner: the forms; a named enum's start
  read by a rule in the browser, which under the net10 host's enum names is a text of names that no operator of the
  grammar splits, so C# writes the start as its number or the grammar gains an operator; and the refusal of a rule set
  the validator does not declare, which needs its X line before U17. X16.22's care rota stands on the record screen,
  its test red. It has two models, since a member the body lacks reads the model's start and its opposite case starts
  Rota at Early, each with a validator of two rule sets. Its endpoints echo what they bind, as the Playwright
  project's file reads a check that sends nothing from the answer line: a check on the server would answer the
  browser's message with a 400 of the same words, and the test analyzers leave a page's requests to the harness, which
  reports none, so no page calls the endpoint check's rule-set overload yet. The startup call that names the two enums
  waits for U17, since that door threw until then and would stop the app. The owner's reversal of 2026-11-26 took the
  door out: `[Flags]` marks a flags enum, and the core reads it (N16.4).
- The lead, 2026-11-13, on X16.20's live check and M4.X3's sorted list, designed by a Fable agent at xhigh
  (LIVE-LIST-FABLE.md of the handoff folder) and decided from its answer read at the source. X16.20's page names no
  state of D16.15's live check: its form and the fieldset container inside it are bare blocks, live through the
  validator registered at startup, so the page stands now, red, and the registration waits for U17 as X16.22's does
  (both registered since 2026-11-16; the live check itself waits on its block's door, D16.15).
  The live check a block names is declared with the first view that names one, as the lead's line of 2026-11-12 says;
  the agent's form for it, a closed value of two states, none and a rule set by its name, passed to both block doors,
  is in that file for then. The gap the lead raised on 2026-11-12, a list operation's result that does not fit a
  property declared `List<T>`, is the declaration's: `spec/Reference/native.json` and the reference component declare
  its three array-valued properties `Property<IReadOnlyList<T>>`, as the Fusion slices declare theirs, and every
  sentence over them still builds, so M4.X3's census sort stands, red. Two things wait for the owner: D5.3 gaining
  that a member the API types as an array is declared `IReadOnlyList<T>`, and whether `NativeCheckList.Value`, a
  `Property<string[]>` by its own line, follows.
- The lead, 2026-11-16, deciding the forms of M8.F4 no line wrote, from its builder's reading of MVC and the redesign
  at the source: a binding name's first message shows at its input, as MVC's ValidationMessageFor shows a key's first
  error, and every message in the summary, a list hidden while it holds none; each check clears the messages of the
  inputs it sent before it shows its own, and a check that passes shows no notice. D10.18's structured copy is what a
  vendor or an app's plugin receives; the runtime's own plugins read what the run holds, so the run's record of each
  input it sent keeps the table's entry, which Ownership.tla models by its generation. The owner can overrule it.
- The owner, 2026-11-16, answering the lead's asks, verbatim: "1- Validation overal vision is super clear, so 1 must
  work accordingly. That is the support validation on both side written once on server side with validation module. 2-
  The IP address is lower prirority, land 99% with not supported noted. Goal is to support what browser support since
  literally that is why we are sending to back to server wiht our module. 3- Go with more stable and high quality
  solution with enums,its been discussed many times at this point. 4- sending -- think about user perspective, there
  could be cases when a default needs to send, if amodel is there, send it i would say that will cover any defaults.
  5- one refrelection read is fine. 6- priority is to ship core all modules so its high quality, and stable." Read by
  the lead: (1) the five check operators join the closed list, emailAddress, creditCard, url, precisionScale and
  inFlags, so a rule written once on the server runs in the browser too (U17); (2) Url() takes no shape test: the
  browser checks by the URL Standard's parser and the server by System.Uri, and a text they part on is not supported,
  noted in D16.10; (3) the JSON body's enum node is built (U18); (5) MemberInfo, read in
  TypeKnowledge/WrittenMember.cs to name a payload member as C# writes it, joins the owner's list of type-information
  reads (U20); (6) the core's modules ship first, each high quality and stable, and Fusion's units after them. (4),
  asked again with three use cases, the owner answered, verbatim: "i think it makes sense to not send anything if
  condition is false, server has to handle that correctly, its correct rule." So N10.4 stands as D10.16 and
  Request.tla state it: a part a failed condition guards is left out and the endpoint binds its own default, and each
  sent part gains the schema field its condition needs (U18); a page that must send a value either way writes it with
  Choose. On CascadeMode.Stop in the browser, explained with its example, verbatim: "yes, i am ok with your
  recommondation. nice one": the browser honours Stop, each later check of the rule passing where an earlier one
  failed, written into its fn with no schema change, and X16.34's refusal of a Stop rule's later checks leaves with it
  (U17, its own piece).
