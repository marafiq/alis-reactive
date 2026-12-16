using Alis.Reactive.Conformance.World;
using Microsoft.AspNetCore.Mvc;

namespace Alis.Reactive.Conformance.App.Refusals;

public sealed class SelectedBedsController : Controller
{
    [HttpGet(RefusalPages.WardBedsEditedByASelect)]
    public IActionResult EditedByASelect() => View("/Refusals/FusionComponents/SelectedBeds.cshtml", new SelectedBeds(
        [new WardOfBeds("W-1", "East", 2), new WardOfBeds("W-2", "West", 4)],
        [1, 2, 4]));
}

public sealed record SelectedBeds(IReadOnlyList<WardOfBeds> Wards, IReadOnlyList<int> BedCounts);

public sealed record WardOfBeds(string WardId, string Name, int Beds);
