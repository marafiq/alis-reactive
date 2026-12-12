using Alis.Reactive.Conformance.World;
using Microsoft.AspNetCore.Mvc;

namespace Alis.Reactive.Conformance.App.Care;

public sealed class VisitDaysController : Controller
{
    [HttpGet(CarePages.VisitDays)]
    public IActionResult OfTheWeek() => View("/Care/Residents/VisitDays.cshtml", new VisitDays("6 December 2026"));

    [HttpGet(VisitDayEndpoints.Visits)]
    public IActionResult Visits() => Json(new List<DayBookedVisit>
    {
        new("Mara", new DateTime(2026, 12, 7, 10, 0, 0), DayOfWeek.Monday),
        new("Joe", new DateTime(2026, 12, 8, 10, 0, 0), DayOfWeek.Monday),
        new("Sam", new DateTime(2026, 12, 6, 15, 0, 0), DayOfWeek.Sunday),
    });
}

public sealed record VisitDays(string Week);

public sealed record DayBookedVisit(string Visitor, DateTime At, DayOfWeek Booked);

public static class VisitDayEndpoints
{
    public const string Visits = CarePages.VisitDays + "/visits";
}
