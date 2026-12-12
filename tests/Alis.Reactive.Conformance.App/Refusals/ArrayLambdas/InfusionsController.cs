using Alis.Reactive.Conformance.World;
using Microsoft.AspNetCore.Mvc;

namespace Alis.Reactive.Conformance.App.Refusals;

public sealed class InfusionsController : Controller
{
    [HttpGet(RefusalPages.InfusionsAtTheBolus)]
    public IActionResult BolusCheck() => View("/Refusals/ArrayLambdas/InfusionBolusCheck.cshtml", new InfusionRound("Morning"));

    [HttpGet(RefusalPages.InfusionVolumesTotalled)]
    public IActionResult VolumeTotal() => View("/Refusals/ArrayLambdas/InfusionVolumeTotal.cshtml", new InfusionRound("Morning"));

    [HttpGet(RefusalPages.InfusionFlushesTotalled)]
    public IActionResult FlushTotal() => View("/Refusals/ArrayLambdas/InfusionFlushTotal.cshtml", new InfusionRound("Morning"));

    [HttpGet(RefusalPages.TheInfusionRound)]
    public IActionResult Round() => View("/Refusals/ArrayLambdas/InfusionRound.cshtml", new InfusionRound("Morning"));

    [HttpGet(ArrayLambdaEndpoints.Infusions)]
    public IActionResult Infusions() => Json(new List<Infusion>
    {
        new("Saline", 0.1f, 0.1f, 0.1m),
        new("Heparin", 0.2f, null, 0.2m),
    });
}

public sealed record InfusionRound(string Round);

public sealed record Infusion(string Medicine, float Millilitres, float? Flush, decimal Prescribed);
