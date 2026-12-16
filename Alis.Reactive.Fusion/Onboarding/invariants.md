# The onboarding invariants

Each line below the title is the name of the test in `generate.test.ts` that holds it, and that file's last test fails
when a line here and a test there differ. The lines under the last heading are held by a run, named beside them.

## Which members get a door?

- A member EJ2 marks @hidden, @private or @deprecated, or a member of `PLUMBING`, gets no door and a coverage line that names why, a mark on a class hiding its base's member of that name.
- A member the probe saw reads null where its declaration reads null, as one EJ2 declares unknown or any does, though the probe saw no null.
- A member the probe saw keeps its door where EJ2 declares it public on its declared owner, on a class of its object's recorded chain or on an object type the last property of a chain's recorded path declares, each property of the path public and not @hidden on a type the step before it names, or where its object was recorded plain and is typed as no EJ2 class; it gets none where that declaration is @hidden or none stands.
- A name that clashes with a declaration door takes the suffix `Value` and writes its JavaScript name.
- A JavaScript name is written when camel case of the C# name differs from it.
- The shared DataManager gets no door on a component.
- A slice that names a hand part has its class written partial, so a hand part beside it declares what EJ2 does not.

## What type does a value take?

- A number is an int when its name counts or indexes, and a double otherwise.
- Two or more string literals are an enum named by EJ2's alias, else by the member.
- Two unions that would share an enum name are told apart by their owner, never by a number.
- Two literals of one union that would name one enum member each keep one, the literal that sorts first by that name and the other by its own spelling, or the generator stops and names both.
- Two members of one record that would share a C# name each keep one, the member that sorts first by that name and the other by its own spelling.
- A TypeScript enum is an enum named by the slice and the enum.
- A member that reads null takes a nullable type, and one that refuses a null write is read only.
- A union of scalars with a string is written once per branch, a date's named Date, and a branch with no form of its own gets a coverage line that names it.
- A payload member EJ2 types as a union keeps a door per branch when the probe saw more than one kind.
- Untyped data is the caller's rows under a `ROWS` name as a property and an argument, and as any return.
- A member EJ2 types as one row or a list of them gets a door for each, the list's named with Rows.
- A type EJ2 marks @hidden with a method or a function member gets no live mirror, and one of plain data keeps its record and its mirror.
- An untyped member the probe did not observe gets no door.
- A member that holds a promise has no door.
- A null write the types refuse needs the slice to name it and the probe to see it kept.
- A summary is the first sentence of EJ2's text, escaped.
- A name that is no C# identifier gets no door.
- A member the slice names under `files` that EJ2 types Blob or File reads as the core's BrowserFile, nullable where EJ2 declares another branch beside it, and one EJ2 types neither is refused.

## What does an object become?

