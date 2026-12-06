using Alis.Reactive.Conformance.World;
using Alis.Reactive.TriggersAndPipelines;
using Microsoft.AspNetCore.Mvc;

namespace Alis.Reactive.Conformance.App.Refusals;

public sealed class VisitDayController : Controller
{
    [HttpGet(RefusalPages.VisitDay)]
    public IActionResult Day() => View("/Refusals/ValuesAndSources/VisitDay.cshtml", new VisitDayCheck("Ada"));

    [HttpGet(RefusalPages.VisitWard)]
    public IActionResult Ward() => View("/Refusals/ValuesAndSources/VisitWard.cshtml", new VisitDayCheck("Ada"));

    [HttpGet(RescheduledVisits.Visit)]
    public IActionResult Visit() => Json(new RescheduledVisit("North", null));
}

public sealed record VisitDayCheck(string Resident);

public sealed record RescheduledVisit(string? Ward, DateTime? Rescheduled);

public static class RescheduledVisits
{
    public const string Visit = RefusalPages.Area + "values-and-sources/visit/visit";

    public static readonly AppEvent ShowTheDay = AppEvent.Declare();

    public static readonly AppEvent ShowTheWard = AppEvent.Declare();
}
