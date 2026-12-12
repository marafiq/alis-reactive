using Alis.Reactive.Conformance.World;
using Microsoft.AspNetCore.Mvc;

namespace Alis.Reactive.Conformance.App.Care;

public sealed class VisitArrivalController : Controller
{
    [HttpGet(CarePages.VisitArrival)]
    public IActionResult OfTheVisit()
        => View("/Care/Record/VisitArrival.cshtml", new VisitArrival(new DateTime(2026, 11, 1, 8, 0, 0).AddTicks(1), new DateTimeOffset(2026, 12, 7, 12, 0, 0, TimeSpan.Zero)));
}

public sealed record VisitArrival(DateTime Booked, DateTimeOffset Expected);

public sealed class VisitArrivalLink
{
    public DateTime Day { get; set; }

    public DateTimeOffset Arrives { get; set; }
}
