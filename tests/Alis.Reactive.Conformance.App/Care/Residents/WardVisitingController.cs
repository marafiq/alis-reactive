using Alis.Reactive.Conformance.World;
using Microsoft.AspNetCore.Mvc;

namespace Alis.Reactive.Conformance.App.Care;

public sealed class WardVisitingController : Controller
{
    [HttpGet(CarePages.WardVisiting)]
    public IActionResult OfAWard(WardVisitingPage page) => View("/Care/Residents/WardVisiting.cshtml", page);
}

public sealed class WardVisitingPage
{
    public bool Open { get; set; } = true;
}
