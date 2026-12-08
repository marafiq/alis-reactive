using Alis.Reactive.Conformance.World;
using Alis.Reactive.TriggersAndPipelines;
using Microsoft.AspNetCore.Mvc;

namespace Alis.Reactive.Conformance.App.Care;

public sealed class HandbackDeskController : Controller
{
    private const string NightNotes = "Ada slept through the night.";

    [HttpGet(CarePages.HandbackDesk)]
    public IActionResult WithItsNotes() => View("/Care/Record/HandbackDesk.cshtml", new HandbackDesk("Ada Hart", NightNotes, [RecordScripts.CardRadio], CardAtBoot: true, Clears: false));

    [HttpGet(CarePages.HandbackDeskWithAStuckRadio)]
    public IActionResult WithAStuckRadio() => View("/Care/Record/HandbackDesk.cshtml", new HandbackDesk("Ada Hart", NightNotes, [RecordScripts.CardRadioWithAStuckUnsubscribe], CardAtBoot: true, Clears: false));

    [HttpGet(CarePages.HandbackDeskWithNoNotes)]
    public IActionResult WithNoNotes() => View("/Care/Record/HandbackDesk.cshtml", new HandbackDesk("Ada Hart", "", [RecordScripts.CardRadio], CardAtBoot: true, Clears: false));

    [HttpGet(CarePages.HandbackDeskWithALateCard)]
    public IActionResult WithALateCard() => View("/Care/Record/HandbackDesk.cshtml", new HandbackDesk("Ada Hart", NightNotes, [RecordScripts.CardRadio], CardAtBoot: false, Clears: false));

    [HttpGet(CarePages.HandbackDeskWithALateCardAndNoNotes)]
    public IActionResult WithALateCardAndNoNotes() => View("/Care/Record/HandbackDesk.cshtml", new HandbackDesk("Ada Hart", "", [RecordScripts.CardRadio], CardAtBoot: false, Clears: false));

    [HttpGet(CarePages.HandbackDeskWithAClearing)]
    public IActionResult WithAClearing() => View("/Care/Record/HandbackDesk.cshtml", new HandbackDesk("Ada Hart", NightNotes, [RecordScripts.CardRadio], CardAtBoot: true, Clears: true));

    [HttpGet(HandbackDeskEndpoints.Card)]
    public IActionResult Card() => PartialView("/Care/Record/HandbackCard.cshtml", new HandbackCard("Night card"));
}

public sealed record HandbackDesk(string Resident, string Notes, IReadOnlyList<string> Scripts, bool CardAtBoot, bool Clears) : IScriptedRecordPage;

public sealed record HandbackCard(string Title);

public static class HandbackDeskEndpoints
{
    public const string Card = CarePages.Area + "record/handback-desk/card";
}

public static class HandbackDesks
{
    public static readonly AppEvent HandBackTheCard = AppEvent.Declare();

    public static readonly AppEvent CardHandedBack = AppEvent.Declare();

    public static readonly AppEvent FileTheNightNotes = AppEvent.Declare();

    public static readonly AppEvent ReplaceTheNightNotes = AppEvent.Declare();

    public static readonly AppEvent BringTheCard = AppEvent.Declare();

    public static readonly AppEvent ClearTheDesk = AppEvent.Declare();
}
