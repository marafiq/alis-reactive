using Alis.Reactive.Conformance.World;
using Alis.Reactive.TriggersAndPipelines;
using Microsoft.AspNetCore.Mvc;

namespace Alis.Reactive.Conformance.App.Care;

public sealed class WardBellController : Controller
{
    [HttpGet(CarePages.WardBellUnderReplace)]
    public IActionResult UnderReplace() => View("/Care/Record/WardBell.cshtml", new WardBell("East ward", HandlerPolicy.Replace));

    [HttpGet(CarePages.WardBellUnderOverlap)]
    public IActionResult UnderOverlap() => View("/Care/Record/WardBell.cshtml", new WardBell("East ward", HandlerPolicy.Overlap));

    [HttpGet(CarePages.WardBellRungAtOnceUnderReplace)]
    public IActionResult RungAtOnceUnderReplace() => View("/Care/Record/WardBellRungAtOnce.cshtml", new WardBellRungAtOnce("East ward", HandlerPolicy.Replace));

    [HttpGet(CarePages.WardBellRungAtOnceUnderOverlap)]
    public IActionResult RungAtOnceUnderOverlap() => View("/Care/Record/WardBellRungAtOnce.cshtml", new WardBellRungAtOnce("East ward", HandlerPolicy.Overlap));

    [HttpGet(WardBellEndpoints.Desk)]
    public IActionResult Desk() => NoContent();
}

public sealed record WardBell(string Ward, HandlerPolicy Policy);

public sealed record WardBellRungAtOnce(string Ward, HandlerPolicy Policy);

public sealed class WardRing
{
    public int Round { get; set; }
}

public static class WardBellEndpoints
{
    public const string Desk = CarePages.Area + "record/ward-bell/desk";
}

public static class WardBells
{
    public static readonly AppEvent<WardRing> Rang = AppEvent.Declare<WardRing>();
}
