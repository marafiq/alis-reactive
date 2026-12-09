using Alis.Reactive.Conformance.World;
using Alis.Reactive.TriggersAndPipelines;
using Microsoft.AspNetCore.Mvc;

namespace Alis.Reactive.Conformance.App.Care;

public sealed class IntakeScansController : Controller
{
    [HttpGet(CarePages.IntakeScans)]
    public IActionResult OfAResident() => View("/Care/Admission/IntakeScans.cshtml", new IntakeScans());

    [HttpPost(CarePages.IntakeScans)]
    public IActionResult Save([FromForm] IntakeScans intake)
        => Content(intake.Scan is null ? "No scan" : $"{intake.Scan.FileName} {intake.Scan.Length}", "text/plain");
}

public sealed class IntakeScans : IScriptedAdmissionPage
{
    public IFormFile? Scan { get; set; }

    IReadOnlyList<string> IScriptedAdmissionPage.Scripts => [AdmissionScripts.IntakeScanner];
}

public static class IntakeScanButtons
{
    public static readonly AppEvent Save = AppEvent.Declare();
}
