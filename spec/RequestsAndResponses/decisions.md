# Decisions: Requests and responses

Module 6 of `spec/CLAUDE.md`, which names every decisions file. A new entry is written at the top. Each entry dated
2026-12-02 or before stands word for word as `spec/CLAUDE.md` held it at 261fe87bc, in the order it had there; where
one says "above", "below", "here", "this file" or "this section", it means that file as it stood then.

- The owner, 2026-11-25 (verbatim in `spec/NOTES.md`): one concept on the developer's surface, the request container.
  Html.BeginRequestForm, its block, RequestForm<TModel> and Form(form) leave, each carried by the container's door; a
  request sends what its plan declares and the hidden inputs inside its container (below), and nothing else, the
  browser's `FormData` builds the body it sends, and the plan's container carries no kind.
- The owner, 2026-11-25 (verbatim in `spec/NOTES.md`): the container takes care of hidden fields in the browser, since
  views hold no form semantics. A hidden input inside a container's element, with a name and not disabled, is sent
  under its name in a URL-encoded or a multipart body, `FormData` building that payload in TypeScript and never
  replacing the container. The lead's reading within it: a JSON body and a GET's query carry none, since a hidden text
  has no declared type and an antiforgery token never rides in a URL (D9.15, D14.8, D16.5). The owner can overrule it.
- The owner, 2026-11-24 (verbatim in `spec/NOTES.md`), yes to choice A for a field left out under a list index: a field
  left out under a list index that leaves its item with no field stops the request, or is refused where the view
  renders. `WhenBlank` gains "leaveUnlessAlone", which C# writes where an input's path holds a list index and it would
  write "leave", and a query or form data member past a list position that can be left out, with no member of its item
  always sent, is refused where the view renders (D9.10).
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
- Chosen within the owner's yes, 2026-11-07: POC 14 builds one request, `Get(url).Into(container)`, since a slot
  loads only through a request (D10.11). The gate 1 flag that the approved list holds no request POC is amended to
  name it: a GET whose success body loads a slot, and nothing else of the HTTP module.
- Chosen within the owner's yes, 2026-11-07, unit 17a, and moved to N10.7's form in 17c(a3-ii), 2026-11-08: a request's
  routes are written on the request, `pipeline.Get<TRequest>(url, request => request.Set(r => r.Member, value or
  source)).OnSuccess<T>((reply, pipeline) => ..).OnError<T>(status, (reply, pipeline) => ..).OnError((failed, pipeline)
  => ..)`; the body is `reply.Body`, a source read through the data path `MethodResult.Read` uses, and a header is
  `reply.Headers.Get(name)`, on every reply, read by the browser's `Headers.get` (N10.7). The form is gate 2's.
- Chosen within the owner's yes, 2026-11-07: a list item that reads nothing is sent as an empty field when its type admits
  nothing (`string`, a nullable scalar) and stops the request otherwise, decided by a closed set of types, never by a
  type's members (`ComparedTypes.AdmitsNothing`). A present value not in its member's form stops the request. The owner
  can overrule it.
- The owner, 2026-11-07, on an object's field names in a query: "I would prefer source generated because that makes
  the code more stable, internal, performant. ... If that goes beyond it, we can enforce a standard on the query string
  itself ... Reflection is ... there to help you out to drive the quality of the framework. It's not to hinder your
  progress." A request member that holds an object or a list of objects is keyed by its fields' C# names (D2.5) from a
  table a source generator writes at build: for each complex parameter of a controller action and each type reachable
  from it, typed member lambdas the core names by expression text and by `JsonPath`, with no run-time reflection. Views
  are compiled by Razor's own generator, which no other generator sees, so the endpoint's parameter is the trigger.
  The query standard (keys as the JSON names, read back on the server by the naming policy) is the fallback.
