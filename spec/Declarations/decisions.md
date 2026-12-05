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
- The owner, 2026-11-07, walking the SDK map and a native input: "please take my input about keeping the quality high, as we
  have to onboard 100 of components". Onboarding is judged as one of hundreds: a rough edge in a declaration is
  repeated in every component that meets it. Approved on the walk: a payload, and what it holds, nests in its component's
  class as that event's own slice, and two events that hand the same shape each declare it ("as payloads grow in their
  own way so duplication is fine there"); a component an event hands stays its own class. The walk's findings (where a
  reached declaration's error lands, a handler's way to its own component, a text's length in a view, the id string a
  view repeats, `name:`'s null) are in `spec/NOTES.md`, 2026-11-07, each for gate 2.
