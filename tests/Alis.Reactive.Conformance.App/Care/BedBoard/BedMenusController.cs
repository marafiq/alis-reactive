using Alis.Reactive.Conformance.World;
using Alis.Reactive.TriggersAndPipelines;
using Microsoft.AspNetCore.Mvc;

namespace Alis.Reactive.Conformance.App.Care;

public sealed class BedMenusController : Controller
{
    [HttpGet(CarePages.BedMenus)]
    public IActionResult OfTheWing() => View("/Care/BedBoard/BedMenus.cshtml", new BedMenus("North wing", null));

    [HttpGet(CarePages.BedMenusFromBed4)]
    public IActionResult FromBed4() => View("/Care/BedBoard/BedMenus.cshtml", new BedMenus("North wing", new BedMenuCard("Bed 4, North wing")));

    [HttpGet(BedMenuEndpoints.Bed4)]
    public IActionResult Bed4() => PartialView("/Care/BedBoard/LoadedBedMenuCard.cshtml", new BedMenuCard("Bed 4, North wing"));

    [HttpGet(BedMenuEndpoints.Bed5)]
    public IActionResult Bed5() => PartialView("/Care/BedBoard/LoadedBedMenuCard.cshtml", new BedMenuCard("Bed 5, North wing"));
}

public sealed record BedMenus(string Wing, BedMenuCard? Card);

public sealed record BedMenuCard(string Bed);

public static class BedMenuEndpoints
{
    public const string Bed4 = CarePages.BedMenus + "/beds/4";

    public const string Bed5 = CarePages.BedMenus + "/beds/5";
}

public static class BedMenuCards
{
    public static readonly AppEvent OpenBed4 = AppEvent.Declare();

    public static readonly AppEvent OpenBed5 = AppEvent.Declare();
}
