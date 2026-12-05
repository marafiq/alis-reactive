# Decisions: Inputs and ids

Module 7 of `spec/CLAUDE.md`, which names every decisions file. A new entry is written at the top. Each entry dated
2026-12-02 or before stands word for word as `spec/CLAUDE.md` held it at 261fe87bc, in the order it had there; where
one says "above", "below", "here", "this file" or "this section", it means that file as it stood then.

- The owner, 2026-11-06: the framework controls every input's id. Without it the browser starts guessing,
  validation does not find its inputs, and views of different partials that share an id conflict; the
  declaring-class id is that decision.
- The lead, 2026-11-13, declaring N13.1, a container's typed read of a member as it sends it, designed by a Fable
  agent at xhigh and decided from its answer read at the source. No line and no compiled sentence wrote its form, so
  by G13 it is the owner's, and U3 declares the lead's proposal as a signature: `container.Read(m => m.Member)`, a
  member of `RequestContainer<TModel>`, the handle a block's `Container` holds and
  `pipeline.Container<TModel>(containerId)` returns, named `Read` as `PageUrl<TPage>.Read`, a payload's `Read` and a
  method result's are. It is no second door beside `pipeline.Input(m => m.Member)`, which reaches the input by its id
  and reads its component's members in their own types (D13.3, D7.2). D7.7 now puts the read in the live form, since
  the input that holds the value wrote it, as conversions.md's key for it already says. A page that reads a number a
  person types renders the field in a container block, X8.4's pain assessment the first; eight more pages wait on it,
  five of the record screen's, X7.11's two and X1.4. X7.7's first promise read none for a cleared int field, where
  D3.6 reads the member's start, so its opposite reads 0. The cost of another form: one line in each view that reads a
  typed member. The owner approved it, 2026-11-26.
- The owner, 2026-11-17, answering the lead's ask B (an input bound to a whole object, a list of objects or a
  dictionary), verbatim: "B - approved but note down improvement to be made." Read by the lead: such an input is
  refused where its field renders, naming the doors that carry it (an input per member, `Html.PartialFor(m => m.Member)`,
  or `Set` from the component in a JSON body); InputShapes.Of's last arm refuses, after the uploader's file arm lands.
  The improvement to be made, after 1.0, from the investigation of 2026-11-17 (complex/reply.md, part C): an input whose
  value is an object, a list of objects or a dictionary, sent in a query or form data as MVC binds it
  (`Location.Lat=..`, `Items[0].Name=..`, `Doses[morning]=..`). Five pieces: a wire form in the grammar for an object's
  fields (JSON name, C# name, form; a list's item and a dictionary's value as one); the C# writer naming each field's C#
  name on both hosts (a second use of the type-information read on the owner's list, WrittenMember.cs); the runtime's
  fields with D9.10's rows nested; Validation showing a failure under the input's path at that input and re-checking it
  live; probes and browser tests on both hosts (a dictionary of objects, a key holding a dot or a bracket, empty list and
  dictionary, MVC 5's short form, number, enum and Guid keys). Its trigger: an app that brings such a component.