- Chosen within the owner's yes, 2026-11-07, 17b-ii's probe (31 facts, D9.10, D9.13, D9.19, D9.20): an object that reads
  nothing is left out of a query or form data, since an empty field binds null on MVC 5 and keeps the start on net10; an
  item of a list of objects that reads nothing stops the request; a list member is sent only when declared `List<T>`; a
  member net10 binds under another name, a `[BindNever]` member and a member of another list type are marked in the
  generated table and refused where a view sends them, never at build, so an app's endpoints no framework view sends still
  build. A parameter prefix and a parameter named like its type's member bind none of the keys, accepted at gate 1 as
  MVC's binding, which the request door's XML doc names (C25). Request.tla checks the first two over both hosts. The owner can overrule
  each.
- The owner, 2026-11-07: "yeah one call is fine". An app hands the generated request tables to the framework with one
  startup call, the same on both hosts (net48 `Application_Start`, net10's startup file); no host registers by itself.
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
- The owner, 2026-11-07: "You can only skip Patch", because a content type or a primitive done wrong breaks
  encapsulation everywhere above it. The request bodies are the Fetch Standard's: none, JSON, URL-encoded, multipart,
  text and one file as the whole body. The response bodies are read as none, JSON, text, HTML or a file the browser saves.
  Text is decoded by its `charset` parameter, because fetch's `text()` decodes UTF-8 whatever the header says. Streams
  stay out by the owner's 2026-06-10 decision.
- The owner, 2026-11-07: "multi part body think in permtives, multiple files with other payload is right complexity".
  A multipart body is an ordered list of parts, each a name and either text or a file (its bytes, file name and media
  type); several files and fields go in one body, under one name or nested by C# path (`Documents[0].File` beside
  `Documents[0].Title`). The host's file types (`IFormFile` on net10, MVC 5's posted-file base, and their lists) only type the
  member.
- The owner, 2026-11-08: the framework ships its spinner and toast, and the condensed form depends on contracts the core
  owns, a busy indicator and a notice, never on their CSS or markup; an app puts its own component behind either, and
  the full form takes full control. The core counts each target's requests and calls its show at the first and its
  hide at the last, so a component with a plain show and hide is correct under Parallel, two pipelines at once, retry,
  replace and a slot's unload (`spec/RequestsAndResponses/Composition.tla`).
- The owner, 2026-11-08: the default loader shows on the target a request updates, right for parallel requests of 5
  and 1 seconds on one target or on two (verbatim in `spec/NOTES.md`). Busy is a state of a target, as WAI-ARIA's aria-busy is:
  the elements its success route writes outside a condition, the element it loads, the container it sends, or the elements
  `Busy` names in place of those, else the page; the C# derives them, the plan carries them, and the core counts each
  target on its own (D10.21).
- The owner, 2026-11-08: a page holds many forms or none, and a request works without a form on the full form's
  parts; no door, default or check assumes one form per page or a form behind every request.
- The owner, 2026-11-08: forms nest, sit out of band, or are containers of any kind; the concept is the request
  container, and no type is named PageForm. The core sends a container's framework inputs (`Inputs`), in a form body
  the hidden inputs inside it too (D9.15), and the view's own input (`Input`) beside it; `FormData` is the browser's way
  to build a form-data body (the owner, 2026-11-25).
- The owner, 2026-11-08, amending G2: "I can give you go ahead for amend, but you have to make sure the quality bar stay
  high, and think through and tell me if this make sense or not." HTTP adds one statement, `request`, whose executor is
  `spec/RequestsAndResponses/Request.tla`'s state machine, and a pipeline is one run, `spec/Execution/Run.tla`'s, whose driver alone touches a
  promise (D10.23, D11.11, D11.12). The bar the owner set with it: the machines simplify the runtime's mix of sync and
  async, and an async call in a stack that started sync is proven by TLA+ and then in the browser.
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
- The lead, 2026-11-13, declaring N10.1, the endpoint's error answer, as its line writes it:
  `ValidationResult.ToErrorResponse()`, an extension of `RequestsAndResponses`, module 6's, in a file of each host,
  returning that host's MVC `ActionResult`, so an action that returns `IActionResult` or `ActionResult` returns it
  where it returns `ValidationProblem` today. On net10 it answers D10.8's body as MVC's validation problem, on net48
  as a JSON result IIS keeps as written (D10.8). X10.5's admission form stands on it on net10, its test red;
  X10.7, the same form under IIS, is placed on net48 and waits on that host.
