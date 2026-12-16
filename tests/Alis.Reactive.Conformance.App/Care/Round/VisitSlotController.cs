using System.Globalization;
using Alis.Reactive.Conformance.World;
using Microsoft.AspNetCore.Mvc;

namespace Alis.Reactive.Conformance.App.Care;

public sealed class VisitSlotController : Controller
{
    [HttpGet(CarePages.VisitSlot)]
    public IActionResult Open() => View("/Care/Round/VisitSlot.cshtml", VisitSlot.Booked());

    [HttpPost(CareEndpoints.VisitSlots)]
    public IActionResult Save([FromBody] VisitSlot? visit) => visit is null || !ModelState.IsValid ? BadRequest() : Content(visit.Receipt(), "text/plain");
}

public sealed class VisitSlot
{
    public DateOnly Day { get; set; }

    public TimeOnly? Arrives { get; set; }

    public TimeOnly Leaves { get; set; }

    public DateOnly BookedOn { get; set; }

    public DateOnly? FollowUp { get; set; }

    public static VisitSlot Booked() => new()
    {
        Day = new DateOnly(2026, 11, 10),
        Arrives = new TimeOnly(13, 30),
        Leaves = new TimeOnly(14, 45),
        BookedOn = new DateOnly(2026, 11, 2),
    };

    public string Receipt()
    {
        var arrives = Arrives is TimeOnly time ? time.ToString("HH:mm", CultureInfo.InvariantCulture) : "not set";
        var followUp = FollowUp is DateOnly day ? day.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) : "not set";
        return "Visit " + Day.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) + " from " + arrives + " to "
            + Leaves.ToString("HH:mm", CultureInfo.InvariantCulture) + ", booked " + BookedOn.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)
            + ", follow-up " + followUp;
    }
}
