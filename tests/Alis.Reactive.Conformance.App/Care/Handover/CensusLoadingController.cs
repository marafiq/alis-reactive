using Alis.Reactive.Conformance.World;
using Alis.Reactive.TriggersAndPipelines;
using Microsoft.AspNetCore.Mvc;

namespace Alis.Reactive.Conformance.App.Care;

public sealed class CensusLoadingController : Controller
{
    [HttpGet(CarePages.CensusLoading)]
    public IActionResult Open() => View("/Care/Handover/CensusLoading.cshtml", new CensusLoading("Loading the census"));
}

public sealed record CensusLoading(string Label);

public static class CensusLoadingReads
{
    public static readonly AppEvent Read = AppEvent.Declare();
}
