using Alis.Reactive.Conformance.World;
using Microsoft.AspNetCore.Mvc;

namespace Alis.Reactive.Conformance.App.Refusals;

public sealed class WardNotesController : Controller
{
    [HttpGet(RefusalPages.WardNotesBySpacedName)]
    public IActionResult BySpacedName() => View("/Refusals/FusionTemplates/WardNotes.cshtml", new WardNotes([new NotedResident("Ann", "North"), new NotedResident("Bo", "South")]));

    [HttpGet(RefusalPages.WardNotesByHyphenedName)]
    public IActionResult ByHyphenedName() => View("/Refusals/FusionTemplates/WardNotesByHyphenedName.cshtml", new WardNotes([new NotedResident("Ann", "North"), new NotedResident("Bo", "South")]));
}

public sealed record WardNotes(IReadOnlyList<NotedResident> Residents);

public sealed record NotedResident(string Name, string Ward);
