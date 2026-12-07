using Alis.Reactive.Conformance.World;
using Alis.Reactive.TriggersAndPipelines;
using Microsoft.AspNetCore.Mvc;

namespace Alis.Reactive.Conformance.App.Care;

public sealed class HandbackDeskController : Controller
{
    private const string NightNotes = "Ada slept through the night.";

    [HttpGet(CarePages.HandbackDesk)]
    public IActionResult WithItsNotes() => View("/Care/Record/HandbackDesk.cshtml", new HandbackDesk("Ada Hart", NightNotes, [RecordScripts.CardRadio]));

    [HttpGet(CarePages.HandbackDeskWithAStuckRadio)]
    public IActionResult WithAStuckRadio() => View("/Care/Record/HandbackDesk.cshtml", new HandbackDesk("Ada Hart", NightNotes, [RecordScripts.CardRadioWithAStuckUnsubscribe]));

    [HttpGet(CarePages.HandbackDeskWithNoNotes)]
    public IActionResult WithNoNotes() => View("/Care/Record/HandbackDesk.cshtml", new HandbackDesk("Ada Hart", "", [RecordScripts.CardRadio]));
}

public sealed record HandbackDesk(string Resident, string Notes, IReadOnlyList<string> Scripts) : IScriptedRecordPage;

public sealed record HandbackCard(string Title);

public static class HandbackDesks
{
    public static readonly AppEvent HandBackTheCard = AppEvent.Declare();

    public static readonly AppEvent CardHandedBack = AppEvent.Declare();

    public static readonly AppEvent FileTheNightNotes = AppEvent.Declare();

    public static readonly AppEvent ReplaceTheNightNotes = AppEvent.Declare();
}
