using Alis.Reactive.Conformance.World;
using Microsoft.AspNetCore.Mvc;

namespace Alis.Reactive.Conformance.App.Care;

public sealed class HandoverOrderController : Controller
{
    [HttpGet(CarePages.CarerHandoverUnassigned)]
    public IActionResult Unassigned() => View("/Care/Residents/HandoverOrder.cshtml", new HandoverOrder("Night", HandoverOrderEndpoints.UnassignedResidents));

    [HttpGet(CarePages.CarerHandoverAssigned)]
    public IActionResult Assigned() => View("/Care/Residents/HandoverOrder.cshtml", new HandoverOrder("Day", HandoverOrderEndpoints.AssignedResidents));

    [HttpGet(HandoverOrderEndpoints.UnassignedResidents)]
    public IActionResult UnassignedResidents() => Json(new List<OrderedResident> { new(12, null) });

    [HttpGet(HandoverOrderEndpoints.AssignedResidents)]
    public IActionResult AssignedResidents() => Json(new List<OrderedResident> { new(12, new OrderedCarer("Ada")) });
}

public sealed record HandoverOrder(string Shift, string Residents);

public sealed record OrderedResident(int Room, OrderedCarer? Carer);

public sealed record OrderedCarer(string Name);

public static class HandoverOrderEndpoints
{
    public const string UnassignedResidents = CarePages.CarerHandoverUnassigned + "/residents";

    public const string AssignedResidents = CarePages.CarerHandoverAssigned + "/residents";
}
