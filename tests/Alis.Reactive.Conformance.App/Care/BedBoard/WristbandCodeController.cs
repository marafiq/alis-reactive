using Alis.Reactive.Conformance.World;
using Alis.Reactive.TriggersAndPipelines;
using Microsoft.AspNetCore.Mvc;

namespace Alis.Reactive.Conformance.App.Care;

public sealed class WristbandCodeController : Controller
{
    [HttpGet(CarePages.WristbandCode)]
    public IActionResult Open() => View("/Care/BedBoard/WristbandCode.cshtml", new WristbandCode("R12-0042"));
}

public sealed record WristbandCode(string Code);

public static class WristbandCodeReads
{
    public static readonly AppEvent Read = AppEvent.Declare();
}
