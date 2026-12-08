using Alis.Reactive.Conformance.World;
using Alis.Reactive.TriggersAndPipelines;
using Microsoft.AspNetCore.Mvc;

namespace Alis.Reactive.Conformance.App.Care;

public sealed class VisitBookingController : Controller
{
    private const string PlainText = "text/plain";

    [HttpGet(CarePages.VisitBooking)]
    public IActionResult ForAResident() => View("/Care/Residents/VisitBooking.cshtml", new VisitBooking("Ada Hart", new DateTime(2026, 12, 7, 14, 30, 0), [ResidentsScripts.VisitCalendar]));

    [HttpGet(VisitBookingEndpoints.Booked)]
    public IActionResult Booked([FromQuery] VisitBooked booked) => Content("Booked", PlainText);
}

public sealed record VisitBooking(string Resident, DateTime Visit, IReadOnlyList<string> Scripts) : IScriptedResidentsPage;

public sealed class VisitBooked
{
    public DateTime Visit { get; set; }
}

public static class VisitBookingEndpoints
{
    public const string Booked = CarePages.VisitBooking + "/booked";
}

public static class VisitBookings
{
    public static readonly AppEvent Book = AppEvent.Declare();
}
