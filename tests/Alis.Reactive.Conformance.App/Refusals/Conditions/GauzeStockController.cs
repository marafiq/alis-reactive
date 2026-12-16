using Alis.Reactive.Conformance.World;
using Alis.Reactive.TriggersAndPipelines;
using Microsoft.AspNetCore.Mvc;

namespace Alis.Reactive.Conformance.App.Refusals;

public sealed class GauzeStockController : Controller
{
    [HttpGet(RefusalPages.GauzeStock)]
    public IActionResult Stock() => View("/Refusals/Conditions/GauzeStock.cshtml", new StockCheck("Gauze"));

    [HttpGet(RefusalPages.GauzeBatches)]
    public IActionResult Batches() => View("/Refusals/Conditions/GauzeBatches.cshtml", new StockCheck("Gauze"));

    [HttpGet(ConditionEndpoints.GauzeStock)]
    public IActionResult Counted() => Json(new SupplyStock("Gauze", 10, [6, 4]));
}

public sealed record StockCheck(string Supply);

public sealed record SupplyStock(string Supply, int Count, IReadOnlyList<int> Batches);

public static class StockChecks
{
    public static readonly AppEvent Check = AppEvent.Declare();

    public static readonly AppEvent CountTheBatches = AppEvent.Declare();
}
