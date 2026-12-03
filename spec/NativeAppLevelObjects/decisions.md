# Decisions: Native app-level objects

Module 25 of `spec/CLAUDE.md`, which names every decisions file. A new entry is written at the top. Each entry dated
2026-12-02 or before stands word for word as `spec/CLAUDE.md` held it at 261fe87bc, in the order it had there; where
one says "above", "below", "here", "this file" or "this section", it means that file as it stood then.

- The owner, 2026-11-08: row actions serve any grid-like component, never one vendor's. An action is declared once,
  outside its rows, as one request in the condensed form with a payload of any type, and each row renders it with its
  own values; declared once is no license for a weaker design (types, one request module, every module, no guessing).
- Chosen within the owner's yes, 2026-11-08: a row action is one handler per action and one entry per rendered
  control, and the entry holds only the row members the action's block reads; a button takes any block and a link a
  block whose one request is a GET, its href; the handler's policy spans the action's rows, and a link reads nothing
  another script did with the click (D17.15). Both lines write a whole plan per link. The owner can overrule it.
- The lead, 2026-11-12, declaring M25.N6, the core door module 25's pages and the bench's confirm cell wait on:
  `IAppLevelComponent` with `DefaultId`, an instance member (M25.D6), in `Vendors`, placed by P4;
  `pipeline.Component<TComponent>()` beside the reach by id; and `plan.Component<TComponent>()`, which returns a
  `ReactiveComponent<TComponent, TModel>`, a handler type beside the plugin's, since the line names none and an
  app-level object's element is the layout's, so the view writes no markup for it. Each constrains its declaration
  to a component that is an app-level object. U22 builds both from M25.D6 with module tests of the plans they write,
  and their browser tests land in U24 with the objects they reach (the lead, 2026-11-16). The owner can overrule it.
- The lead, 2026-11-13, after the owner asked where the TLA+ work shows (verbatim in `spec/NOTES.md`): a confirm's
  own asks are an ordering no spec held, so `ConfirmAsks.tla`, module 25's, checks them before NativeConfirm is
  declared. Two runs ask, each ask waits its turn, a person answers the open one, a run's end aborts its ask while
  it waits or is open, and the confirm unmounts: six invariants, each killed by its mutant, and four witnesses
  (M25.D4, M23.D3). The run's side, a signal that aborts when its run ends and nothing that runs after it, stays
  `Run.tla`'s and `Lanes.tla`'s, which M25.F4 names; N17.5's `AbortSignal()` hands that signal. Both confirms'
  features name the six invariants. An abort while an ask waits and an unmount with asks left have no promise
  yet; their promises are written with module 25's pages. The owner can overrule it.
- The lead, 2026-11-13, declaring module 25's and module 23's app-level slices as signatures. The drawer's
  `BeforeCloseArgs` stays flat, `ClosedBy` and `Cancel` as M25.N1 names them, so M25.D1 now has the drawer code
  raise "beforeClose" as an event whose own members are the payload: a listener reads its payload at its first
  argument (D17.4), where a `CustomEvent` puts both under `detail`, one more member each handler names. The
  loader's, toast's and reconnect offer's contracts are declared by U24, which builds what calls them, since no
  view reaches them (D10.21); U3 declares their render helpers, the reconnect offer's on net10 alone. The drawer
  and both confirms carry no `Mirrors` yet: their members are written by the framework's own code, which U24 and
  U27 write, so they mirror no vendor's types until then; FusionToast mirrors EJ2's Toast. A row control's
  attribute doors are N18.4's, whose forms go to gate 2, so only its `CssClass` is declared. The two confirms'
  `Ask` rest on `ConfirmAsks.tla`'s six invariants with `Run.tla`'s and `Lanes.tla`'s. The owner can overrule each.
- The lead, 2026-11-13, writing the shell screen's seven pages module 25's slices unblock (M25.X1, M25.X2, X17.6,
  X17.7, M25.X5, M25.X6 and M25.X7). The shell's layout renders the confirm as M25.F4's promises write it, titled
  Please confirm with Yes and No, and X11.2's test reads that title. A page's stylesheet is a style element in the
  layout's Styles section; M25.X1's two pages give the drawer a transform its visible class undoes, one with no
  transition and one with a 50 ms transform transition, since a transition runs only where the transform changes.
  A click behind the open confirm takes Playwright's force option, since the actionability check waits on a button
  the backdrop covers, where a person's click lands on the backdrop. M25.X6's question is the text box's value read
  through OrNull, since the confirm's Ask takes a nullable text. An element a promise does not name is the page's
  own: the decision line M25.X6's and M25.X7's pages show, and the note the drawer's partial shows.
  Five shell promises wait: X17.8 on a handler's policy (N11.1), M25.X3 on the busy indicator's startup call, and
  X17.9, M25.X8 and M25.X9 on the startup call of the request defaults. The owner can overrule each.
- The lead, 2026-11-13, writing M25.X12, the browser promise of `ConfirmAsks.tla`'s NothingWaitsForAnEndedRun: a
  family partial whose two handlers of one click ask, the second waiting behind the first, and a refresh of its slot
  held at the answer gate, whose release ends both runs (D12.4), so no dialog shows. Both asks are one plan's, since
  D11.5 orders the two handlers of one event in the plan's order.
  D11.8's await bullet is amended: it listed the older lines' Confirm as an await no abort reaches, where
  NativeConfirm's ask takes the block's signal (N17.5) and answers false on an abort (M25.D4). UnmountAnswersEveryAsk
  has no browser promise, since the page's confirm never unmounts while the page lives (D12.1, D13.1); that is the
  owner's to decide, with the lead's recommendation that TLC hold it. The owner can overrule each.
- The lead, 2026-11-16, on Rows' members, decision (2) of the line above, from a Fable designer's design read at the
  source; N17.12 and D17.15 state them. The core writes an action's whole handler, one call of the helper's plugin
  with the entries and one listen on what it returns, and the helper names three members by lambda, so no helper
  writes another step there or leaves the listen out. `RowEntry` keeps D17.15's word. A link's address writes the
  closed set of forms D17.15 names, since a date, an instant and a fraction need what the row alone does not hold. The
  busy target of a component a payload holds is U18's, so U24 changes no line of the core.
- The owner, 2026-11-17, answering the lead's ask 4 (X17.38), verbatim: "4- yes approved". Read by the lead: a class,
  Append or Hidden write on a row action's control marks that control as an element, so the write works and only that
  row's control shows busy while its request runs (D17.15, D10.21); a grammar change, the owner's; built after U26's
  landings, with X17.38's test red first and failing on its planted defect.
