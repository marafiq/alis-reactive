using Alis.Reactive.Conformance.World;
using Alis.Reactive.TriggersAndPipelines;
using Microsoft.AspNetCore.Mvc;

namespace Alis.Reactive.Conformance.App.Care;

public sealed class KinLookupController : Controller
{
    [HttpGet(CarePages.KinLookup)]
    public IActionResult OfTheResident() => View("/Care/Admission/KinLookup.cshtml", new KinLookup());
}

public sealed class KinLookup
{
    public KinLookupContact Kin { get; set; } = new();
}

public sealed class KinLookupContact
{
    public string? Name { get; set; }
}

public static class KinLookups
{
    public static readonly AppEvent ReadTheKinsName = AppEvent.Declare();

    public static readonly AppEvent ReadTheKinsNameByItsMember = AppEvent.Declare();
}
