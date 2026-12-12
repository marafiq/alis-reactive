using Alis.Reactive.Conformance.World;
using Alis.Reactive.TriggersAndPipelines;
using Microsoft.AspNetCore.Mvc;

namespace Alis.Reactive.Conformance.App.Care;

public sealed class ScheduleColumnsController : Controller
{
    [HttpGet(CarePages.GridColumns)]
    public IActionResult MorningRound()
        => View("/Care/Grid/ScheduleColumns.cshtml", new MorningCareSchedule(
        [
            new("Helen Brooks", "Cedar 12", "07:30 · Breakfast support", "Leila Ahmed"),
            new("Ada Green", "Cedar 08", "08:00 · Walking practice", "Daniel Park"),
            new("Rose Ellis", "Cedar 15", "08:30 · Garden walk", "Leila Ahmed"),
            new("Owen Dale", "Cedar 04", "09:00 · Activity planning", "Priya Shah")
        ]));
}

public sealed record MorningCareSchedule(IReadOnlyList<MorningVisit> Visits);
public sealed record MorningVisit(string Resident, string Room, string Visit, string CarePartner);

public static class ScheduleColumnActions
{
    public static readonly AppEvent RoomFirst = AppEvent.Declare();
    public static readonly AppEvent ResidentFirst = AppEvent.Declare();
    public static readonly AppEvent HideCarePartner = AppEvent.Declare();
    public static readonly AppEvent ShowCarePartner = AppEvent.Declare();
}
