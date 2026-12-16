using Alis.Reactive.Conformance.World;
using Alis.Reactive.TriggersAndPipelines;
using Microsoft.AspNetCore.Mvc;

namespace Alis.Reactive.Conformance.App.Care;

public sealed class CheckRoundController : Controller
{
    [HttpGet(CarePages.CheckRound)]
    public IActionResult WithItsRadio() => View("/Care/Record/CheckRound.cshtml", new CheckRound("East ward", [RecordScripts.CardRadio, RecordScripts.CardTally]));

    [HttpGet(CarePages.CheckRoundWithAStuckRadio)]
    public IActionResult WithAStuckRadio() => View("/Care/Record/CheckRound.cshtml", new CheckRound("East ward", [RecordScripts.CardRadioWithAStuckSubscribe, RecordScripts.CardTally]));

    [HttpGet(CheckRoundEndpoints.Card)]
    public IActionResult Card() => PartialView("/Care/Record/CheckRoundCard.cshtml", new CheckRoundCard("Ada Hart"));

    [HttpGet(CheckRoundEndpoints.InProgress)]
    public IActionResult InProgress() => PartialView("/Care/Record/CheckRoundInProgress.cshtml", new CheckRoundInProgress("Ada Hart"));
}

public sealed record CheckRound(string Ward, IReadOnlyList<string> Scripts) : IScriptedRecordPage;

public sealed record CheckRoundCard(string Resident);

public sealed record CheckRoundInProgress(string Resident);

public static class CheckRoundEndpoints
{
    private const string Root = CarePages.Area + "record/check-round/";

    public const string Card = Root + "card";

    public const string InProgress = Root + "in-progress";
}

public static class CheckRounds
{
    public static readonly AppEvent OpenTheRoundCard = AppEvent.Declare();

    public static readonly AppEvent CallTheRound = AppEvent.Declare();

    public static readonly AppEvent StartTheRound = AppEvent.Declare();

    public static readonly AppEvent CheckTheResident = AppEvent.Declare();
}
