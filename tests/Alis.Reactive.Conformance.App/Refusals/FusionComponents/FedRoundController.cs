using Alis.Reactive.Conformance.World;
using Microsoft.AspNetCore.Mvc;

namespace Alis.Reactive.Conformance.App.Refusals;

public sealed class FedRoundController : Controller
{
    private const string Round = "/Refusals/FusionComponents/FedRound.cshtml";

    [HttpGet(RefusalPages.FedRoundByDataManager)]
    public IActionResult ByDataManager() => View(Round, new FedRound(true, Doses()));

    [HttpGet(RefusalPages.FedRoundByList)]
    public IActionResult ByList() => View(Round, new FedRound(false, Doses()));

    private static IReadOnlyList<FedDose> Doses() => [new FedDose("Aspirin", "Due")];
}

public sealed record FedRound(bool FedByDataManager, IReadOnlyList<FedDose> Doses);

public sealed record FedDose(string Medicine, string Status);
