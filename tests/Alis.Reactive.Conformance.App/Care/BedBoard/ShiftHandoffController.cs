using Alis.Reactive.Conformance.World;
using Microsoft.AspNetCore.Mvc;

namespace Alis.Reactive.Conformance.App.Care;

public sealed class ShiftHandoffController : Controller
{
    [HttpGet(CarePages.GridSelection)]
    public IActionResult Roster(bool individual) => View("/Care/BedBoard/ShiftHandoff.cshtml", new ShiftHandoff(individual,
    [
        new("R-104", "Helen Park", true),
        new("R-108", "Milo Hart", false),
        new("R-112", "June Silva", true),
    ]));
}

public sealed record ShiftHandoff(bool Individual, IReadOnlyList<HandoffResident> Residents)
{
    public HandoffResident NextFollowUp => Residents.First(resident => resident.ReviewDue);

    public int[] DuePositions => Residents.Select((resident, position) => (resident, position))
        .Where(row => row.resident.ReviewDue).Select(row => row.position).ToArray();
}

public sealed record HandoffResident(string ResidentId, string Name, bool ReviewDue)
{
    public string ReviewStatus => ReviewDue ? "Overdue" : "Current";
}