- The lead, 2026-11-13, declaring N10.4, a condition on a part a request sends, designed by a Fable agent at xhigh
  (N10.4-FABLE.md of the handoff folder) and decided from its answer read at the source. A chained request and a
  parallel branch are pipelines and take the pipeline's `When` (D10.16, D10.23), as X10.11's badge desk writes it. No
  line wrote a part's form, so by G13 it is the owner's, and U3 declares the lead's proposal as a signature:
  `PartsGuard` of `TriggersAndPipelines`, with `Then`, and `When` on each of the eight parts classes, each handing its
  branch the stage that takes no body and no container, so the body and the container are named before the first
  condition. A part a failed condition leaves out is never sent, and the endpoint binds the member's start (D10.16;
  Request.tla's FailedConditionSendsNothing is X10.10's planted defect). A branch's parameter is the app's word for
  what it sends, as X10.10's page names it note, since no parameter but the pipeline's hides an enclosing name
  (`.claude/rules/csharp.md`); the callback table gains no row. The owner's answer of 2026-11-16 below settles the
  three things it waited on: the form stands, each sent part carries its condition's `when` (schema.md's
  `HttpSend`), and a container's inputs take no condition, since a container fixes the body's format. X10.10 stands
  on it.
- The lead, 2026-11-15, from a consult of Codex read at the source: three promises (X9.13, X10.17, X10.20) said the
  status keeps Waiting when the guard refuses, while D10.23's table and Request.tla run `loading` before `guard`
  (Request.tla's `Loading` moves to "guard", a failed `Guard` to "finally"); each outcome now reads the status its
  WhileLoading wrote, and completed loading is no defect. Their tests are U18's to write.
- The owner, 2026-11-15, after the net10 defaults sent X-Requested-With: "I think I have noted before Excel clustered
  with. If you design it correctly with the content types around HTTP standards, explain to me why you keep going
  back to Excel clustered with" (dictated, for X-Requested-With), restating the decision of 2026-11-06
  (`spec/NOTES.md`). No request default of the conformance app sends X-Requested-With: a request says what it takes
  by `Accept`, from its route's content kind (D9.13), and a header every request sends is an app's own choice
  (D9.12), which makes every request it reaches on another origin a preflighted one.
- The lead, 2026-11-16, building the JSON body's enum node by the owner's answer (3) above, decided by quality: a
  `json` body carries `enums`, each the member's name, its wire path and a `JsonForm` (`enum`, `flags` or `list`)
  whose rows go from the held form, written as the query's `enum` and `flags` rows are, to the JSON its endpoint binds,
  on net10 the member's type under MVC's `JsonOptions` and on net48 its C# name; the browser applies them in the
  request's `guard`, where the query's stop, so a held form no row lists stops there and the check reads the held form
  (schema.md, D9.13, X9.29). A literal enum is written in the same endpoint form. Schema.tla lists no contract field,
  so no TLC spec changes. Two promises are reworded to the lines, by the lead: X9.20's page reads the ward from a
  reply, the app's form, since a select's value is in the live form (D7.7, gate 1's P8), so only a source the server's
  JSON wrote can hold two values in one form; X7.11's opposites compare the choice with Given and show a literal, since
  a value its own converter writes is shown by the server (D7.7). The owner can overrule it.
- The owner, 2026-11-17, answering the lead's two asks on request shapes, verbatim: "i will go with your calls."
  Read by the lead: a JSON list position set from a value the body leaves out when it reads nothing is refused
  where the view renders, as a gap before a set position is (D9.7), since the endpoint would bind an item the
  request never set; the cure, a literal or the list sent whole. A reply's read of a member the request sent in its
  JSON body is refused where the view renders with its cure, its source or the path, query or form data: neither
  main's ResponseBuilder nor the redesign's has a door that reads a sent member back, so no feature is lost, and
  the plan keeps no sent body (no grammar change).