- An object a component holds is a nested mirror of its type, read as a live object.
- A union of DOM event types is one mirror of Event holding the closed list.
- A union of one enum's members is that enum, and a list of string literals a list of an enum.
- A written enum member resolves through the enum its own type refers to, so two packages that each declare an enum of one name each keep their own.
- A list EJ2 writes as text is a list of its type.
- A list of lists has no door, and its coverage line names it.
- A union of two forms is a door for each, the second named by its form: Number, Boolean, Date, List, Element, Elements, Object or Objects.
- A union of two forms the probe saw hold one of, on its class or along a payload path that reaches its class, reads that form alone where what it saw names one form: the other is written only, or has no door where it cannot be written.
- A nested object is mirrored at any depth, each type once.
- A member the probe saw in a payload EJ2 types as a union of objects takes the object type a branch declares for it.
- A member EJ2 types as one scalar that the probe saw hold an object or an element reads what the probe saw, as a member EJ2's type lacks does.
- A member or argument under a ROWS name that EJ2 types as its component's fields model holds the caller's row, as an untyped one does.
- EJ2's Record of string keys reads as the untyped object it is, so under a ROWS name it holds the caller's row.
- A string member whose declared text joins string with one EJ2 enum, or with the literals of the one union its declaration names, is that enum.
- A string member whose declared text joins string with a union of literals reads the union its own declaration names, so two packages that each declare a union of one name each keep their own.
- A DOM element mirror reads nodeName and nodeType, as a page that walks ancestors to the document reads them.
- An object type of only an index signature whose values are a scalar is a dictionary of that scalar.
- A union member's object branch of plain data is written as its record, as each branch of a union of scalars is written.
- A member under a ROWS name holds the caller's row where EJ2 declares its fields model or the probe saw that row beside another object, and the object the probe saw where it saw only that.
- A live member whose type a method of the component takes is also read as a source, so a page passes it: its door is the member's name with Source, nullable where the member reads null.
- A parameter EJ2 declares with null takes the nullable form, as does an object one EJ2 marks optional, so a source that reads null passes to it; an optional value keeps its type, its omission being the shorter overload.
- An argument's DOM event branches are one mirror of Event, as a member's are, never a record, so an event a payload holds passes to a method that takes one.
- A member the slice names under valueTyped holds the component's value type.
- A record member whose EJ2 name is no C# identifier is left out, and a required one leaves its type no record.
- A record member left out, as @hidden, @deprecated, no C# identifier or an optional member no record form holds, gets a coverage line under its record that names why.
- A class takes its EJ2 type's name in PascalCase, and its Mirrors keeps EJ2's.
- A type EJ2 also names by an alias takes its declaration's name, a type only a file-local alias names is read as the anonymous type it is, and a type only an exported alias names takes the alias's.
- A type EJ2 declares twice under one name in one module gets no mirror, and a member or a payload that holds it gets no door.
- The input names a readable door and an event door of the component, or the generator stops.
- A root whose EJ2 module the vendor contract does not import is refused, naming the import line that adds it.
- An input value EJ2 types as a union of scalars takes the type the probe read.
- A member the probe saw hold null reads null, though EJ2 types it without null.
- A live object member EJ2 declares that the probe saw absent from an object it recorded reads nullable, as one the probe saw hold null does, and a value member it saw absent keeps its type.
- A row that reads null and refuses a null write is read-only, like a value.
- An EJ2 model object is read by its properties, never by EJ2's plumbing around them.
- Two members of one class never share a C# name: the generator stops and names both.
- The probe removes EJ2's license notice alone, never an element EJ2 renders, a fixed one among them.
- The probe page removes EJ2's license notice each time EJ2 adds it, for the page's whole life, so a notice a later component adds never takes the pointer from the subject.
- A DOM element is a mirror of its DOM type holding only the closed list.
- A member EJ2 types as a union of DOM elements is one mirror of HTMLElement holding the closed list.
- A class name that clashes takes `Object`, then its EJ2 module, never a number.
- A class name that names a type a slice writes takes `Object`, as a clash does.
- A record name that clashes takes its EJ2 module, never a number.
- A plain-data argument or return is a record the page builds, and a member of that type stays a live mirror.
- An object argument that is not plain data is a typed source, never a live handle.
- A method the probe saw return its receiver is read as a value.
- A method whose sample call threw in the probe gets no door.
- A generic component reads its held value as `TValue` and keeps value-free types in a non-generic twin.

## What does a method become?

- A method writes one overload per usable branch and per optional arity.
- A method EJ2 types as returning a promise uses `MethodAsync`.
- An async return keeps values, row lists and records, and never a single untyped row.
- A parameter that names fields takes one `Field`, never a list of strings.
- The slice names an untyped or a union return's EJ2 type under `returns`.
- The slice states an enum for a string parameter under `literals`, from EJ2's own table.
- The slice pins a trailing parameter under `fixed`, and the door no longer takes it.
- A method the probe saw answer null or undefined returns its scalar's nullable form.

## What do events, callbacks and templates become?

- An event's payload is its named type, else what the probe saw, else no door.
- An event door never takes optional.
- An event gets a door on the component and on a nested object whose class extends EJ2's Component, written as an EventedObject that listens by its callback properties, with the payload type EJ2 names and the component's plumbing, and an event of any other nested object a coverage line that names why.
- An event the slice names under `unheard`, one a page never hears, gets no door and a coverage line that carries the slice's reason.
- An event the slice names under `hand`, one whose door the slice's hand part declares, gets no generated door and a coverage line that carries the slice's reason.
- An event the slice names under `inPlaceOf`, one EJ2 raises in place of another while its own property holds a handler, is probed on pages that do not listen to the other, so each of the pair is seen raised, and both doors' docs say that a page listening to it hears no other.
- A callback that answers with a promise gets no door.
- A function that answers a value is a callback when its argument and answer have one type each.
- A template is text, and a callback once the probe saw it called, whose summary says EJ2 renders its answer as HTML.
- A Function is a template only beside a string or under a Template name.
- A function type taking only a rest of unknown and answering unknown is a Function, and one taking a typed parameter stays a callback.
- An event whose argument is a DOM event takes the DOM event's mirror.

## What does the probe record?

