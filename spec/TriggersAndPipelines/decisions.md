# Decisions: Triggers and pipelines

Module 1 of `spec/CLAUDE.md`, which names every decisions file. A new entry is written at the top. Each entry dated
2026-12-02 or before stands word for word as `spec/CLAUDE.md` held it at 261fe87bc, in the order it had there; where
one says "above", "below", "here", "this file" or "this section", it means that file as it stood then.

- Chosen within the owner's yes, 2026-11-07, POC 15b-ii: a payload declared as a `Component` is that component, whose
  setter takes a write whenever the step runs, so D11.4's refusals (after an awaited step, and inside a `listen`) do
  not apply to it. The meaning is keyed on the declaration, never on the expression's shape; every other payload is
  refused as before.
- The owner, 2026-11-08: every stage is a pipeline, and each holds several statements of every module: a handler, each
  branch, each route, `WhileLoading`, `Finally`, the block `Chained` runs, each `Parallel` branch and the defaults' blocks.
  Conditions, the page's URL, every reply's status, headers and body, and the request as sent dot-walk in each, and a
  chained request reads every reply and request around it. A step that waits holds what follows it, a route's tail
  included (D11.10, D11.5, `spec/Execution/Run.tla`).
- The lead, 2026-11-12, building the thin path's load trigger within gate 2's G13 and the owner's decision of the
  same day that a design line no POC and no compiled sentence carries is a bug, never a form to invent. Two lines
  were missing. How the plan carries on load: no line stated it and the POC has no on load, so it is as the
  redesign writes it at the State SHA, which `spec/Core/schema.md` is a diff against and changes in nothing here: a
  handler of the event `ready` on the document plugin's object, `$document` (M1.D1 and schema.md state it now, with
  the redesign's lines). The name of the type M1.F1's sentence hands its `trigger`: the sentence fixes the two
  doors, `Html.On` and `DomReady`, and names no type; it is `Trigger<TModel>`, as both lines' pipeline builder is
  `Pipeline<TModel>` in every door `spec/api` compiles. The owner can overrule each.
- The lead, 2026-11-12, declaring the app event family, which `spec/api` compiles no sentence with, from M1.N2 to
  M1.N5 and M1.F2's proposed sentences: `AppEvent.Declare()` and `AppEvent.Declare<TPayload>()`, each with the
  `name:` its line states and no constraint on the payload's class, since no line states one;
  `trigger.CustomEvent`, its payload a `Data<TPayload>` as M1.N3 words it, a class of `Declarations` with `Read`
  (N5.6, D5.2); `pipeline.Dispatch` with a literal or a source; and `Html.Raises`, which returns what a view
  writes inside a tag on each host. `pipeline.Object<T>` (N7.1) waits for the first view that builds a payload
  from sources. A door a module's page names and `spec/api` does not compile is declared the same way, from its
  line and its sentence, with the first view that calls it. The owner can overrule each.
- The lead, 2026-11-12, declaring `pipeline.Object<T>` (N7.1), which `spec/api` compiles no sentence with, from
  its line, D7.4 and M1.F2's proposed sentence, with source.DispatchPayloadMember's view: the door is the
  pipeline's and returns a source of the object; its members are an `ObjectMembers<T>`, a class of
  `ValuesAndSources`, whose `Set` takes a literal or a source and returns the members, the three forms the JSON
  body's `Set` has. Its callback's parameter is the app's word for what it holds. The owner can overrule it.
