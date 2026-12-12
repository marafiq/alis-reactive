using Alis.Reactive.Conformance.World;
using Alis.Reactive.TriggersAndPipelines;
using Microsoft.AspNetCore.Mvc;

namespace Alis.Reactive.Conformance.App.Care;

public sealed class ReceptionDoorController : Controller
{
    [HttpGet(CarePages.ReceptionDoor)]
    public IActionResult OfTheMoveIn() => View("/Care/MoveIn/ReceptionDoor.cshtml", new ReceptionDoor("Ben Okoro", "4B"));
}

public sealed record ReceptionDoor(string Visitor, string Apartment);

public static class ReceptionDoors
{
    public static readonly AppEvent Opened = AppEvent.Declare();
}