- The probe fills a payload member EJ2's type lacks, and a seeded row overrides EJ2's type.
- A payload value holding every key of a seeded row is a row, edited or not and with EJ2's own keys beside them or not, and a list of them is rows.
- A value whose key holds value and equals a value the component held is `TValue`.
- An event or template the probe saw no call of needs its reason under `unraisable` or `unheard`, and a reason for one it saw, or a name under both, is refused.
- An object deeper than two levels is recorded as an object with no members.
- The probe marks an object plain only when its prototype is Object's or null, records each constructor along any other object's prototype chain by the name `window.ej` exports it under, else by the first path of EJ2 model properties, in the order of their keys, from the probed component to an instance of it, so the generator finds its declaration through the type that path declares, else as unexported, and records a mirror plain only when every object it saw there was, with each chain it saw there once.
- The probe calls each method the generator declares on the root as a zero-argument MethodResult of a scalar, and no other.
- The probe records each method that answered null or undefined once, in the order of its name, as an answers-null row.
- The probe records a value that is the browser's File as a file, and a member it saw hold one reads as the core's BrowserFile.
- A member the slice names under `files` needs the probe to see it hold a File, and a name it saw hold none is refused.
- A record opens with the EJ2 version the probe page loaded, and one whose version is not the pinned one is refused, naming both.
- A run refuses each of its slices while the EJ2 installed is not the pinned one, naming both.
- A gesture that throws ends the page that probes one event or template alone, and fails the probe anywhere else, naming the slice and the gesture.
- A call the page raises from a timer after a gesture is recorded: a gesture ends once the calls the probe saw have not grown for 1000 ms, read every 50 ms, and a page whose calls still grow 10000 ms after it is refused by their names.
- A gesture's every wait on its page, for an element to show or for a page event such as a file chooser, ends on its condition, for at most 10000 ms, the probe's settle bound, and the gesture ends once the event it is named for is recorded, for at most 10000 ms, and then once the calls the probe saw stop growing, so an event its gesture raises after more than 1000 ms of quiet is recorded.
- The probe page answers an upload posted to its own address at once with 200 and no body, as a server that took the file, and one sent to the held address through the network after a hold, so the browser reports its progress and a gesture acts on it in flight, and refuses every request but its own page, a stylesheet and those uploads.
- The probe page serves the folder of a pinned package a slice's resources name at the url they state, to the page and to its workers, and refuses every other request but its own page, a stylesheet and its uploads.
- A member EJ2 names with a capital beside one it names in camelCase that differs only by that capital gets no door, since a door reaches the camelCase of its C# name, and a coverage line that names why.
- A slice whose subject reads another component by id states that component, and the probe page builds it first under that id, by its global, modules and options as a page builds it, and then the subject.
- A slice that states animated runs its gestures with EJ2's animation on, and any other slice with it off.
- A slice that states speech gets a scripted SpeechRecognition before EJ2 builds, which starts, hears those words as one final result, ends when stopped and errs as aborted when aborted, and any other slice the browser's own.
- Void events share one page, a gesture with its own options or modules runs on a page of its own, and a slice with an input, generic or not, runs the shared gestures again on a page without its start value.
- A template is an option the component is built with, and an event and a callback that answers a value are each assigned to its property once the component is built, as a page listens, a callback probed alone.
- The probe sets on no page a template or callback the slice names under unraisable, so one whose answer EJ2 cannot take never runs.
- The seeded rows are the page's `dataSource` or `eventSettings.dataSource`, or its `result` where the page binds one page of rows.
- A recorded template answers one empty element, the shape EJ2's compile returns.
- The probe refuses a stated literal EJ2's table lacks, and a stated return that answers no member on any page it opens or a member its type does not hold.
- A member in `takesNull` is declared nullable only when the probe saw EJ2 keep the null it wrote.
- A method the probe calls with no argument answers null when it returns null or undefined, and nothing when it throws.
- A run probes its slices in their order, as many at once as the width it is given and no more, and keeps each slice's outcome in its place.
- A slice's record does not depend on which slices were probed beside it.
- A probe opens its pages as many at once as the width it is given and no more, each on the browser of its own lane, keeps each page's outcome in its place, opens no page once one has failed, and once its open pages have ended fails as the first page in order that failed.
- A run of one slice gives its probe the run's whole width, and a run of more shares the width among the slices it probes side by side, at least one page at a time to each.
- A slice's record does not depend on how many of its pages were probed at once.

## What does a probe run hold?

- Every onboarded slice is what the generator writes from its committed probe: `slices.test.ts`.
- A slice's coverage names a member by what EJ2 declares, a symbol-keyed one as `[Symbol.name]`, never by a number the TypeScript checker assigns, so a contract that gains an import leaves every other slice's coverage as it was: `slices.test.ts`.
- Two runs of the probe write the same file: probe the slice twice and compare the files.
- A run restores `Alis.Reactive.Fusion` from its lock before it probes or writes a file, so a fresh checkout onboards as a built one does: `scripts/onboard-fresh.sh`.
- A run probes `SIDE_BY_SIDE` slices side by side, the slice whose script names the most gestures first, prints each step's seconds to standard error, each slice's probe among them, and its outcomes to standard output in the order of its folders: `scripts/onboard-fresh.sh`'s log.