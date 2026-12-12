# The schema

The plan grammar the rewrite writes and executes: Q19 of `spec/Core/DESIGN.md`, derived from Q1 to Q18, Q20 and Q21.
C# writes these nodes and nothing else; the browser executes these nodes and nothing else. Both sides work
from this file in parallel: the C# side by the nodes each builder writes, the browser side by each node's
meaning, and `spec/Schema/Schema.tla` checks that what C# accepts is what the browser runs.

## Rules of the schema

- S1 The set is closed. A node is one of the kinds in the kinds table below, and a field holds exactly the
  nodes this file names for it.
- S2 Every field is required. No field is optional, and none holds `null` as a state: a value that can be absent is a closed
  union with a kind for each case (the owner, 2026-11-06). `null` appears only as a value data holds: a `lit`
  of null, and the JSON of a start. In the browser the lint holds it: strict-boolean-expressions, no-unnecessary-condition
  and no-non-null-assertion (`spec/REWRITE.md` section 2.7).
- S3 A kind is one name across the whole schema, so a kind names its node without its union.
- S4 Every kind has exactly one handler in the browser: one `case` in the one switch over its union, ending in
  `assertNever` (the lint's switch-exhaustiveness-check refuses a switch that lacks a case), or, for plugin data, the
  plugin the plan names. `none` has no handler: it is the plugin data of
  a plugin that contributes nothing.
- S5 A path is a list of path steps (Q1): a JSON string is a member, a non-negative JSON integer is an index, and
  `{"kind":"each"}` is every item of a list. `each` appears only in a registration's paths.
- S6 A name in a path is the member's wire name for the host the view renders on (Q2).
- S7 The plan's `version` is 7. A plan of another version is JSON the framework did not produce, refused at
  boot with one error.
- S8 C# declares no enum, in the grammar or on any door (the owner, 2026-11-06: enums breed bugs). A C# enum is
  open: `default` is its first member, any integer casts to it, and a switch over every named member still
  warns CS8524. Instead:
  - a closed choice that carries no data is a sealed class with a private constructor and one static instance
    per case, written as its text;
  - a choice whose cases carry data is a kind.

  The TypeScript contract is the union of those texts, and every switch over it ends in `assertNever`; the browser's
  TypeScript declares no enum either, which the compiler's erasableSyntaxOnly refuses. Today's
  `Operator` and `PathMembers` become such classes; the public `VendorEventPayload` leaves, since a handler carries its
  payload as a path (D17.4). The texts below in code
  font (`required`, `overlap`, `fill`) are the cases of such classes.

## The document

`PlanDocument` is the root of every plan.

| Field | Holds | Meaning |
|-------|-------|---------|
| `version` | the integer 7 | S7 |
| `planId` | text | the plan's id, by which plans compose (Q14) |
| `culture` | `Culture` | the view's culture (D3.11, N3.4) |
| `timeZone` | a time zone: `clock` or `zone` | the zone the view renders under (D3.12, N3.5) |
| `trace` | a trace: `off` or `on` | the render's trace context (Q20) |
| `vendors` | a map from vendor name to `Vendor` | how a component's object is found and listened to (Q17) |
| `objects` | a map from object id to an object locator: `element` or `plugin` | every object the plan reads, writes, calls or listens to (Q5) |
| `handlers` | a list of `Handler` | what runs on which event (Q11) |

`Culture` carries `name` (the .NET culture name), `collation` (the tag the browser's collator orders text by: the
name, `en` for the invariant culture, D6.13), `decimal` and `group` (its separators), `negative` and `positive` (its
signs, a number's and its exponent's), `hyphen` (true where the host's parse takes a hyphen-minus as the negative sign
too, as .NET 10 does under sv-SE, whose negative sign is U+2212), and `integer` and `fraction`, each a `NumberText`: the text a host's binder accepts for that kind of .NET number, `group` and
`exponent`, two booleans C# writes for the host (D3.11: on net10 a fraction takes both, on net48 a fraction
takes the exponent only, an integer takes neither on both hosts).

### Time zone

| Kind | Carries | Meaning |
|------|---------|---------|
| `clock` | nothing | the browser's clock and its offset (D3.12's default, confirmed at gate 1, C23) |
| `zone` | `id`, an IANA time zone id | the app's zone for this request, written by C# from a `TimeZoneInfo` (N3.5) |

### Trace

| Kind | Carries | Meaning |
|------|---------|---------|
| `off` | nothing | the server did not record the render: nothing is traced (D20.1) |
| `on` | `traceparent` and `tracestate`, W3C Trace Context text; `console`, a boolean; `sources`, a list of `Source`, one per handler in order | the render's span context, which every run joins (D20.3) |

`Source` carries `view` (the view's path as MVC names it) and `line` (the line of the builder call that wrote
the handler) (D20.7).

## Handlers and vendors

`Handler` carries:
- `on`: an object id of `objects`;
- `path`: a path to the object that raises the event, below the located object;
- `event`: the event's JavaScript name;
- `payload`: a path into the listener's arguments, `[0]` unless the event's declaration names another position,
  `[0, "detail"]` for a `CustomEvent` (D17.4), `[]` for an event declared with no payload, carried per handler since
  the vendors map is shared by name across plans;
- `members`: the presence the payload's path reads with, as `get` reads it; C# writes `required`, since a declared
  payload is what the listener receives (D5.3, D17.4);
- `policy`: what a trigger does while this handler's previous run is in flight, one of `overlap`, `replace`
  or `skip` (D11.7, N11.1);
- `do`: a list of statements, the handler's body block.

The payload is bound as `e` in the body block, and the listener's arguments as `arguments`, which a payload's
`Argument<T>(n)` and `MethodAt(n, ..)` read (D17.4).

`Vendor` carries `locate`, a `fn` of the element that returns the component's object: a `get` of a path below
the element, or a `call` of the plugin the vendor registers as its lookup (D17.3); and `listen`, a vendor
listening: `method`, `assignment` or `returned`. `Vendor.payload` of 65fdf118d leaves: it moves to each handler.

| Kind | Carries | Meaning |
|------|---------|---------|
| `method` | `subscribe`, `unsubscribe`: the object's method names | listen and unlisten by calling them with the event name and the listener |
| `assignment` | nothing | listen through one function of the framework's per object and member, assigned to the member the event names at its first listener, which calls the member's previous value, then each listener once in the order it subscribed; the last release puts that value back while the member still holds the function (D17.3) |
| `returned` | `subscribe`: the object's method name | listen by calling it with the event name and the listener; release calls the function it returned (D17.3) |

## Object locators

| Kind | Carries | Holds | Meaning |
|------|---------|-------|---------|
| `element` | `id`: an element id; `vendor`: a vendor name of `vendors` | | the component the vendor's `locate` finds on that element (D17.3). Its object id is its element id, and for an id that starts with `$`, `$element:` and the id, so an element whose id is a plugin's object id keeps its own (M18.X46005). An element the page lacks, or one where `locate` finds no object, stops the pipeline that reads it (D4.1). |
| `plugin` | `name`: the plugin's name; `key`: text the plugin reads; `listen`: a vendor listening, how its events are listened to (D17.14) | `data`: plugin data | the plugin's object for that key. Its object id is `$plugin:` and its name for a plugin an app or a component brings, and for a core plugin that reads a key, `$`, the plugin's name after `alis.`, a colon and the key (`$slot:card`, as `Alis.Reactive/PlanModel/Writing/Scope.cs:234` writes it), so no element id meets it and each key is its own object; a core plugin that reads no key is `$` and its name after `alis.`, as `$document` (`Alis.Reactive/PlanModel/Writing/Scope.cs:175` at 65fdf118d). A name no script provides, or two scripts provide, stops the pipeline that reads it (D17.14). |

