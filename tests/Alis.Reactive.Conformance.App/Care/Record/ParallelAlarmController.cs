using Alis.Reactive.Conformance.World;
using Microsoft.AspNetCore.Mvc;

namespace Alis.Reactive.Conformance.App.Care;

public sealed class ParallelAlarmController : Controller
{
    [HttpGet(CarePages.ParallelAlarm)]
    public IActionResult OfAResident() => View("/Care/Record/ParallelAlarm.cshtml", TheAlarm());

    [HttpGet(RefusalPages.ParallelAlarmWrittenAfterARequest)]
    public IActionResult WrittenAfterARequest() => View("/Refusals/Execution/ParallelAlarmWrittenAfterARequest.cshtml", TheAlarm());

    [HttpGet(ParallelAlarmEndpoints.Wards)]
    public IActionResult Wards() => NoContent();

    private static ParallelAlarm TheAlarm() => new("Ada Hart", "Door alarm");
}

public sealed record ParallelAlarm(string Resident, string Alarm);

public static class ParallelAlarmEndpoints
{
    public const string Wards = CarePages.ParallelAlarm + "/wards";
}
