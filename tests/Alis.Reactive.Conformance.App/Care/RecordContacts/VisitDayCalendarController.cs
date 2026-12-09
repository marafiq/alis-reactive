using Alis.Reactive.Conformance.World;
using Microsoft.AspNetCore.Mvc;

namespace Alis.Reactive.Conformance.App.Care;

public sealed class VisitDayCalendarController : Controller
{
    [HttpGet(CarePages.VisitDayCalendar)]
    public IActionResult Open() => View("/Care/RecordContacts/VisitDayCalendar.cshtml", new VisitDayCalendar { VisitDay = new DateTime(2026, 1, 5) });
}

public sealed class VisitDayCalendar
{
    public required DateTime VisitDay { get; init; }
}