- The lead, 2026-11-13, declaring N11.1, a handler's policy, designed by a Fable agent at xhigh and decided from its
  answer read at the source. No line and no compiled sentence wrote its form (the POC writes overlap alone), so by G13
  it is the owner's, and U3 declares the lead's proposal as a signature: `HandlerPolicy`, a sealed class of
  `TriggersAndPipelines` with a private constructor and three static values, `Overlap`, `Replace` and `Skip`, as
  `EventListening` is shaped, passed before the pipeline callback in an overload beside each door that starts a
  handler: `trigger.CustomEvent`, `Reactive` on a rendered component, on a plugin and on an app-level object,
  `pipeline.Listen`, Native's button `Reactive` and both row actions. It reads in the promises' order, trigger,
  policy, block; `Lanes.tla` fixes a handler's policy at its start, so no pipeline sentence sets it, where a step
  could write it twice or in a branch not taken; it adds no callback to the locked table. On load takes none: it runs
  once per start of its owner and a slot's reload is a new owner (M1.D1, D12.4), so it writes overlap. `Overlap` stays
  public as the grammar's third value, so a consumer that forwards a policy names the default; its cost is a second
  spelling of a door that names none. A consumer door that starts a handler off the core's doors adds its own overload
  and forwards the policy. X17.8's text joined from a source and a literal is N7.7's, and X11.15,
  X11.21 and X11.22 wait on the defaultHooks host. The form stands (the owner, 2026-11-26): a view names no policy
  unless it replaces or skips.
- The lead, 2026-11-13, landing three pages of a handler's policy, a Fable agent's work at xhigh read at the source,
  and settling what it read into. Each endpoint reaches Lanes.tla's Respond with its own path, as the care actions of
  the residents and admission screens reach theirs; the app's rule gives a gate other than the answer gate its filter
  with the first page that holds it, and seven care actions now reach a gate inline, which one piece moves to a filter
  for each gate. X11.6 and X17.36 take the policy from the page's model at two addresses each; X11.7 takes skip at one
  address. X11.7's count of the posts the endpoint received is its answer, "Saved once" or "Saved twice", since no
  member of the harness reads a count. X17.36's GET is the promise's "/Residents/{residentId}", and a page of links to
  it lets the page sweep open the route. A read after a release names no state the release brings: the late answer of
  X11.6's and X17.36's replace cases lands after the read can pass, since no harness verb reports a released answer
  delivered, so the harness gains that verb before the unit that turns those two green, and their planted defects are
  read then. X11.24 waits on an append to an element's text, which no door writes.
- The lead, 2026-11-14, writing X11.19's page, the record's answered alarm, after a page-writer on the latest Fable
  model at xhigh reported its opposite case unwritable, read at the source. The opposite put an awaited step before
  the second handler's write of the payload's Answer, a write to the payload itself after an await, which D11.4
  refuses and X11.1 holds at build by ALIS032, so no page renders it and no browser test reads it; and it read an
  empty answer line, where native.json's care panel shows the item's name with unanswered when no handler set an
  answer. The opposite is now the second handler left out, a second view at its own address, the panel showing Payload
  text: Kappa and One unanswered, and the defect's words read the same line. The owner can overrule each.
- The owner, 2026-11-14 (verbatim in `spec/NOTES.md`), on the order of an app event's handlers across plans: "I'll
  go with your recommendation". An app event's handlers run in the order they subscribed, as D17.3 orders a
  callback property's listeners: a page's plans in the order the page holds their scripts, a slot's when its load
  starts them, a reloaded slot's after every handler still live, so a slot the server rendered hears before its
  page (D11.5, M1.D2, `Ownership.tla`'s HandlersHearInTheOrderTheySubscribed, killed by LoadRestartsThePage, from
  the orders designer's answer). X12.2's call list is one list again, read in order.
- The lead, 2026-11-14, landing X11.24's page, the bedside bell, from the record page-writer's work and the orders
  designer's answer. Its replace log rests on `Run.tla`'s TheOldFinallyRunsBeforeTheNewRun. Its opposite states the
  overlap's log whole, rang 1 rang 2 finally 1 after 1 finally 2 after 2: the dispatch runs the new run to its
  request inside the old route's step (M1.D2, whose oracle is the DOM's dispatch), and no answer settles while a run
  runs (`Run.tla`'s Settle), so `Run.tla` gains no action for the order. The owner can overrule it.
