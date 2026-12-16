using Alis.Reactive.Conformance.World;
using Microsoft.AspNetCore.Mvc;

namespace Alis.Reactive.Conformance.App.Care;

public sealed class StatusNamesController : Controller
{
    [HttpGet(CarePages.StatusNames)]
    public IActionResult OfTheWing() => View("/Care/BedBoard/StatusNames.cshtml", new StatusNames(
        [new NamedStatusResident("R-101", "Ann", "home"), new NamedStatusResident("R-102", "Bo", "away"), new NamedStatusResident("R-103", "Cy", "trip")],
        [new StaffStatus("home", "${1+1}"), new StaffStatus("away", "${alert}"), new StaffStatus("out", "\\x3cb\\x3eout\\x3c/b\\x3e"), new StaffStatus("trip", "Day  trip"), new StaffStatus("ward", "Back on\nthe ward")]));
}

public sealed record StatusNames(IReadOnlyList<NamedStatusResident> Residents, IReadOnlyList<StaffStatus> Statuses);

public sealed record NamedStatusResident(string ResidentId, string Name, string Status);

public sealed record StaffStatus(string Code, string Name);
