using Alis.Reactive.Conformance.World;
using Microsoft.AspNetCore.Mvc;

namespace Alis.Reactive.Conformance.App.Refusals;

public sealed class BedOrderingController : Controller
{
    [HttpGet(RefusalPages.BedOrderingAgainstANumber)]
    public IActionResult AgainstANumber() => View("/Refusals/ArrayLambdas/BedOrdering.cshtml", new BedOrdering("North ward", true));

    [HttpGet(RefusalPages.BedOrderingOfTwoMembers)]
    public IActionResult OfTwoMembers() => View("/Refusals/ArrayLambdas/BedOrdering.cshtml", new BedOrdering("North ward", false));
}

public sealed record BedOrdering(string Ward, bool AgainstANumber);

public sealed class OrderedBed
{
    public int Beds { get; set; }

    public int Taken { get; set; }
}
