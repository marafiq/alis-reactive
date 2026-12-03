# Decisions: Declarations

Module 11 of `spec/CLAUDE.md`, which names every decisions file. A new entry is written at the top. Each entry dated
2026-12-02 or before stands word for word as `spec/CLAUDE.md` held it at 261fe87bc, in the order it had there; where
one says "above", "below", "here", "this file" or "this section", it means that file as it stood then.

- The owner, 2026-11-26 (verbatim in `spec/NOTES.md`): one door for each list operation. An object JavaScript iterates
  declares its iterator under a member it names, `Items`, by `LiveIterator<TItem>()` or `DataIterator<TItem>()`, and the
  list operations run on that member (`Children.Items.Count()`). the Iterables class's 27 forwarders and the
  interfaces ILiveIterable and IDataIterable leave, replacing the lead's form of 2026-11-13 (D5.13, N5.7).
- The owner, 2026-11-06: any JavaScript API can return a promise, so sync and async are decided by the
  declaration, never by what the browser finds.
- The owner, 2026-11-06: "when we onboard a component, we onboard the typed API exactly what that component has. So if the typed
  API is not available, then how would you even call via framework?" A declaration mirrors the typed API member for member, on
  every live object whatever holds it, a payload included: presence and nullability come from that API (D5.3).
- The owner, 2026-11-06: "Object which collide with the built-in C# object." No door takes the name of a .NET type:
  `LiveObject<T>()` and its list form replace `Object<T>()` and `Objects<T>()` (N5.5), since a member named
  `Object` on `JsObject` shadows `System.Object` in every declaration. CA1720 refused it in the POC's build
  (latest-recommended analysis, warnings as errors).
- Chosen within the owner's yes, 2026-11-07, POC 14d: a `listen` block reads the bindings of the blocks around it, and binds
  its payload and arguments under names of its own; a write to the payload of the event around it is refused where the
  view renders, and so is a listen on an object declared optional or nullable. An object whose events a pipeline listens
  to is an `EventedObject`, which declares its `EventListening` (once named PluginEvents: one name for one concept with two
  holders), so a listen on an object that declares no listening does not compile. The forms are gate 2's.
- The owner, 2026-11-07, walking the SDK map and a native input: "please take my input about keeping the quality high, as we
  have to onboard 100 of components". Onboarding is judged as one of hundreds: a rough edge in a declaration is
  repeated in every component that meets it. Approved on the walk: a payload, and what it holds, nests in its component's
  class as that event's own slice, and two events that hand the same shape each declare it ("as payloads grow in their
  own way so duplication is fine there"); a component an event hands stays its own class. The walk's findings (where a
  reached declaration's error lands, a handler's way to its own component, a text's length in a view, the id string a
  view repeats, `name:`'s null) are in `spec/NOTES.md`, 2026-11-07, each for gate 2.
- Chosen within the owner's yes, 2026-11-07, reversing D7.3's `OrNull()` at a struct's set on a new fact (the contract
  makes every `T | null` member a `T?`, and the POC's census broke 178 writes): a set on `Property<T?>` or
  `WriteOnly<T?>` takes a `T` source as C# assignment does (`NullableWrites`, N7.6), a door added to the public surface.
  Its cost: it is an extension in `Alis.Reactive.Components`, and a view that does not import it meets a bare CS1503.
  The owner can overrule it.
- Chosen within the owner's yes, 2026-11-07: presence is the member's mark, not its holder's (D5.3). An optional member
  that its holder lacks or holds as undefined is absent, since TypeScript's `?` admits both (a class field compiled to
  ES2022 holds undefined): it reads nothing, a call of it runs nothing, and a write sets it. An optional member of a
  live object declared neither optional nor nullable stops when that object holds nothing, as any member of it does.
  The plan's read presence is two halves, the holder and the member, so it gains `optionalMember` beside `optional`.
  The owner can overrule it.
- Chosen within the owner's yes, 2026-11-07: a live object a member holds or a method returns, which its API types
  `T | null` or `T | undefined`, is declared `nullable: true`, and its members read nothing while it holds nothing.
  ALIS019 refuses the declaration without it, by variance as a value's nullability (a `nullable: true` the API does not
  need is allowed). `optional:` and `nullable:` are named arguments in the POC, and their form goes to gate 2 with
  N5.4's. The owner can overrule it.
- Chosen within the owner's yes, 2026-11-07: a declaration door is the body of the property or method it declares
  (ALIS023), and the arguments the build reads are constants (ALIS024). A public member that returns a private
  member's door is not refused: the private member declares its own JavaScript name, which only the contract checks,
  on roots and reached types, and ALIS016 then points at the private member. The owner can overrule it.
- The lead, 2026-11-13, declaring N5.7's iterator with M5.N3's `ElementChildren` and M5.N4's `ChildElement`, designed
  by a Fable agent at xhigh (N5.7-FABLE.md of the handoff folder) and decided from its answer read at the source.
  D5.13, N5.7 and M5.F1's proposed sentences write the view's half, the object taking the list operations beside its
  own members (`Children.Count()`), so by G13 that is the form. No line wrote the declaration's half, and U3 declares
  the lead's proposal as signatures: `LiveIterator<TItem>()` and `DataIterator<TItem>()`, protected on `JsObject` and
  taking no name, since the member is always the iterator; ILiveIterable and IDataIterable, which an
  iterable implements with the door as its body; and the nine operations of `LiveObjects<TItem>` and the eighteen of
  `DataLists` as extensions of them in the Iterables class, each the operation over the items, so the build binds each to the
  one it forwards and its docs are that one's. A live object that iterates and is no collection declares the door
  under a member it names. M5.F1's class count is reworded to the ordinal `StartsWith`, the overload the translated
  members' table takes. Two things wait for the owner: the form, against the smaller one the agent names,
  `Children.Items.Count()`, two doors and no forwarder with D5.13's clause reworded; and an operation D6.2 gains
  later, which needs its forwarder where no compiler asks for one. X6.56's lunch seating and M5.X2's table support
  stand on the residents screen, each test red, a Fable agent's work at xhigh landed from the source with one model
  member no seat set removed. No seed member carries a seat, so each page renders what its own model holds. The lunch
  seating's opposite case is a plugin of the page's own whose list member declares a data iterator over a paged
  result, its script U13's, and the page sets the result's count before the step that counts its items, so a test
  reads the stop at the count and not at the plugin's lookup. The residents screen gains a scripted layout of its own,
  as the record screen's.
- The lead, 2026-11-15, landing U12's results (D4.7, D5.11, D8.7), from Codex's consult and build read at the source:
  a result read once, by the call of a result that binds `read` just after it, binds `read` too, so
  `Echo(Total())` under an `Or` calls neither unless the term is reached; a result's binding is decided once its
  handler closes, every chain folded; a result's scope is read from the handler's final statements by its one `ref`,
  so another plan's `result1` is refused where it is read. The owner can overrule it.
