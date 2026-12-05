# Decisions: Requests and responses

Module 6 of `spec/CLAUDE.md`, which names every decisions file. A new entry is written at the top. Each entry dated
2026-12-02 or before stands word for word as `spec/CLAUDE.md` held it at 261fe87bc, in the order it had there; where
one says "above", "below", "here", "this file" or "this section", it means that file as it stood then.

- The owner, 2026-11-05: the HTTP module is requests and responses. What comes back from the server belongs
  to it: the status, the body, how the browser decodes it, and the error body each host sends.
- The owner, 2026-11-06: the request lifecycle keeps every feature and has a condensed default shape that
  covers most requests; a developer overrides any part. `.cshtml` MVC views made parameters and conditions
  complicated, and a more condensed typed syntax that loses no feature is welcome (step 7, gate 2).
- The owner, 2026-11-06: a request runs in any event or callback; conditions work uniformly in every block
  of a request.
- Chosen within the owner's yes, 2026-11-08, 17c(a3-i): a request's member lambda in `Query` and `Set` names the key it
  sends and is never run, so CS8602 past a holder that holds null is suppressed there (ALIS036, N9.5) and a view writes
  `r => r.Handover.Round` with no `!`. The owner can overrule it.
- The owner, 2026-11-07, on sending an object in a query: "instead of making it complex ... burden is on the dev to know what
  query string name is and what type of value", then "I am fine for lambda, but you have to evaluate the value it is
  bring". A request sends each field the view names, typed by its member lambda (`r => r.Handover.Round`), keyed by the
  lambda's C# path; no generator, table or reflection serves requests. The validator generator and its startup call
  stay. D9.19 and D9.20 are rewritten once the owner has seen the complete example.
- The owner, 2026-11-07: "we really do not want take control mvc binding - must have solid reasons to do it". The framework
  writes the keys and values MVC's own binder reads, pinned by probes on both hosts, and adds no value provider, binder
  or model of the binder without a reason the owner accepts.
- The owner, 2026-11-07: a request is the HTTP message, and the core holds its parts: the method, the path, the query,
  the headers and a body with its media type, JSON and multipart form data (a form that uploads files among them);
  the response's status and its body as JSON, text or HTML. The methods are GET, HEAD, OPTIONS, POST, PUT and DELETE (OPTIONS by the owner's "OPTIONS support is
  required as well"). PATCH is
  not a method of 1.0, by the owner's leave: its two body standards (RFC 7396, RFC 6902) carry their own media types
  and give a member left out and a member sent as null different meanings, which D9.10's table does not state. Every
  part takes every source (Q7), and every response body is a source for the modules after it: the page's query read
  in a condition inside an event, a chained request's URL from the first response or the page's query. `Set` and the
  other condensed doors write the plan the full form writes, so they add no plan shape; a door the view calls with only
  its own type argument is an instance member, since an extension of a generic receiver binds that call in neither the
  classic form nor a C# 14 block (N10.7).
- The owner, 2026-11-08: a page holds many forms or none, and a request works without a form on the full form's
  parts; no door, default or check assumes one form per page or a form behind every request.
- The lead, 2026-11-12, on the C# form of a view's request container, which D14.8 states as a block and N14.3 sent to
  gate 2. No line writes it, and no sentence of `spec/api`, of a module's features, of the POC or of the redesign
  compiles it: the handles are parameters in `spec/api`, and the POC's nine forms are MVC's own BeginForm helper, none
  sent by a pipeline. By G13 the form is the owner's before the unit that builds it. Seven bench cells and every care
  screen's form are views U3 writes, so U3 declares the lead's proposal as signatures and puts it to the owner in the
  handoff: `Html.BeginRequestContainer(plan, containerId)`, a door of `RenderingAndDelivery` on each host, returning a
  block a view ends by `using`, as it ends MVC's own BeginForm helper: `RequestContainerBlock<TModel>`, whose
  `Container` is the `RequestContainer<TModel>`. A pipeline that sends the container is written inside the block, and
  another view reaches the container by `pipeline.Container<TModel>(containerId)`. The live check a block names (D16.15)
  is declared with the first view that names one. The cost of another form: one line of each view that holds a
  container. The owner, 2026-11-25, decided it: container, never form.
- The owner, 2026-11-17, answering the lead's two asks on request shapes, verbatim: "i will go with your calls."
  Read by the lead: a JSON list position set from a value the body leaves out when it reads nothing is refused
  where the view renders, as a gap before a set position is (D9.7), since the endpoint would bind an item the
  request never set; the cure, a literal or the list sent whole. A reply's read of a member the request sent in its
  JSON body is refused where the view renders with its cure, its source or the path, query or form data: neither
  main's ResponseBuilder nor the redesign's has a door that reads a sent member back, so no feature is lost, and
  the plan keeps no sent body (no grammar change).
