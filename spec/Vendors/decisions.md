# Decisions: Vendors

Module 12 of `spec/CLAUDE.md`, which names every decisions file. A new entry is written at the top. Each entry dated
2026-12-02 or before stands word for word as `spec/CLAUDE.md` held it at 261fe87bc, in the order it had there; where
one says "above", "below", "here", "this file" or "this section", it means that file as it stood then.

- Chosen within the owner's yes, 2026-11-07, POC 14: a declaration's unsubscribe is looked up with its subscribe when
  its handler starts, and a handler whose object lacks it, or whose returned subscribe gives back no remover, does not
  start (the second's listener runs nothing), since no release could remove what it added. Plans start in the order
  the page holds their scripts. A slot announces the unmount of its content whether or not a plan gave it an owner
  (D12.3). `HttpSend` is a literal in the POC, which has no `record` node. Chosen within the owner's yes, 2026-11-09,
  gate 1's P13: the build checks the same listening members against the declaration's type wherever it reads the
  listening (a vendor or `EventListening` in the declaration's own compilation, its names constants); a vendor a
  referenced assembly defines is checked by that assembly's build, and on another build's declaration, as one computed
  at run time, it is met where a handler starts (D17.5, X17.45).
- Chosen within the owner's yes, 2026-11-07, POC 15b-iii: a `Component` is an `EventedObject`, whose listening is its
  vendor's; an `EventedObject` declares its `EventListening` by overriding its listening (14d took it in the
  constructor), so neither holds a nullable. A listen on a component a payload hands over is removed at release only
  while the element it held when it listened still holds it where the vendor's `locate` finds it, the rule a handler's
  release follows; the vendor names where its object holds its element with an element path. Refused where the view
  renders: a listen on one whose vendor names no element path. Chosen within the owner's yes, 2026-11-09, gate 1's P5,
  answering 14a-i's flag (3): a listen on a component reached by its element's id is the door a slot's plan has to a
  component the page rendered, released by the element it reached, so its vendor needs no element path (D12.8).
- Chosen within the owner's yes, 2026-11-07, unit 16a: a declaration's value type is checked against its vendor's
  TypeScript at build (ALIS037, the type check, which POC 16a numbered ALIS025, the override analyzer's id, D17.5), the rule
  `spec/Core/DESIGN.md` states for a payload ("The member's C# type is the API's value type") and the analyzer
  checked only for null: a property's value, both ways, a method's result, awaited or
  not, and the data past them member by member by their JSON names. The closed set: text (string, char, Guid, an
  enum whose type carries a string converter, and on net10 DateOnly and TimeOnly, by gate 1's P9), a number (the
  numeric types, any other enum, by gate 1's P8), a boolean, a
  date (DateTime, DateTimeOffset, read from text too, since data carries a date as text), a list of these, and an
  object whose members the vendor's type declares, or takes through a string index signature as the index's type. A
  member
  the vendor's type declares and the data lacks reads its start (D4.2 unchanged); a member it does not declare is
  refused, on the declaration's line, with its path. The vendor's untyped shapes (any, unknown, object, Object) take
  any type. Refused, each a gap to name: a member that holds a promise, a function, nothing, or more than one kind
  of value. A component reached where its vendor hands a base of the type it mirrors is refused on the reaching line
  (ALIS021). Chosen within the owner's yes, 2026-11-09, gate 1's P12: a method's arguments, a callback's answer, a
  listener's argument at a position and the result of a call of the object itself are checked against the same
  contract, built in the rewrite's analyzer unit (D17.5, X17.40 to X17.42).
- Chosen within the owner's yes, 2026-11-07: after a failed post, a component's typed starting value is the model's
  value as the action leaves it, not the text the browser sent, on both hosts: net10 keeps no typed form of an
  attempted value, MVC 5 converts one only by a `System.Type`, and a typed component shows what the server decided;
  a text box keeps MVC's attempted text (D17.13).
  The owner can overrule it.
- Chosen within the owner's yes, 2026-11-07: the vendor contract (D17.5) is a table of every type each module of the
  app's TypeScript program declares, written by an MSBuild target into obj/ before CoreCompile and never committed,
  because lib.dom alone holds 60,695 members and a stale committed copy could compile green. A component or plugin
  declaration names its type with `[Mirrors(module, type)]`; nullability follows variance (what the member reads fits
  the C# type, what the C# type writes fits the member); a drift a browser test arranges on purpose carries
  `SuppressMessage` naming the test. The owner can overrule it. Chosen within the owner's yes, 2026-11-09, gate 1's
  P11: a member's JSDoc `@default null` is part of its API, so the contract reads the member as holding null and cites
  the tag's d.ts file and line, and a `T?` declaration of it (NumericTextBox's `value: number`) needs no suppression;
  the suppression set stays the one above (D5.3, D17.5, X17.44).
- Chosen within the owner's yes, 2026-11-07: a declaration a root reaches is checked at the type the vendor's API gives
  what reaches it, with no attribute of its own (D17.5, X17.29). A drift is cured where the vendor's types under-state
  what it hands (the current pump typed `InfusionPump<PumpChannel>`), and suppressed naming its test only where a
  browser test arranges it (an older build's bed or alarm). A positional door on a declaration no listener or callback
  hands is refused at the build, not first where the view renders (X17.30). Root checks stay live and reached checks
  run at the compilation's end. The owner can overrule it. Chosen within the owner's yes, 2026-11-09, gate 1's P10: a
  callable property typed by an alias with one type parameter its own type does not name, whose function types its
  first parameter `any`, hands that type argument as its listener's first parameter, read from the declared type node,
  so Syncfusion's `EmitType<ChangeEventArgs>` hands `ChangeEventArgs` (D17.5, X17.43).
- The lead, 2026-11-12, declaring N17.5, the argument kind that hands a declared method the abort signal of its
  block (D17.11), which NativeConfirm's ask and FusionConfirm's need (M25.N4, M23.F2). No line gives its form, and
  neither `spec/api`, the POC, main nor the redesign compiles one: a search of each one's C# for a signal argument
  found none. By G13 the form is the owner's before U8 builds it, so U3 declares the lead's proposal as a
  signature: `AbortSignal()`, an `Arg` among a declaration's argument kinds beside `Answer`, `Fixed` and `Pass`,
  named for lib.dom's type the method receives. A declaration lists it among its method's arguments where the
  method takes the signal, and a view passes nothing for it. The cost of another form: one line in each
  declaration that lists it. The owner approved it, 2026-11-26.