The plugins the core's C# names are `alis.form`, `alis.model`, `alis.slot`, `alis.hub`, `alis.stream` and
`alis.document`, each provided by the core's own browser code; a request is the statement `request`, not a plugin
(D10.23). Any other name is a plugin an app or a component
brings. `alis.confirm` of 65fdf118d is Fusion's, so the core no longer names it (D17.9). The core also names three
contracts a component provides and the core alone calls: `busy`, with `show(target)` and `hide(target)` (D10.21);
`notice`, with `show(text, kind)` (D10.21); and `reconnect`, with `show(retry)` and `hide()` (D21.11). Each is reached
as any plugin is: a contract the app's choices name and no script provides stops the request before it sends (D10.21),
or the connection before it opens (D21.11).

`alis.model`'s `sent`, called with a request container's id and the key of its model, returns the body that container
sends, built when it is called: each framework input of the page's input table whose element is inside the container's
element, under its `InputBinding.path` past the container's `prefix` (D14.8), its value its `InputBinding.converted`
evaluated in the plan that contributed it, or its `InputBinding.blank` where that holds null or reads nothing. The page
lacking the container's element, no live plan rendering that container for that model, or two rendering it under two
prefixes (D14.8), two inputs inside it under one scalar binding name (D13.4), a list input whose item reads nothing
where its `sent` admits none, an input its `whenBlank` `leaveUnlessAlone` leaves out where no other input writes a field
of its item (D9.10), and an input inside it whose path its `prefix` does not open (D14.8) each stop the pipeline. A
container read is a `data` read over it (N13.1, D13.3), and `Live.body`'s `value` is that call.

`alis.document`'s `query`, called with a member's binding name (D2.5), returns the first value of the page's query
whose key matches it ignoring case, as both hosts bind the query, and null where no key does. Its `segment`, called
with the template's segments after the app's path base, a placeholder written in braces, and a placeholder's place,
returns that segment of the page's path, decoded; a path that does not match the template, its literal segments
compared as .NET's `OrdinalIgnoreCase` compares them, one code point at a time, each raised by its simple uppercase mapping, so U+1FB3 meets U+1FBC, and a letter outside
ASCII never meeting an ASCII one (M2.X44005, M2.X62005), stops the pipeline. Each reads the page's address when it is called. A page URL member is the
`coalesce` of the `as` of its text with a `lit` of the member's start (N10.7, D9.18).

## Plugin data

| Kind | Carries | Holds | Meaning |
|------|---------|-------|---------|
| `none` | nothing | | the plugin contributes nothing to the owner: document, slot (its key is the container id, D12.1), an app's plugin |
| `hub` | `offer`: whether the core shows the reconnect offer, the app's startup choice; `waits`: the milliseconds the client waits before each try of a first start and before each reconnection, written by the C# (D21.13); `client`: the versioned URL of SignalR's client, the core's own asset, which the core loads once, when the first plan that names a hub starts, and which provides the plugin `alis.signalr` the core alone reads (D21.1) | | the owner holds the hub's connection while it lives (D12.6, D21.11) |
| `stream` | `offer`: whether the core shows the reconnect offer, the app's startup choice | | the owner holds the stream's connection while it lives, as a hub's (D21.6, D21.11) |
| `model` | `inputs`: a map from input id to `InputBinding`; `containers`: a map from element id to `Container` | | the inputs and the request containers this plan renders, by id (D13.2, D14.3, D14.8) |
| `form` | | `registration`: `Registration` | this plan's rules of one validator under one rule set, its key the validator's key and the rule set's name, so no element id meets it (D16.2) |

`InputBinding` carries:
- `name`: its binding name, the name the server speaks (D1.7);
- `path`: its body path, with no `each`;
- `converted`: the `as` C# writes of the input's read to its shape, which reads nothing where the input is blank or
  its text does not convert (N3.3);
- `blank`: the `lit` of the member's start, the input's value where `converted` holds null or reads nothing (N3.3, D3.6);
- `sent`: a `record` C# writes whose value is `InputSent`, the form a request sends the input's value in (N9.10);
- `committed`: the event that commits its value;
- `invalidClass`: the class an invalid input takes;
- `message`: the id of its message element (D16.13);
- `binderMessage`: the `BinderMessage` the endpoint's binder gives for a text its member's type cannot hold (D16.7).

Its shape and list flag of 65fdf118d leave into `converted`.

`Container` carries:
- `model`: the key of the model its block was rendered for (D14.8);
- `prefix`: the field prefix its view was rendered under, its `name` and its `path`, each empty for a view with none
  (D14.8);
- `summary`: its summary element's id (D13.6);
- `live`: none, or the `Live` its inputs are checked by (D16.15).

`Live` carries `validator` and `ruleSet`, the check live validation runs (D16.15), and `body`, a record the runtime
reads as a check's `CheckedBody`: its `format`, form data, and its `value`, the read of the container's inputs as
the container sends them (D16.5).

`Registration` is one validator's rules under one rule set, for every check by them in its plan (D16.2). It carries:
- `validator`: the validator's key;
- `ruleSet`: the rule set's name;
- `start`: the JSON of the model's start (D16.6), its members, each holder's and each read of the check named as the
  body names them (D2.4): the contract's name on .NET 10, the C# name on MVC 5;
- `objects`: a list of `BoundObject`;
- `lists`: a list of `BoundList`;
- `whiteSpace`: `empty` or `kept`, what a text of white space alone binds in form data and a query on the host the view
  renders on: as the empty text on net10, whose binder binds null for it, and as the text it is on MVC 5, whose binder
  nulls the empty text alone (D16.5);
- `rules`: a `RuleGroup`.

`BinderMessage` carries:
- `before` and `after`: the text around the typed text in the binder's message, "The value '" and "' is not valid
  for Age." for a member, and for an item on net10 "' is not valid." in a list and "' is not valid for Value." in a
  dictionary (D16.7).
- `past`: the text after the typed text when it reads as a whole number past its shape's `least` and `most`: the
  binder's `after` for a type the browser holds whole, and "' for Account is past ±9007199254740991, the whole numbers a
  browser holds exactly." for a `long` or a `ulong` (D3.11).

`BoundObject` carries:
- `path`;
- `start`: the JSON of a new object of the member's type;
- `json`: `fill` or `replace`, what a JSON body does to the object the member starts with, for the host and the
  member's creation handling (D16.6).

`BoundList` carries:
- `path`;
- `item`: the JSON of a new item;
- `json`: `append` or `replace` (D16.6);
- `emptyField`: `null` or `emptyText`, what an empty field of its items binds in form data and a query on the host the
  view renders on: `emptyText` on MVC 5 for a list of texts, and `null` otherwise (D16.5).

Form data replaces every list and fills every object on both hosts. An object that starts null is the type's
start under every format.

`RuleGroup` carries:
- `path`: a path below the instance of the group that holds it, `each` for every item;
- `when`: a `fn` of one parameter, the group's instance, whose body is the group's condition (D16.8);
- `fields`: a list of `RuleField`;
- `groups`: a list of `RuleGroup`.

The top group's path is empty and its instance is the checked body. A group for a child validator is held by
the group of its member, and its rules hold only while that member is present (D16.3).

