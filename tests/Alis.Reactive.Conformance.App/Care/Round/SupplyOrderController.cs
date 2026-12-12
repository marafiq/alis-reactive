using Alis.Reactive.Conformance.World;
using Microsoft.AspNetCore.Mvc;

namespace Alis.Reactive.Conformance.App.Care;

public sealed class SupplyOrderController : Controller
{
    [HttpGet(CarePages.SupplyOrder)]
    public IActionResult Of(SupplyOrder order) => View("/Care/Round/SupplyOrder.cshtml", order);
}
