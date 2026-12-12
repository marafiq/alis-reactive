using Alis.Reactive.Conformance.World;
using Alis.Reactive.TriggersAndPipelines;
using Microsoft.AspNetCore.Mvc;

namespace Alis.Reactive.Conformance.App.Care;

public sealed class MedicationReminderController : Controller
{
    [HttpGet(CarePages.MedicationReminder)]
    public IActionResult Open() => View("/Care/Handover/MedicationReminder.cshtml", new MedicationReminder("Medication due", "Room 12 at 14:00"));
}

public sealed record MedicationReminder(string Title, string Detail);

public static class MedicationReminderReads
{
    public static readonly AppEvent Remind = AppEvent.Declare();
}
