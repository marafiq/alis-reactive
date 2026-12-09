using Alis.Reactive.Conformance.World;
using Alis.Reactive.TriggersAndPipelines;
using Microsoft.AspNetCore.Mvc;

namespace Alis.Reactive.Conformance.App.Care;

public sealed class RadioDeskController : Controller
{
    [HttpGet(CarePages.RadioDesk)]
    public IActionResult WithItsRadio() => View("/Care/Record/RadioDesk.cshtml", new RadioDesk("East ward", [RecordScripts.CardRadio, RecordScripts.CardTally, RecordScripts.RecallNotice, RecordScripts.DeskRecall], LockedSlot: false));

    [HttpGet(CarePages.RadioDeskWithAJammedRadio)]
    public IActionResult WithAJammedRadio() => View("/Care/Record/RadioDesk.cshtml", new RadioDesk("East ward", [RecordScripts.CardRadioThatJams, RecordScripts.CardTally], LockedSlot: false));

    [HttpGet(CarePages.RadioDeskWithALateRadio)]
    public IActionResult WithALateRadio() => View("/Care/Record/RadioDesk.cshtml", new RadioDesk("East ward", [RecordScripts.CardRadioThatTunesLate, RecordScripts.CardTally], LockedSlot: false));

    [HttpGet(CarePages.RadioDeskWithALockedSlot)]
    public IActionResult WithALockedSlot() => View("/Care/Record/RadioDesk.cshtml", new RadioDesk("East ward", [RecordScripts.CardRadioWithAStuckUnsubscribe, RecordScripts.CardTally, RecordScripts.DeskLock], LockedSlot: true));

    [HttpGet(RadioDeskEndpoints.DeskCard)]
    public IActionResult DeskCard() => PartialView("/Care/Record/RadioDeskCard.cshtml", new RadioDeskCard("Night desk", Recalled: false, RecalledOnArrival: false));

    [HttpGet(RadioDeskEndpoints.RecalledDeskCard)]
    public IActionResult RecalledDeskCard() => PartialView("/Care/Record/RadioDeskCard.cshtml", new RadioDeskCard("Recalled desk", Recalled: true, RecalledOnArrival: false));

    [HttpGet(RadioDeskEndpoints.RecalledOnArrivalDeskCard)]
    public IActionResult RecalledOnArrivalDeskCard() => PartialView("/Care/Record/RadioDeskCard.cshtml", new RadioDeskCard("Desk recalled on arrival", Recalled: false, RecalledOnArrival: true));
}

public sealed record RadioDesk(string Ward, IReadOnlyList<string> Scripts, bool LockedSlot) : IScriptedRecordPage;

public sealed record RadioDeskCard(string Name, bool Recalled, bool RecalledOnArrival);

public static class RadioDeskEndpoints
{
    public const string DeskCard = CarePages.Area + "record/radio-desk/card";

    public const string RecalledDeskCard = CarePages.Area + "record/radio-desk/recalled-card";

    public const string RecalledOnArrivalDeskCard = CarePages.Area + "record/radio-desk/recalled-on-arrival-card";
}

public static class RadioDeskButtons
{
    public static readonly AppEvent OpenTheDeskCard = AppEvent.Declare();

    public static readonly AppEvent OpenTheRecalledDeskCard = AppEvent.Declare();

    public static readonly AppEvent OpenTheDeskCardRecalledOnArrival = AppEvent.Declare();

    public static readonly AppEvent DeskCardRecalled = AppEvent.Declare();

    public static readonly AppEvent CallTheWard = AppEvent.Declare();

    public static readonly AppEvent CountAtTheDesk = AppEvent.Declare();
}
