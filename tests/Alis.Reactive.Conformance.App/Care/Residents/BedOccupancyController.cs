using Alis.Reactive.Conformance.World;
using Alis.Reactive.TriggersAndPipelines;
using Microsoft.AspNetCore.Mvc;

namespace Alis.Reactive.Conformance.App.Care;

public sealed class BedOccupancyController : Controller
{
    [HttpGet(CarePages.BedOccupancy)]
    public IActionResult Check() => View("/Care/Residents/BedOccupancy.cshtml", new BedOccupancyCheck("North ward"));

    [HttpGet(BedOccupancyEndpoints.Census)]
    public IActionResult Census() => Json(new BedOccupancy(10, 4, [new RoomBedsTaken("N1", 10, 4), new RoomBedsTaken("N2", 12, 9), new RoomBedsTaken("N3", 4, 10)]));
}

public sealed record BedOccupancyCheck(string Ward);

public sealed record BedOccupancy(int Beds, int Taken, IReadOnlyList<RoomBedsTaken> Rooms);

public sealed record RoomBedsTaken(string Room, int Beds, int Taken);

public static class BedOccupancyChecks
{
    public static readonly AppEvent Count = AppEvent.Declare();
}

public static class BedOccupancyEndpoints
{
    private const string Root = CarePages.Area + "residents/bed-occupancy/";

    public const string Census = Root + "census";
}