`RuleField` carries `path` (below its group's instance, `each` for every item of a list of scalars) and `tests`,
a list of `RuleTest`. `RuleTest` carries:
- `check`: a `fn` of the value and the instance that is true when the value passes;
- `when`: a `fn` of the instance, the rule's own condition;
- `message`: the text C# wrote.

`RuleGroup.when`, `RuleTest.check`, `RuleTest.when` and `Vendor.locate` hold a `fn` and no other kind, and the
contract types each as `FnExpression`, a kind's class that writes its kind as its own property.

The verdict on 65fdf118d's `FormField` (`items` as `fn(sent)`, `value` as `fn(i, sent)`) and `FormPluginData.live`,
raised after the fact in the brief:
- The item and value functions leave. A field is a path with `each`, read over one checked body, and the form
  plugin walks it (D1.5, D16.14).
- `live` stays, as a container's `Live`, with the validator and rule set it runs.

## Statements

A block is a list of statements and a lexical scope (D8.8): a binding made in a block is read in that block
and in the blocks inside it, and nowhere else.

| Kind | Carries | Holds | Meaning |
|------|---------|-------|---------|
| `set` | `path`, at least one step; `members`: `required` or `optional`; `content`: a boolean, true for an element's text or HTML | `target`, `value`: expressions | write the value at the path below the target (Q2, Q4): a `required` member the holder lacks stops the pipeline, an `optional` one is written whether the holder has it or not, and a holder that holds nothing stops either way (D5.3); a `content` write stops when its element is, or holds, a held slot, one a live plan names or whose content has a live owner (D12.9, R14.7) |
| `do` | `await`: a boolean | `expr`: an expression | evaluate it; with `await`, wait for its promise (D4.3, D11.1) |
| `let` | `name`; `await`: a boolean; `binds`: `line` or `read` | `expr`: an expression | bind its value, or its awaited value, in the block (D8.8); at `line` the expression runs there, once, and every `ref` of the name reads the binding (D5.11); at `read` the expression runs where the name's one `ref` is read, in a term reached later: the right term of `and`, `or` or `coalesce`, or a branch of `cond` (D4.7) |
| `if` | | `when`: an expression; `then`, `else`: blocks | run `then` when `when` holds, else the `else` block; an `ElseIf` is an `else` block holding its condition's results and an `if` (D8.7) |
| `all` | | `blocks`: a list of blocks | run every block at once; the next statement runs after every block settled (D10.10) |
| `request` | `argument`, `reply`: the names its blocks read the argument and the reply under | `send`: an expression whose value is `HttpSend`; `check`: a block; `layers`: a list of layers, the defaults' first; `success`: a route; `statuses`: a list of status routes; `otherwise`: an otherwise route; `chained`: a block | run the request's states in order (D10.23): read `send` once and bind it as `argument` in `check`, run `check`, then each layer's `whileLoading`; check what the read recorded and the contracts `HttpSend` names, and hold its busy targets; send; run the one route the outcome picks, its reply bound as `reply`; run each layer's `finally` whose `whileLoading` completed, the last layer's first, then release; run `chained` after a success. Its later statements run after all of it |
| `listen` | `event`: the event's JavaScript name; `listen`: a vendor listening (a payload's object has no element for a vendor's `locate`); `release`: a listen release; `payload`: a path into the listener's arguments; `members`, as a handler's; `policy`; `payloadName`, `argumentsName`: the names the block binds them under | `object`: an expression; `do`: a block | listen to the event of the live object the expression reads, once per object and statement, for the owner of the plan; run the block on each raise, with the payload and the arguments bound under their names, in the scope of the block that holds the statement (D12.8) |
| `stop` | `reason`: text C# wrote | | written by a check that refused and by no other C#, and traced as `alis.refused` (D20.4); stop the pipeline: run none of its later statements, log the reason; each `request` it is inside runs its layers' `finally` blocks whose `whileLoading` completed, the innermost request's first, and nothing else (D10.23, N4.1) |

A statement whose step throws an error that is no stop (a method, a setter or a getter of a component or a plugin, a
DOM or browser API) ends its pipeline as `stop` does and logs the error once: none of the pipeline's later statements
runs, and each `request` it is inside runs its layers' `finally` blocks whose `whileLoading` completed, the innermost
request's first, with none of the later statements of a `finally` block the error stood in (D4.8, D10.23). The grammar
carries nothing for it: no kind and no field names an error.

A request's parts are closed (D10.23, S2):

| Part | Carries | Holds |
|------|---------|-------|
| layer | | `whileLoading`, `finally`: blocks |
| route | `kind`: the body kind it decodes, none, JSON, text, HTML or file for a success, none, JSON, text or HTML for an error (D10.6) | `do`: a block |
| status route | `status`: a number from 300 to 599 (D10.13), which the generated contract types as those numbers alone (M14.X66007); `kind`, as a route's | `do`: a block |
| otherwise route | `kind`: none, its reply a `Failure`, or JSON, its reply a `Failure<TError>` whose `Body` reads the body of a status outcome (N10.7) | `do`: a block |

A request that takes no defaults has one layer, its own. A route the view wrote no block for has kind none and an empty
`do`, so every part is present.

A listen release says when release removes the listener the step added (D12.8):

| Kind | Carries | Meaning |
|------|---------|---------|
| `living` | nothing | remove it while the object and the listener live |
| `held` | `vendor`: a vendor's name in `vendors`; `element`: a path from the object to its element | read the element when the step listens; remove the listener while the object and the listener live and that element still holds the object at the vendor's object path (D12.5) |
| `located` | `id`: the object id of `objects` whose element the step reaches the object by | read that object's element when the step listens; remove the listener while the object and the listener live and that element still holds the object where its vendor's `locate` finds it (D12.5, D12.8) |

## Expressions

| Kind | Carries | Holds | Meaning |
|------|---------|-------|---------|
| `lit` | `value`: the JSON the view writes: a scalar, null, a list or an object | | itself |
| `obj` | `id`: an object id of `objects` | | the located object (Q5) |
| `ref` | `name` | | the binding of that name in scope (D8.8) |
| `get` | `path`; `members`: `required`, `optional`, `requiredIfHeld` or `optionalMember` | `target`: an expression | the one read (Q2): a required step the holder lacks stops the pipeline, an optional one reads nothing (D4.1), and a `requiredIfHeld` one reads nothing on a holder that reads nothing and stops on a holder that lacks it: an array's `length` and methods (D6.3, D6.4), the field `Find(predicate, field)` reads from the item a find returns, which is nothing when no item matched (D6.9), and the members of a live object declared optional or nullable (D5.3); an `optionalMember` one reads nothing on a holder that lacks it and stops on a holder that reads nothing: a member its declaration marks optional (D5.3) |
| `data` | `path`: a list of `DataStep` | `target`: an expression | a typed read of data (D4.2): at each step a holder that holds null or reads nothing reads nothing; a holder that is not an object, or that lacks a name of the step's `requires`, stops the pipeline; a member the holder lacks reads the step's `absent`; a member it holds reads on, and a promise stops the pipeline (D4.3) |
| `as` | | `expr`: an expression; `shape`: a shape that converts | the one conversion by `spec/Core/conversions.md` (D3.2, D3.4); a value the shape cannot hold reads nothing (D3.3) |
| `call` | `path`; `members`: `required`, `optional`, `requiredIfHeld` or `optionalMember`, as `get` reads them | `target`, `args`: expressions | call the method at the path; a promise where a value is declared stops the pipeline (D4.3). Under `optional` and `optionalMember` a method the holder holds as undefined is absent and runs nothing, as `?` types it (D5.3). An empty path calls the target itself, applied with `this` undefined, and a target that is no function stops the pipeline (D17.14) |
| `fn` | `params`: names | `body`: an expression | a function the framework calls, whose parameters are bound in its body: a list operation's item read, a sort's comparison, a vendor's locate |
| `answer` | `arguments`: a name | `body`: an expression | the function a vendor calls for an answer, set into a property or passed as an argument: each call binds the list of its arguments to the name and answers its body's value, and a stop its body raises, or an error it throws, is thrown to the vendor's call (D17.12) |
| `record` | | `fields`: a list of `RecordField` | an object built member by member (D7.4) |
| `list` | | `items`: expressions | a list built from sources (N7.2), or the parts of a joined text (N7.7) |
| `op` | `op`: an operator | `args`: expressions | the operator over its arguments; `and`, `or` and `cond` evaluate a term only when it is reached (D4.7); a comparison over an argument that reads nothing reads nothing, null compares as .NET's lifted operators compare it, and `not`, `and` and `or` are SQL's three-valued logic with nothing as its unknown (D8.9) |
| `signal` | nothing | | the abort signal of the block it is read in (D11.12), passed only to a method whose declaration names that argument (D17.11) |

`RecordField` carries `name`, a wire name, and `value`, an expression.

`DataStep` carries `name`, the member's wire name (S6); `requires`, the wire names the holder's type requires
(`[JsonRequired]`, `required`, a constructor parameter under `RespectRequiredConstructorParameters`); and `absent`, an
`Absence`, what the read is when the holder lacks the member (D4.2):

| Kind | Carries | Meaning |
|------|---------|---------|
| `start` | `value`: the JSON of a start | the read is this value: the rest of the path read on the binding of the path down to the holder, the member absent |
| `nothing` | nothing | the read is nothing: a holder on the rest of the path starts null |
| `unbound` | nothing | the pipeline stops: the binding cannot create a holder on the path, or a holder on it is polymorphic |

The operators are closed: `eq`, `neq`, `lt`, `lte`, `gt`, `gte`, `and`, `or`, `not`,
`coalesce`, `cond`, `nullableValue`, `nonNull`, `empty`, `matches`, `toArray`, `compareNumbers`, `compareOrdinal`, `compareBooleans`, `compareCulture`, `trim`, `trimStart`,
`trimEnd`, `upperInvariant`, `lowerInvariant`, `upper`, `lower`, `upperTurkic`, `lowerTurkic`, `contains`, `startsWith`, `endsWith`, `nullOrEmpty`, `includes`, `sumInt`,
`sumDouble`, `sumDecimal`, `eqDecimal`, `dateKey`, `wallKey`, `instantKey`, `dayKey`, `timeKey`, `spanKey`, `year`,
`month`, `day`, `hour`, `minute`, `second`, `dayOfWeek`, `emailAddress`, `creditCard`, `url`, `precisionScale` and
`inFlags`.
`add`, `sub`, `mul`, `mod`, `neg`, `finite` and `merge` leave, since no C# writes them, and come back from the table
"After 1.0" of `spec/NOTES.md` (the owner, 2026-11-17 and 2026-11-23).
`toNumber`,
`toDate`, `toBoolean` and `toText` leave: `as` converts (D3.2, N3.1). The pattern of `matches` is a `lit` (D7.5,
D16.11), and the generated contract types the arguments of `matches` as an expression and a `lit` (M14.X66007). The text operators carry .NET's meaning (`spec/Core/translated-members.md`) where JavaScript's own methods
differ: `trim` removes another set of characters, `toUpperCase` turns `ß` into two letters, and `includes` reads an
argument that is nothing as the text "null". `includes` looks for an item in a list the view supplies, written as a
`lit`, and reads nothing when the item reads nothing, where a `call` of JavaScript's `includes` would pass null.
A joined text (N7.7) is a `call` of the array's `join` over a `list` of its parts with the separator `""`, and no
operator: a text part is a `lit` and a source part the `coalesce` of its `as` text with `""`, so every item reaches
`join` as a text and `join` converts none, as .NET's `string.Concat` adds texts (`Schema.tla:JoinedPartsAreTexts`).
`sumInt`, `sumDouble` and `sumDecimal` take the list a `map` of the term reads and add it as .NET adds that number
type (D6.11): one operator over the whole list, where JavaScript's `reduce` would add a decimal as a double and
carry no range. `sumDecimal` reads each term by the one decimal reader: a JSON number at its double's shortest text,
or a text of an optional `-`, digits and an optional `.` with one to 28 digits, whose digits without the point are at
most decimal.MaxValue's; any other term, and one past 28 places or those digits, stops the pipeline. It adds each term
to the running total at the larger of their scales, and a total whose digits pass decimal.MaxValue's drops places,
rounding half to even, as .NET's decimal addition does; one that passes them at no place stops the pipeline.
`eqDecimal` compares two decimals by value, as .NET's decimal equality does (D6.12): it reads each argument by the
same reader and compares the two as whole numbers at the larger scale, so "0.10" equals "0.1" where `eq` compares two
texts. An argument that reads nothing makes it read nothing, null equals null and no decimal, and any other value
stops the pipeline. C# writes it for `==` over a decimal written as text, and `not` of it for `!=`; a decimal written
as a JSON number keeps `eq` and `neq`.
`dateKey`, `wallKey`, `instantKey`, `dayKey`, `timeKey` and `spanKey` read a date or a time as `spec/Core/conversions.md`'s
Keys read it, to the tick: nothing reads nothing, null is null, a value in the key's forms is its key text, and any
other value stops the pipeline unless C# wrote a second argument, a `lit` of the member's start, which the key reads
in its place; C# writes that argument for a page URL member and an input (N10.7, N3.3). C# writes a key only as an
argument of `eq`, `neq`, `lt`, `lte`, `gt`, `gte` or `compareOrdinal` whose arguments are keys of one type (D6.12,
D6.13, D16.16), or as the one argument of a date part, so no value position takes one.
`year`, `month`, `day`, `hour`, `minute`, `second` and `dayOfWeek` read one field of a date or a time from its key
(D6.5, `spec/Core/translated-members.md`), as the server wrote it: the number the key text holds at the field's place,
the clock's fields from the text's start for a `timeKey` and after its `T` for the others, and for `dayOfWeek` the
day's number by the civil calendar, Sunday 0. A key that reads nothing or holds null makes it read nothing. C# writes
its one argument a key that holds the value's wall, `dateKey`, `wallKey`, `dayKey` or `timeKey`, never `instantKey` or
`spanKey` (`Schema.tla:PartsReadAKey`, `Schema.tla:PartsReadAWall`).
`toArray` is the array of the items its argument's `[Symbol.iterator]` yields, as `Array.from` reads them, where C#
reads a list an object's iterator yields (D6.17): an argument that reads nothing or holds null reads nothing, and one
with no iterator stops the pipeline; C# writes it over no other list.
`nonNull` is its one argument's value, and stops the pipeline where that argument reads nothing or holds null. C#
writes it for a `Select` field whose type holds no null, so the list a `Select` builds holds no value its item type
cannot hold (D6.16); a `Sum`'s term is checked by its own operator.
`compareNumbers`, `compareOrdinal`, `compareBooleans` and `compareCulture` compare two sort keys to -1, 0 or 1, null
first, by the comparison C# picks from the key's type (D6.13); the redesign's `order` compared whatever came by its
JavaScript type. `compareCulture` compares two texts with the browser's `Intl.Collator` under the plan's
`culture.collation`, and stops the pipeline when the browser has no collation for it. `matches` tests its text against
the pattern C# copied for the browser (D16.11), a `lit` with no flag, and reads nothing on a text that reads nothing
or holds null.
`emailAddress`, `creditCard`, `url`, `precisionScale` and `inFlags` are the checks of D16.10, each the server's own
algorithm or the platform's standard parser, and each reads nothing on a value that reads nothing or holds null.
`emailAddress` holds where its text holds one `@`, neither its first code unit nor its last. `creditCard` reads its
text from the last code unit, passes over a space and a hyphen, fails on any other unit outside `0` to `9`, weighs
each digit 1 then 2 in turn, adds a weighed digit's tens and units, and holds where the sum ends in 0. `url` holds
where the URL Standard's parser reads its text with the scheme `http` or `https`. A value of the three that is no
text stops the pipeline. `precisionScale` takes a number and two `lit`s, the rule's precision and scale: it reads
the number by the one decimal reader, whose refusals stop the pipeline, drops the zeros its decimals end in, and
holds where its decimals are at most the scale and its digits before the point at most the precision less the
scale. `inFlags` takes the value a member holds and a `lit` of the enum's `FlagValue`s, the largest `number`
first: it holds where D9.13's split reads the value, zero only where a row's `number` is zero, and is false on a
value the split cannot read (N16.4).
`coalesce` reads its second argument only when its first holds null or reads nothing; `cond` reads its second
argument when its first reads true and its third when it reads false or nothing; `nullableValue` reads its argument,
and nothing where it holds null (D6.14).

## Shapes

| Kind | Carries | Holds | Converts |
|------|---------|-------|----------|
| `string` | `date`: `none`, `date` or `instant`; `negativeZero`: text | | yes: C# states the source's declared date type and the text its number type writes for negative zero on this host under the view's culture; a list takes its leaf item's facts (D3.4, D3.11) |
| `number` | `of`: `integer` or `fraction`; `text`: `view` or `invariant`; `overflow`: `nothing` or `infinity`; `least` and `most`: texts; `precision`: `double`, `single` or `half`; `binder`: `none`, `int8`, `uint8`, `int16`, `uint16`, `int32`, `uint32`, `int64`, `uint64`, `int128`, `uint128`, `floatingPoint`, `half`, `double` or `decimal` | | yes: C# states whether this host binds text past the type's range for the member's .NET type; a text under the view's culture with the culture's number text for `of`, or under the invariant culture, an integer's text, where its `binder` is a converter's, trimmed of the white space `char.IsWhiteSpace` accepts and then read with `NumberStyles.Integer`, as the integer converter trims it and `int.Parse` reads it, and a fraction's with `NumberStyles.Float` and, where its `binder` takes it, the culture's group separator, NULs past the number and its trailing white space ending the text (D3.11); `least` and `most` are an integer type's least and most value in invariant digits, a `long`'s, a `ulong`'s and net10's `Int128`'s and `UInt128`'s held to ±9007199254740991, else the double's, and a text whose number lies past them reads as `overflow` states, an integer's held to them at its exact digits (D3.11); `precision` is `single` for a `float`, `half` for net10's `Half` and `double` for every other type, and a `single` or `half` text reads the value of that type nearest its exact digits, ties to even, held as the double of the shortest text .NET writes for it, one past the type's largest value as `overflow` states (D3.11); `binder` is the converter or binder the host reads a URL parameter's or an input's text of the member's .NET type through, `none` for a text System.Text.Json wrote, and states the text's trim, an integer's hexadecimal prefixes at its width, the group separator of an invariant text and net48's fraction prefixes (D3.11) |
| `boolean` | | | yes |
| `date` | | | yes |
| `instant` | `from`: `none`, `date` or `instant` | | yes: the source's declared date type; `none` admits text alone, `date` reads a Date's wall at the view's zone, and `instant` keeps its moment (D3.12) |
| `file` | | | yes: a file input's chosen file; sent only in form data (D9.16, N3.2) |
| `any` | | | no: `as` never carries it |
| `array` | | `item`: a shape | yes |
| `nullable` | | `inner`: a shape that is not `nullable` | yes |
| `object` | | `fields`: a map from wire name to `FieldConversion` | yes: C# states what a copied field that converts to nothing holds, as the member's JSON binding reads it (D3.13, D9.10) |
| `enum` | `flags`: a boolean; `values`: a list of `LiveEnumValue` | | yes: C# writes the rows in two places. Where a source enters a live object's member or an argument, a row for each value of an enum the form its source holds it in and the live form write otherwise; in an input's `converted`, a row for each form its component holds a value in, for a component whose value is text the value's C# name, its number as text and the text its live form writes, for one whose value is the enum its live form; each read from that form's own writing; a held form no row lists reads nothing; an element's text and HTML carry no such shape (D7.7, D9.13, D3.3) |

`FieldConversion` carries `shape`, a shape, and `nothing`, `omit` or `null`: the member's binding when its conversion reads nothing (D3.13, D9.10).

`LiveEnumValue` carries `held`, the value as the source's form writes it, a JSON text, number or boolean; `live`, the value as the live
form writes it; and `number`, the value's number where `flags` is true, the rows then the largest number first, as D9.13's split takes them,
and 0 where `flags` is false, since the split alone reads it (D7.7).

## Contracts

These are typed contracts, not node kinds (G2): a `request`'s `send` value and its reply, and a plugin's arguments. S2 and S8 hold for them as for the grammar: every part is required, a
part that can be absent is a closed union (`retry` is none or the standard policy, `body` is one of six formats),
and a closed choice (`method`, `outcome`) is a sealed class. C# writes each as a `record` whose evaluated value is the contract;
the contract's C# classes are generated into the plan's TypeScript beside the grammar, so the browser declares
no argument type of its own (D9.1).

- `HttpSend`, the value of a `request`'s `send` (D9.1, N9.1):
  - `method`: GET, HEAD, OPTIONS, POST, PUT or DELETE (D9.3);
  - `url`, a page path or an absolute `http` or `https` URI, as path parts and the URL's own query (D9.23);
  - `query`, which a GET's `Inputs` and `Input`s fill (N10.7);
  - `body`: none, JSON, URL-encoded, multipart with its fields and file parts, text, or one file as the whole body, with
    the inputs it sends: a container's framework inputs and its `Input`s (D9.6 to D9.10, D9.15, D9.16, D9.21), and in
    JSON the enums its sources hold, each with its rows from the held form to the form its endpoint binds (D9.13);
  - `headers`, the `Accept` its success route's kind takes among them (D9.11, D9.12, D10.6);
  - `antiforgery`: none, or the token C# wrote where the view rendered and its place, the header or the field, on a
    POST, PUT or DELETE to the page's origin (D9.22);
  - `retry`: none, or the standard policy with the attempts and first wait the defaults set, never a request's own
    (D10.14, N10.3);
  - `busy`: none, the page, or its targets as the C# derived them, each an element id or a read of the id of the
    element of a component a payload holds, such as a row action's control, read when the request starts, whose
    element the browser takes by that id alone (D10.21, D17.15);
  - `respondedJson`: true on net48 (D10.7);
  - `contracts`: the contracts its defaults name, `busy` under `ShowBusy()` and `notice` for a default route's notice,
    which its `guard` state looks up before the send (D10.21, D10.23).

  The body kind each route decodes is its route's, not `HttpSend`'s (D10.23).

  A request's trace context is its run's and is not in `HttpSend` (D20.3).

  Each member `HttpSend` sends in its path, query, headers or form data carries its wire form, how the browser writes
  the value it holds as text (D9.6, D9.10, D9.13, D9.23). C# writes it as a `record`. The forms are closed:

  | Kind | Carries | Meaning |
  |------|---------|---------|
  | `text` | nothing | a text, sent as it is |
  | `number` | nothing | a finite number, sent as its invariant text (D9.6) |
  | `boolean` | nothing | `true` or `false` |
  | `date` | nothing | a date, as `spec/PathsAndWire/DateWire.tla` writes it with no offset (D3.8) |
  | `instant` | nothing | an instant, as `spec/PathsAndWire/DateWire.tla` writes it with the clock's offset (D3.8) |
  | `written` | nothing | a value System.Text.Json writes as one text or number, sent as it is held |
  | `enum` | `values`: a list of `EnumValue` | the `name` of the value whose `held` equals what the source holds; a held form no value lists stops the request (D9.13) |
  | `flags` | `values`: a list of `FlagValue`, the largest `number` first | the names of the values `Enum.ToString`'s split takes from what the source holds, the smallest first, joined by ", "; what the split cannot read stops the request (D9.13, N16.4) |
  | `list` | `item`: a scalar form; `itemWhenNothing`: `empty` or `stop` | one field per item, each in the item's form; an item that reads nothing is an empty field or stops the request (D9.10) |

  A scalar form is every form but `list`. `EnumValue` carries `held`, the JSON text, number or boolean System.Text.Json
  writes for one value of the enum, at the source's type under the source's held form (D4.2), and `name`, that value's
  C# name. A value written as anything else, and two values the browser reads as one `held`, are refused where the view
  renders, so every `held` is a `lit` of a scalar, and the generated contract types the `held` of `EnumValue`,
  `FlagValue`, `JsonEnumValue` and `JsonFlagValue` as a text, a number or a boolean (M14.X66007). A value that holds
  nothing, or null, reads nothing, and the member is sent by D9.10's `whenNothing`: `leave` or `empty`. `FlagValue` carries `held` and `name` as `EnumValue` does, and
  `number`, the value's number, an integer from 0 to 9,007,199,254,740,991 (N16.5); `flags` is written only for an
  enum `[Flags]` marks (N16.4), and `inFlags` carries the same rows in its `lit` (D16.10).

  Each part `HttpSend` sends, a field, a header, a file part and a JSON member, carries `when`, a boolean: `true` on
  a part with no condition, and on a part a `When` guards the binding C# wrote before the request, `cond` of the
  condition over `true` and `false`, or the `and` of the enclosing binding and that `cond` under a nested `When`
  (N10.4). The browser leaves out each part whose `when` is false before `check` binds the argument, so the check,
  the send and the reply's `request` read the body without it; C# reads a guarded part's value under the same
  binding, and binds there the result of a method that value calls, so a value whose condition fails is never read
  and its method never called, and writes the check's entry of a guarded field as
  nothing there. A header the defaults configure carries the `cond` of the request's own header's binding over
  `false` and `true` (D9.12, D10.16).
- `SentEnum`, an enum a JSON body sends from a source (D9.13): `name`, the member's C# path; `path`, the wire names to
  it in the body's `value`; and `form`, its `JsonForm`, the rows C# writes from the held form to the form its endpoint
  binds, on net10 the request member's type under MVC's `JsonOptions` and on net48 its C# name. In its `guard` state
  the browser replaces the value at `path` by its rows, as the query's `enum` and `flags` read theirs, and leaves a
  member the body lacks or holds as null as it is; a held form no row lists stops the request, naming the member and
  its forms, so the check reads the held form as it reads a query's. The forms are closed:

  | Kind | Carries | Meaning |
  |------|---------|---------|
  | `enum` | `values`: a list of `JsonEnumValue` | the `sent` of the value whose `held` equals what the source holds |
  | `flags` | `values`: a list of `JsonFlagValue`, the largest `number` first | `Enum.ToString`'s split of what the source holds, as `flags` splits it; the `sent` of the values it takes, the smallest first, joined by ", " where each is a text, else the sum of their `number`s |
  | `list` | `item`: a `JsonForm`; `itemWhenNothing`: `empty` or `stop` | each item by `item`; an item that reads nothing or holds null is null or stops the request |

  A `JsonEnumValue` is its `held`, as `EnumValue`'s, and `sent`, the JSON its endpoint binds that value from; a
  `JsonFlagValue` is those and its `number`. A flags enum whose values its endpoint writes as texts and numbers apart is
  refused where the view renders. A literal enum is written in the endpoint's form where the view renders.
- `HttpResponse`, the reply a `request` binds in its routes and `chained` block (N10.2, N10.7, D10.23): `status`,
  `outcome`, `headers`, the headers of the answer the browser hands the page, lib.dom's `Headers`, whose `get` a `call`
  reads (N10.7), `request`, the members as the request sent them, `inputs`, the inputs it sent, each the binding name
  and the path it was sent under and the entry the inputs table held (D10.18), and `body`, absent for kind none and
  every HEAD route.
- `FormCheck`, the argument of `alis.form`'s `validate`: the registration's key, the body the request sends with its
  format and the inputs it read (D10.18), and the request's `FormPlace` (D16.5, N16.2). A check with no request reads
  its container's inputs as the body (N16.3).
- `FormPlace`, where a request's failures show (D16.13): the summary of its container, by the container's id, or the
  notice with the separator that joins the messages, a space. `alis.form`'s `showErrors` takes a `ValidationProblem`,
  the response's `inputs` and the `FormPlace`.

Their classes, each sealed with every field required, a union's cases named for their kind and their union, and
each choice a sealed class (`Alis.Reactive/RequestsAndResponses/HttpSend.cs`, `HttpResponse.cs`,
`Alis.Reactive/Validation/FormCheck.cs`, `FormPlace.cs`, `Alis.Reactive/InputsAndIds/SentInputs.cs`,
`Alis.Reactive/PathsAndWire/WireForms.cs`, `Alis.Reactive/ValuesAndSources/EvaluatedValue.cs`,
`Alis.Reactive/Schema/RequestChoices.cs`):
- `HttpSend`: `method` (a `RequestMethod`), `url` (`parts`, a list of `PathPart`, `text` with its `text` or `member`
  with its `name`, `value` and scalar `form`; and `query`, the URL's own), `query` (`fields`, a list of `SentField`,
  and `inputs`), `body` (a `SentBody`: `none`; `json` with its `value`, `guarded`, `enums` and `inputs`; `urlEncoded` with its
  `fields` and `inputs`; `multipart` with its `parts`, each a `field` with its `SentField` or a `file` with its
  `name`, `value` and `when`, and `inputs`; `text` and `file`, each with its `value` and `inputs`), `headers` (a list
  of `SentHeader`: `name`, `value`, scalar `form`, `when`),
  `antiforgery` (`none`, or `token` with its `value` and `place`, `header` or `field`,
  each with its `name`), `retry` (`none`, or `standard` with its `attempts` and `firstWaitMilliseconds`), `busy`
  (`none`, `page`, or `targets` with its `values`, each `missing` or `element` with its `id`, or `component` with its
  `id`, a `ValueRead` of its element's id), `respondedJson` and `contracts` (a list of `RequestContract`, `busy` or `notice`).
- `SentField`: `name`, its `path`, `value`, `form` (a wire form), `whenNothing` (`leave` or `empty`) and `when`.
  A `value` is a `ValueRead`, `nothing` or `held` with its `value`, so a value that reads nothing is apart from a
  held null; an evaluated value is a leaf the contract writes as `unknown`, since it holds the user's data, a
  `Date` or a `File`.
- `SentInputs`: `container` (`none`; `missing` with its `id`; or `captured` with its `id`, the `body` it sends, an
  evaluated value that holds what its inputs write and the hidden inputs inside its element (D9.15), and its
  `inputs`) and `individual`, a list of `missing` (with its `id` and `name`), `captured` (with its `input`) or
  `leftOut`, a named input whose condition failed, which C# writes as the `cond` of its binding over the lookup, so
  it is never looked up and is in neither the check's inputs nor the reply's. A `SentInput` is the `name` and the `path`
  it is sent under, past its container's `prefix` for an input of a container and the request member's for an `Input`
  (D14.8), its `entry`, the inputs table's `InputEntry`, its `id` and `binding`, its `sent`, the `InputSent` its
  binding's `sent` evaluates to where its plan joined the page, and its `binderMessage`, the binder's message for the
  member it is sent as: its binding's for an input of a container, and the request member's, which C# writes, for an
  `Input` (D16.7).
- `InputSent`, the form a request sends an input's value in (D9.10, D9.13): `field` with its `form`, a wire form with no
  `enum` or `flags` in it, `whenNothing` (`leave` or `empty`) and `whenBlank` (`send`, `leave` or `leaveUnlessAlone`); `enum` with its
  `form`, `enum`, `flags` or a `list` of one, `json`, its `JsonForm`, `whenNothing` and `whenBlank`; or `files`. The
  browser sends a captured input's value by it: `files` as the files it holds; a value that reads nothing by
  `whenNothing`; under `whenBlank` `leave`, a value that is the binding's `blank` is left out, since the form cannot
  write that start, an enum's that no value names or a date's or an instant's, which the `lit` holds as text; under
  `leaveUnlessAlone`, which C# writes for an input whose path holds a list index where it would write `leave` and where a
  null `blank` meets `whenNothing` `leave`, that value is left out the same way, and the container's capture stops where
  no other input writes a field of its item (D9.10); else by
  `form` in a query or form data, an item that reads nothing by its `itemWhenNothing`, and in a JSON body a `field` as
  held, a date or an instant as its wire text, and an `enum` by `json`.
- `GuardedMember`: `path`, the wire names to a JSON member a `When` guards or to a holder only such members fill
  that neither is nor holds a list position,
  and `when`, the `or` of their bindings for a holder; or to a member of a value type whose JSON converter writes its
  default as `null`, and `when`, that its read reads something (D9.10); the browser takes it out of the body's `value`
  where `when` is false (D10.16).
- The wire forms are the table's above: the scalar forms `text`, `number`, `boolean`, `date`, `instant`, `written`,
  `enum` and `flags`, each `enum` and `flags` with its `values`, and `list` with its scalar `item` and
  `itemWhenNothing` (`empty` or `stop`). An `EnumValue` is its `held` and `name`, a `FlagValue` those and its `number`.
- `HttpResponse`: `status`, `outcome` (an `HttpOutcome`), `headers` (lib.dom's `Headers`), `request`, `inputs` (a list of
  `SentInput`) and `body` (`none`; `json` with its `value`; `text` and `html`, each with its text `value`; `file` with its
  `ResponseFile`).
- `FormCheck`: `registration`, `body` (its `format`, a `BodyFormat`, and its `value`), `inputs` and `place`; `FormPlace`
  is its `destination`, `summary` with its `containerId` or `notice` with its `separator`.

The generator reaches each from the node that holds it, and a contract's
kinds are its own, never the grammar's. A part a condition guards (N10.4's `PartsGuard`) carries its `when`, and a
container's inputs take no condition (D10.16).

## Kinds

The kinds at the State SHA, 65fdf118d, and the proposed set. The today column cites each case line at
65fdf118d; the handler column names the one handler of the proposed set (S4). The diff is the rows whose
proposed column says `added`.

| Union | Kind | Today | Proposed | Handler | Why |
|-------|------|-------|----------|---------|-----|
| statement | set | `Alis.Reactive.Assets/runtime/grammar/execute.ts:25` | kept | the statement switch of `Alis.Reactive.Assets/runtime/grammar/execute.ts` | Q2 |
| statement | do | `Alis.Reactive.Assets/runtime/grammar/execute.ts:26` | kept | the statement switch of `Alis.Reactive.Assets/runtime/grammar/execute.ts` | Q4 |
| statement | let | `Alis.Reactive.Assets/runtime/grammar/execute.ts:27` | kept | the statement switch of `Alis.Reactive.Assets/runtime/grammar/execute.ts` | D8.8 |
| statement | if | `Alis.Reactive.Assets/runtime/grammar/execute.ts:28` | kept | the statement switch of `Alis.Reactive.Assets/runtime/grammar/execute.ts` | D8.6 |
| statement | all | `Alis.Reactive.Assets/runtime/grammar/execute.ts:29` | kept | the statement switch of `Alis.Reactive.Assets/runtime/grammar/execute.ts` | D10.10 |
| statement | try | `Alis.Reactive.Assets/runtime/grammar/execute.ts:30` | removed | | D10.23 |
| statement | stop | absent | added | the statement switch of `Alis.Reactive.Assets/runtime/grammar/execute.ts` | N4.1 |
| statement | listen | absent | added | the statement switch of `Alis.Reactive.Assets/runtime/grammar/execute.ts` | D12.8 |
| statement | request | absent | added | the statement switch of `Alis.Reactive.Assets/runtime/grammar/execute.ts` | D10.23 |
| expression | lit | `Alis.Reactive.Assets/runtime/grammar/evaluate.ts:27` | kept | the expression switch of `Alis.Reactive.Assets/runtime/grammar/evaluate.ts` | Q7 |
| expression | obj | `Alis.Reactive.Assets/runtime/grammar/evaluate.ts:28` | kept | the expression switch of `Alis.Reactive.Assets/runtime/grammar/evaluate.ts` | Q5 |
| expression | ref | `Alis.Reactive.Assets/runtime/grammar/evaluate.ts:29` | kept | the expression switch of `Alis.Reactive.Assets/runtime/grammar/evaluate.ts` | D8.8 |
| expression | get | `Alis.Reactive.Assets/runtime/grammar/evaluate.ts:30` | kept | the expression switch of `Alis.Reactive.Assets/runtime/grammar/evaluate.ts` | Q2 |
| expression | as | `Alis.Reactive.Assets/runtime/grammar/evaluate.ts:31` | kept | the expression switch of `Alis.Reactive.Assets/runtime/grammar/evaluate.ts` | D3.2 |
| expression | call | `Alis.Reactive.Assets/runtime/grammar/evaluate.ts:32` | kept | the expression switch of `Alis.Reactive.Assets/runtime/grammar/evaluate.ts` | Q2 |
| expression | fn | `Alis.Reactive.Assets/runtime/grammar/evaluate.ts:33` | kept | the expression switch of `Alis.Reactive.Assets/runtime/grammar/evaluate.ts` | Q6 |
| expression | record | `Alis.Reactive.Assets/runtime/grammar/evaluate.ts:34` | kept | the expression switch of `Alis.Reactive.Assets/runtime/grammar/evaluate.ts` | D7.4 |
| expression | list | `Alis.Reactive.Assets/runtime/grammar/evaluate.ts:35` | kept | the expression switch of `Alis.Reactive.Assets/runtime/grammar/evaluate.ts` | N7.2 |
| expression | op | `Alis.Reactive.Assets/runtime/grammar/evaluate.ts:36` | kept | the expression switch of `Alis.Reactive.Assets/runtime/grammar/evaluate.ts` | Q8 |
| expression | data | absent | added | the expression switch of `Alis.Reactive.Assets/runtime/grammar/evaluate.ts` | D4.2 |
| absence | start | absent | added | the absence switch of the data read in `Alis.Reactive.Assets/runtime/grammar/evaluate.ts` | D4.2 |
| absence | nothing | absent | added | the absence switch of the data read in `Alis.Reactive.Assets/runtime/grammar/evaluate.ts` | D4.2 |
| absence | unbound | absent | added | the absence switch of the data read in `Alis.Reactive.Assets/runtime/grammar/evaluate.ts` | D4.2 |
| expression | signal | absent | added | the expression switch of `Alis.Reactive.Assets/runtime/grammar/evaluate.ts` | D17.11 |
| expression | answer | absent | added | the expression switch of `Alis.Reactive.Assets/runtime/grammar/evaluate.ts` | D17.12 |
| shape | string | `Alis.Reactive.Assets/runtime/grammar/shape.ts:17`, `Alis.Reactive.Assets/runtime/grammar/shape.ts:34` | kept | the conversion switch of `Alis.Reactive.Assets/runtime/grammar/shape.ts` | D3.6 |
| shape | number | `Alis.Reactive.Assets/runtime/grammar/shape.ts:18`, `Alis.Reactive.Assets/runtime/grammar/shape.ts:36` | kept | the conversion switch of `Alis.Reactive.Assets/runtime/grammar/shape.ts` | D3.11 |
| shape | boolean | `Alis.Reactive.Assets/runtime/grammar/shape.ts:19`, `Alis.Reactive.Assets/runtime/grammar/shape.ts:37` | kept | the conversion switch of `Alis.Reactive.Assets/runtime/grammar/shape.ts` | D3.6 |
| shape | date | `Alis.Reactive.Assets/runtime/grammar/shape.ts:20`, `Alis.Reactive.Assets/runtime/grammar/shape.ts:38` | kept | the conversion switch of `Alis.Reactive.Assets/runtime/grammar/shape.ts` | D3.6 |
| shape | instant | `Alis.Reactive.Assets/runtime/grammar/shape.ts:21`, `Alis.Reactive.Assets/runtime/grammar/shape.ts:39` | kept | the conversion switch of `Alis.Reactive.Assets/runtime/grammar/shape.ts` | D3.6 |
| shape | array | `Alis.Reactive.Assets/runtime/grammar/shape.ts:22`, `Alis.Reactive.Assets/runtime/grammar/shape.ts:40` | kept | the conversion switch of `Alis.Reactive.Assets/runtime/grammar/shape.ts` | D3.6 |
| shape | object | `Alis.Reactive.Assets/runtime/grammar/shape.ts:23`, `Alis.Reactive.Assets/runtime/grammar/shape.ts:41` | kept | the conversion switch of `Alis.Reactive.Assets/runtime/grammar/shape.ts` | D3.6 |
| shape | nullable | `Alis.Reactive.Assets/runtime/grammar/shape.ts:24`, `Alis.Reactive.Assets/runtime/grammar/shape.ts:42` | kept | the conversion switch of `Alis.Reactive.Assets/runtime/grammar/shape.ts` | D3.6 |
| shape | any | `Alis.Reactive.Assets/runtime/grammar/shape.ts:25`, `Alis.Reactive.Assets/runtime/grammar/shape.ts:35` | kept | the conversion switch of `Alis.Reactive.Assets/runtime/grammar/shape.ts` | D3.6 |
| shape | file | absent | added | the conversion switch of `Alis.Reactive.Assets/runtime/grammar/shape.ts` | N3.2 |
| shape | enum | absent | added | the conversion switch of `Alis.Reactive.Assets/runtime/grammar/shape.ts` | D7.7 |
| path step | each | absent | added | the path walk of the form plugin, `Alis.Reactive.Assets/runtime/plugins/form/form.ts` | N1.1 |
| object locator | element | `Alis.Reactive.Assets/runtime/objects/plan-objects.ts:16`, `Alis.Reactive.Assets/runtime/objects/plan-objects.ts:29` | kept | the one locator switch of `Alis.Reactive.Assets/runtime/objects/plan-objects.ts` | G1 |
| object locator | plugin | `Alis.Reactive.Assets/runtime/objects/plan-objects.ts:15`, `Alis.Reactive.Assets/runtime/objects/plan-objects.ts:28` | kept | the one locator switch of `Alis.Reactive.Assets/runtime/objects/plan-objects.ts` | G1 |
| vendor listening | method | `Alis.Reactive.Assets/runtime/objects/vendor-driver.ts:30` | kept | the listening switch of `Alis.Reactive.Assets/runtime/objects/vendor-driver.ts` | Q17 |
| vendor listening | assignment | `Alis.Reactive.Assets/runtime/objects/vendor-driver.ts:31` | kept | the listening switch of `Alis.Reactive.Assets/runtime/objects/vendor-driver.ts` | Q17 |
| vendor listening | returned | absent | added | the listening switch of `Alis.Reactive.Assets/runtime/objects/vendor-driver.ts` | D17.3 |
| listen release | living | absent | added | the release switch of `Alis.Reactive.Assets/runtime/objects/vendor-driver.ts` | D12.8 |
| listen release | held | absent | added | the release switch of `Alis.Reactive.Assets/runtime/objects/vendor-driver.ts` | D12.8 |
| listen release | located | absent | added | the release switch of `Alis.Reactive.Assets/runtime/objects/vendor-driver.ts` | D12.8 |
| plugin data | none | `Alis.Reactive.Assets/runtime/plans/start.ts:38` | kept | none | S4 |
| plugin data | hub | `Alis.Reactive.Assets/runtime/plans/start.ts:39` | kept | the plugin the plan names, `alis.hub` | D12.6 |
| plugin data | model | `Alis.Reactive.Assets/runtime/plans/start.ts:39` | kept | the plugin the plan names, `alis.model` | D13.2 |
| plugin data | form | `Alis.Reactive.Assets/runtime/plans/start.ts:39` | kept | the plugin the plan names, `alis.form` | N16.2 |
| plugin data | stream | absent | added | the plugin the plan names, `alis.stream` | N21.3 |
| time zone | clock | absent | added | the zone switch of `Alis.Reactive.Assets/runtime/grammar/shape.ts` | D3.12 |
| time zone | zone | absent | added | the zone switch of `Alis.Reactive.Assets/runtime/grammar/shape.ts` | N3.5 |
| trace | off | absent | added | the trace switch of `Alis.Reactive.Assets/runtime/diagnostics/trace.ts` | D20.1 |
| trace | on | absent | added | the trace switch of `Alis.Reactive.Assets/runtime/diagnostics/trace.ts` | D20.1 |

Today 33 kinds, proposed 53: twenty-one added, one removed (`try`, whose `finally` a `request`'s layers carry).

Today, each shape has two handlers: the conversion switch and the switch that picks a default by shape, `bound`
(`Alis.Reactive.Assets/runtime/grammar/shape.ts:31-45`). That second switch leaves, because the browser chooses
no default by shape: C# writes the blank into each input's binding (D3.6, N3.3).

Each object locator has two switches, the object at `Alis.Reactive.Assets/runtime/objects/plan-objects.ts:14-18`
and the subscription at `:27-31`. They become one switch that returns the locator's driver, its object and its
subscription, so a locator kind is one handler (G1).

## Fields that change

The diff beyond the kinds, each with the decision that makes it:

- every `IReadOnlyList<string>` path, and `InputBinding.body`'s `BodyStep`, become path steps (N1.1);
- `Handler` gains `payload`, a path into the listener's arguments (D17.4), and `policy` (N11.1);
- `Vendor.objectPath` becomes `Vendor.locate`, a `fn` of the element (D17.3, N17.6);
- `answer` is the function a vendor calls for an answer, a value wherever a value goes, set into a property or
  passed as an argument (D17.12);
- `Vendor.payload` leaves (D17.4);
- `InputBinding` gains `message` (D16.13), its `value`, `shape` and `list` become `converted` and `blank` (N3.3), and it
  gains `sent`, whose value is the contract `InputSent` (N9.10);
- `FormPluginData` becomes one `Registration`, keyed by validator and rule set and by no element; its `summary` and
  `live` move to `model`'s `containers` as `Container`; and `FormField`'s `items` and `value` functions leave (D16.2,
  D14.8, D16.14);
- `PlanDocument` gains `culture` (N3.4), `timeZone` (N3.5) and `trace` (Q20), and `version` becomes 7;
- `number` gains `of`, `text`, `overflow`, `least`, `most`, `precision` and `binder` (D3.11);
- `BoundScalar` gains `past`, the message's end for a whole number past its shape's bounds (D3.11), and leaves the
  `Registration` as `BinderMessage`, which `InputBinding` and `SentInput` carry, so every bound path holds its message
  (D16.7);
- `Registration` gains `whiteSpace` (D16.5);
- `string` gains `date` and `negativeZero`, `instant` gains `from`, and each `object` field gains `nothing` beside its `shape` (D3.4, D3.11, D3.12, D3.13);
- the shapes gain `enum`, whose rows map an enum from the form its source holds it in to the form a live object holds (D7.7, the owner,
  2026-11-17);
- the operator set loses four conversions (N3.1), `truthy`, whose writers `Truthy` and `Falsy` are refused (M3.D1), and
  `order`, which compared whatever came (D6.13); it gains `nullableValue` (D6.14), `nonNull` (D6.16), `compareNumbers`,
  `compareOrdinal`, `compareBooleans` and `compareCulture` (D6.13), the text operators `trim`, `trimStart`, `trimEnd`,
  `upperInvariant`, `lowerInvariant`, `upper`, `lower`, `upperTurkic`, `lowerTurkic`, `contains`, `startsWith`,
  `endsWith` and `nullOrEmpty` (D6.5), `includes` (D6.6), `sumInt`, `sumDouble` and `sumDecimal` (D6.11), `eqDecimal`
  (D6.12), the six date keys `dateKey`, `wallKey`, `instantKey`, `dayKey`, `timeKey` and `spanKey` (D6.12), the
  seven date parts `year`, `month`, `day`, `hour`, `minute`, `second` and `dayOfWeek` (D6.5) and the five checks
  `emailAddress`, `creditCard`, `url`, `precisionScale` and `inFlags` (D16.10);
- `let` gains `binds`, `line` or `read`, so a term's own method call runs where its read is reached (D4.7);
- `if` holds one `when` and its `then` in place of `arms`, and an `ElseIf` nests in `else` with its condition's results
  (D8.7), so `Arm` leaves;
- `try` leaves and `request` joins the statements (D10.23): `HttpSend` becomes a `request`'s `send` value, the body
  kind each route decodes moves from `HttpSend` to the route, and `HttpSend` gains `contracts` (D10.21);
- `HttpSend`'s methods become six and its bodies six formats, and it gains `antiforgery` and `busy`; its `retry`
  takes the defaults' numbers only (D9.3, D9.21, D9.22, D10.14, D10.21);
- `HttpResponse` gains `headers`, `request` and `inputs` (N10.7, D10.18), and `FormPlace` joins `FormCheck` (D16.13);
- `HttpSend`'s wire forms gain `enum` and `flags`, and a list's `item` is a scalar form in place of a kind's text (D9.13,
  N16.4);
- the `json` body gains `enums`, each a `SentEnum` whose `JsonForm` is `enum`, `flags` or `list` (D9.13, the owner,
  2026-11-16);
- plugin data `hub` and `stream` gain `offer` (D21.11), and `hub` gains `waits` (D21.13) and `client` (D21.1).
