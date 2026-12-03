# Decisions: Partials and slots

Module 9 of `spec/CLAUDE.md`, which names every decisions file. A new entry is written at the top. Each entry dated
2026-12-02 or before stands word for word as `spec/CLAUDE.md` held it at 261fe87bc, in the order it had there; where
one says "above", "below", "here", "this file" or "this section", it means that file as it stood then.

- The owner, 2026-11-06: MVC partial semantics get special attention. No weakly typed passing (ViewData)
  carries plan state. ResolvePlan and the plan primitives were designed to stop poisoning the HTTP request;
  a design that stores plan state on the request is the easy route, and it is refused.
- The owner, 2026-11-10, choosing G6's default plus a view name (verbatim in `spec/NOTES.md`): MVC's design of its
  views must not fall apart, and a view name beats the boilerplate of a type per view. A door keeps MVC's own design
  of its views working: `Html.PartialFor(m => m.Member)` names the view by the member's type, and a view name, a
  string kind, names it when a type has several.
- The owner, 2026-11-06: MVC partials are a great feature for dynamic UI: a partial loads where a condition
  holds and leaves when it changes (a state whose form needs 10 fields, another whose form needs 20). Each
  partial has its own tight model, and validation rules are written for that model; more models, decoupled,
  and the plan stays tight, never carried on the HTTP request or by weak typing. The request lifecycle with all
  its features and its condensed default form is the game changer.
- The owner, 2026-11-06: a partial is attached to its parent's plan (one model with several associations) or
  independent (loaded where a condition holds, its own thing), and both work. Partials nest: inside a plan a
  view renders another, entirely different view with its own plan and its own children. Main merged plans by
  an algorithm on purpose; the rewrite improves on it from the framework's core.
- The owner, 2026-11-10, after MVC's rendering forms were tried: "I am fine with prefix as long as MVC permitives work",
  and a partial needs to know only whether it is its own plan or attached to another plan. The prefix design stays
  (D14.3): every MVC door that renders a member's view under its prefix attaches it (D16.3); a view rendered with a
  model and no prefix is its own plan, named as MVC names it.
- The owner, 2026-11-12 (verbatim in `spec/NOTES.md`), when the lead asked for the C# form of the plan's block: "there
  were more than 100+ POCs done hows that possible - if its miss, its bug", and of a `using` block, "using will nest
  the whole html". Each of the 266 views of the POC's app that open a plan, and the one of `spec/api`, opens it with
  `Html.ReactivePlan<TModel>()` and writes it with `Html.RenderPlan(plan)` as its last line, its markup flat. D14.7 and N14.2 had replaced that by a block no POC
  built: the miss is the spec's bug, fixed in every line that carried it. The owner chose how a view that forgets
  `RenderPlan` is caught: one analyzer rule, ALIS041 (N18.15), which refuses at build a plan a view opens and never
  renders, landed with the thin path. The lead's line within that choice, the owner's to overrule: the same rule
  refuses a plan rendered twice and a door that takes the plan after it rendered, the two defects the block was
  written for (M9.X1). A design line that no POC and no compiled sentence carries is a bug, raised as one with the
  search that found it, and never a form to invent.
- The owner, 2026-11-18, on README's first example and both fresh apps' home views (verbatim in `spec/NOTES.md`):
  "Dude, why would you use dynamic? The whole point of the framework is tight, and you end up using dynamic. What a
  pity." A plan's model is a class the app wrote, the view's `@model`, never `dynamic` and never `object`: every door
  after `Html.ReactivePlan<TModel>()` is typed by it. `.claude/rules/views.md` states it; the fresh apps' home page
  has a model of its own, Welcome, and README shows it. An analyzer that refuses a plan opened over `dynamic` or
  `object` is the rung that holds it in an app's build, and is the unit that follows.
