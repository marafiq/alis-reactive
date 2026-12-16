using Alis.Reactive.Conformance.World;
using Microsoft.AspNetCore.Mvc;

namespace Alis.Reactive.Conformance.App.Care;

public sealed class WristbandRunController : Controller
{
    [HttpGet(CarePages.WristbandRun)]
    public IActionResult OfTheEastWard() => View("/Care/Residents/WristbandRun.cshtml", new WristbandRun("East"));

    [HttpGet(WristbandRunEndpoints.Bands)]
    public IActionResult Bands() => Json(new List<PrintedBand>
    {
        new("Ada", true, 5, null),
        new("Bertram", false, 3, 3),
        new("Cy", false, 1, null),
        new("Dora", true, 3, 1),
    });
}

public sealed record WristbandRun(string Ward);

public sealed record PrintedBand(string Name, bool ShowsName, int Characters, int? SetWidth);

public static class WristbandRunEndpoints
{
    public const string Bands = CarePages.WristbandRun + "/bands";
}
