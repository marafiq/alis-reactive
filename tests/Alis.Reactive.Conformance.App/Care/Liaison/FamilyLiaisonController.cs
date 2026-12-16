using Alis.Reactive.Conformance.World;
using Alis.Reactive.TriggersAndPipelines;
using Microsoft.AspNetCore.Mvc;

namespace Alis.Reactive.Conformance.App.Care;

public sealed class FamilyLiaisonController : Controller
{
    [HttpGet(CarePages.CareRecordFilter)]
    public IActionResult Filter() => View("/Care/Liaison/CareRecordFilter.cshtml", new CareRecordFilter("North", 80));

    [HttpGet(CarePages.CareRecordRibbon)]
    public IActionResult Ribbon() => View("/Care/Liaison/CareRecordRibbon.cshtml", new CareRecordRibbon("Home", "Insert"));

    [HttpGet(CarePages.FamilyChat)]
    public IActionResult Chat() => View("/Care/Liaison/FamilyChat.cshtml", new FamilyChat("Nurse Ada", "How is Mum today?"));

    [HttpGet(CarePages.NoteRewording)]
    public IActionResult Reword() => View("/Care/Liaison/NoteRewording.cshtml", new NoteRewording("Ruth ate her breakfast."));
}

public sealed record CareRecordFilter(string Ward, int OlderThan);

public sealed record CareRecordRibbon(string FirstTab, string SecondTab);

public sealed record FamilyChat(string Nurse, string Question);

public sealed record NoteRewording(string Note);

public static class NoteRewordings
{
    public static readonly AppEvent Reword = AppEvent.Declare();
}
