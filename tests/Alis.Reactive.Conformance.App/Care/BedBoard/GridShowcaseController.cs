using Alis.Reactive.Conformance.App.World;
using Alis.Reactive.Conformance.World;
using Alis.Reactive.Fusion.FusionComponents;
using Microsoft.AspNetCore.Mvc;

namespace Alis.Reactive.Conformance.App.Care;

public sealed class GridShowcaseController : Controller
{
    private DirectoryHandoff Handoff => HttpContext.RequestServices.GetRequiredService<CurrentWorld>().Data.Owns(() => new DirectoryHandoff());

    [HttpGet(CarePages.GridDirectory)]
    public IActionResult Directory() => View("/Care/BedBoard/GridDirectory.cshtml", new GridDirectory(Residents(), Handoff.Receipt));

    [HttpPost(CareEndpoints.DirectoryHandover)]
    [ValidateAntiForgeryToken]
    public IActionResult HandOver([FromBody] DirectoryPosition? position)
    {
        if (!ModelState.IsValid || position?.Fields is null || position.Directions is null || position.Page < 1 || position.Size < 1
            || position.Fields.Count != position.Directions.Count || position.Directions.Any(direction => !Enum.IsDefined(direction)))
        {
            return BadRequest();
        }
        var order = new List<string>();
        for (var i = 0; i < position.Fields.Count; i++)
        {
            var heading = position.Fields[i] switch
            {
                "name" => "resident name",
                "wing" => "wing",
                "room" => "room",
                "hours" => "weekly care hours",
                _ => null,
            };
            if (heading is null) return BadRequest();
            order.Add(heading + (position.Directions[i] == FusionGrid.SortDirection.Descending ? " descending" : " ascending"));
        }
        var receipt = $"Page {position.Page}, {position.Size} residents per page, {(order.Count == 0 ? "roster order" : string.Join(", then ", order))}.";
        Handoff.Receipt = receipt;
        return Content(receipt, "text/plain");
    }

    [HttpGet(CarePages.GridWings)]
    public IActionResult Wings() => View("/Care/BedBoard/GridWings.cshtml", new GridWings(Residents()));

    private static IReadOnlyList<GridShowcaseResident> Residents()
    {
        return
        [
            new("Rose Shaw", "Cedar", "C101", 4),
            new("Mae Chen", "Birch", "B203", 5),
            new("Liam Bell", "Willow", "W105", 3),
            new("Inez Brooks", "Cedar", "C106", 6),
            new("Owen Reed", "Cedar", "C112", 7),
            new("Ada King", "Birch", "B212", 2),
            new("Helen Ward", "Willow", "W110", 8),
            new("Mara Ellis", "Willow", "W114", 5),
        ];
    }
}

public sealed record GridDirectory(IReadOnlyList<GridShowcaseResident> Residents, string Handover);

public sealed record DirectoryPosition(int Page, int Size, IReadOnlyList<string> Fields, IReadOnlyList<FusionGrid.SortDirection> Directions);

internal sealed class DirectoryHandoff : IOwnedByAWorld
{
    internal string Receipt { get; set; } = "No directory handed over.";

    void IOwnedByAWorld.Take(Seed seed) { }
}

public sealed record GridWings(IReadOnlyList<GridShowcaseResident> Residents);

public sealed record GridShowcaseResident(string Name, string Wing, string Room, int Hours);
