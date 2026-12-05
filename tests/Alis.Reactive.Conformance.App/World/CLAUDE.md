# The World area

The conformance app's own standard is `tests/Alis.Reactive.Conformance.App/CLAUDE.md`; this is its World area's.

- An MVC action a test holds at the answer gate carries the filter `AtTheAnswerGateAttribute.cs`, which reaches the
  gate with the action's own address (`WordDeskController.cs`); another gate gets its filter with the first page whose
  test holds it. The word slip, an action of the same controller, writes the world's word with MVC's JSON options,
  which the host sets, since the World area's minimal endpoints write with the HTTP options, which no host sets.
