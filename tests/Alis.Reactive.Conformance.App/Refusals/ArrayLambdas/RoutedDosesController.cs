using Alis.Reactive.Conformance.World;
using Microsoft.AspNetCore.Mvc;

namespace Alis.Reactive.Conformance.App.Refusals;

public sealed class RoutedDosesController : Controller
{
    [HttpGet(RefusalPages.RouteCodesSummed)]
    public IActionResult RouteCodes() => View("/Refusals/ArrayLambdas/RouteCodes.cshtml", new RoutedRound("Morning"));

    [HttpGet(RefusalPages.RoutedUnitsSummed)]
    public IActionResult Units() => View("/Refusals/ArrayLambdas/RoutedUnits.cshtml", new RoutedRound("Morning"));

    [HttpGet(ArrayLambdaEndpoints.RoutedDoses)]
    public IActionResult Doses() => Json(new List<RoutedDose>
    {
        new("Insulin", 'I', 2),
        new("Paracetamol", 'O', 3),
    });
}

public sealed record RoutedRound(string Round);

public sealed record RoutedDose(string Medicine, char Route, int Units);
