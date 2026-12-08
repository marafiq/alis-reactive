using Alis.Reactive.Conformance.App.World;
using Alis.Reactive.Conformance.World;
using Alis.Reactive.TriggersAndPipelines;
using Microsoft.AspNetCore.Mvc;

namespace Alis.Reactive.Conformance.App.Care;

public sealed class BedCardRefreshController : Controller
{
    private const string Page = "/Care/Record/BedCardRefresh.cshtml";
    private const string Card = "/Care/Record/BedCardRefreshCard.cshtml";

    [HttpGet(CarePages.BedCardThatClosesAfterItsRefresh)]
    public IActionResult ClosesAfterItsRefresh() => View(Page, new BedCardRefresh("East ward", BedCardRefreshEndpoints.CardThatCloses));

    [HttpGet(CarePages.BedCardThatAsksAgain)]
    public IActionResult AsksAgain() => View(Page, new BedCardRefresh("East ward", BedCardRefreshEndpoints.CardThatAsksAgain));

    [HttpGet(BedCardRefreshEndpoints.CardThatCloses)]
    public IActionResult CardThatCloses() => PartialView(Card, new RefreshedBedCard("Bed 4", ClosesAfterItsRefresh: true));

    [HttpGet(BedCardRefreshEndpoints.CardThatAsksAgain)]
    public IActionResult CardThatAsksAgain() => PartialView(Card, new RefreshedBedCard("Bed 4", ClosesAfterItsRefresh: false));

    [HttpGet(CareEndpoints.BedCardDesk)]
    [AtTheAnswerGate]
    public IActionResult Desk() => NoContent();
}

public sealed record BedCardRefresh(string Ward, string CardAddress);

public sealed record RefreshedBedCard(string Bed, bool ClosesAfterItsRefresh);

public sealed class CardRefresh
{
    public int Round { get; set; }
}

public static class BedCardRefreshEndpoints
{
    private const string Root = CarePages.Area + "record/bed-card/";

    public const string CardThatCloses = Root + "card/closes";

    public const string CardThatAsksAgain = Root + "card/asks-again";
}

public static class BedCardRefreshes
{
    public static readonly AppEvent OpenTheCard = AppEvent.Declare();

    public static readonly AppEvent<CardRefresh> Refreshed = AppEvent.Declare<CardRefresh>();
}
