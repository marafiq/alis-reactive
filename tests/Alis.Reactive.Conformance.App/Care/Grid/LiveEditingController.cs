using Alis.Reactive.Conformance.World;
using Alis.Reactive.TriggersAndPipelines;
using Microsoft.AspNetCore.Mvc;

namespace Alis.Reactive.Conformance.App.Care;

public sealed class LiveEditingController : Controller
{
    [HttpGet(CarePages.ServiceExceptions)]
    public IActionResult Queue() => View("/Care/Grid/LiveEditing.cshtml", new ServiceExceptions(Requests()));

    [HttpGet(CarePages.ServiceRequestHandover)]
    public IActionResult Handover() => View("/Care/Grid/ServiceRequestHandover.cshtml", new ServiceRequestHandover(Requests()));

    private static ServiceRequest[] Requests()
    {
        return
        [
            new("RX-11", "Medication", "Duty nurse", "Awaiting call"),
            new("LN-22", "Laundry", "Housekeeping", "On hold"),
            new("CB-33", "Callback", "Reception", "Duplicate"),
        ];
    }
}

public sealed record ServiceExceptions(IReadOnlyList<ServiceRequest> Requests);

public sealed record ServiceRequestHandover(IReadOnlyList<ServiceRequest> Requests);

public sealed record ServiceRequest(string Reference, string Service, string AssignedTo, string Status);

public static class ServiceQueueEvents
{
    public static readonly AppEvent Schedule = AppEvent.Declare();
    public static readonly AppEvent CloseDuplicate = AppEvent.Declare();
    public static readonly AppEvent CloseSelected = AppEvent.Declare();
    public static readonly AppEvent SaveDecision = AppEvent.Declare();
    public static readonly AppEvent AssignCover = AppEvent.Declare();
    public static readonly AppEvent Preview = AppEvent.Declare();
    public static readonly AppEvent ApplyHandover = AppEvent.Declare();
    public static readonly AppEvent ReceiveChanges = AppEvent.Declare();
}
