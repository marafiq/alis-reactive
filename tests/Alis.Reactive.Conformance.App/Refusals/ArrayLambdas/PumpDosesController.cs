using Alis.Reactive.Conformance.World;
using Microsoft.AspNetCore.Mvc;

namespace Alis.Reactive.Conformance.App.Refusals;

public sealed class PumpDosesController : Controller
{
    private const double MilligramsAKilogram = 0.1;
    private const double Kilograms = 73;

    [HttpGet(RefusalPages.PumpSettingMatched)]
    public IActionResult PumpCheck() => View("/Refusals/ArrayLambdas/PumpCheck.cshtml", new PumpRound("Morning"));

    [HttpGet(RefusalPages.PrescriptionMatched)]
    public IActionResult PrescriptionCheck() => View("/Refusals/ArrayLambdas/PrescriptionCheck.cshtml", new PumpRound("Morning"));

    [HttpGet(ArrayLambdaEndpoints.PumpDoses)]
    public IActionResult Doses() => Json(new List<PumpDose>
    {
        new("Heparin", MilligramsAKilogram * Kilograms),
        new("Insulin", 5),
    });
}

public sealed record PumpRound(string Round);

public sealed record PumpDose(string Medicine, double Milligrams);
