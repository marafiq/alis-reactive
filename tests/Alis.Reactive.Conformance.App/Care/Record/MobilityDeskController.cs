using Alis.Reactive.Conformance.World;
using Alis.Reactive.TriggersAndPipelines;
using Microsoft.AspNetCore.Mvc;

namespace Alis.Reactive.Conformance.App.Care;

public sealed class MobilityDeskController : Controller
{
    [HttpGet(CarePages.MobilityDesk)]
    public IActionResult OfTheRecord() => View("/Care/Record/MobilityDesk.cshtml", new MobilityDesk("Ada Hart"));
}

public sealed record MobilityDesk(string Resident);

public enum MobilityAid
{
    Frame,
    Wheelchair,
    Hoist,
}

public sealed class AidRequest
{
    public MobilityAid? Aid { get; set; }
}

public static class MobilityDesks
{
    public static readonly AppEvent<AidRequest> AidRequested = AppEvent.Declare<AidRequest>();

    public static readonly AppEvent HoistAgain = AppEvent.Declare();
}
