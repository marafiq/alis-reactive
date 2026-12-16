using Alis.Reactive.Conformance.World;
using Microsoft.AspNetCore.Mvc;

namespace Alis.Reactive.Conformance.App.Care;

public sealed class ResidentRemovalsController : Controller
{
    [HttpGet(CarePages.ResidentRemovals)]
    public IActionResult OfTheWing() => View("/Care/BedBoard/ResidentRemovals.cshtml", new ResidentRemovals(
        [new RemovableResident("R-101", "Ann"), new RemovableResident("R-102", "Bo")]));
}

public sealed record ResidentRemovals(IReadOnlyList<RemovableResident> Residents);

public sealed record RemovableResident(string ResidentId, string Name);
