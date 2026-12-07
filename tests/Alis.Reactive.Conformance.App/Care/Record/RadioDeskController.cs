using Alis.Reactive.Conformance.World;
using Alis.Reactive.TriggersAndPipelines;
using Microsoft.AspNetCore.Mvc;

namespace Alis.Reactive.Conformance.App.Care;

public sealed class RadioDeskController : Controller
{
    [HttpGet(CarePages.RadioDesk)]
    public IActionResult WithItsRadio() => View("/Care/Record/RadioDesk.cshtml", new RadioDesk("East ward", [RecordScripts.CardRadio, RecordScripts.CardTally]));

    [HttpGet(CarePages.RadioDeskWithAJammedRadio)]
    public IActionResult WithAJammedRadio() => View("/Care/Record/RadioDesk.cshtml", new RadioDesk("East ward", [RecordScripts.CardRadioThatJams, RecordScripts.CardTally]));

    [HttpGet(RadioDeskEndpoints.DeskCard)]
    public IActionResult DeskCard() => PartialView("/Care/Record/RadioDeskCard.cshtml", new RadioDeskCard("Night desk"));
}

public sealed record RadioDesk(string Ward, IReadOnlyList<string> Scripts) : IScriptedRecordPage;

public sealed record RadioDeskCard(string Name);

public static class RadioDeskEndpoints
{
    public const string DeskCard = CarePages.Area + "record/radio-desk/card";
}

public static class RadioDeskButtons
{
    public static readonly AppEvent OpenTheDeskCard = AppEvent.Declare();

    public static readonly AppEvent CallTheWard = AppEvent.Declare();

    public static readonly AppEvent CountAtTheDesk = AppEvent.Declare();
}
