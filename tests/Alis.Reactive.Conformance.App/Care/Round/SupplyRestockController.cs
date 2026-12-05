using System.Globalization;
using Alis.Reactive.Conformance.World;
using Alis.Reactive.RequestsAndResponses;
using Alis.Reactive.Validation;
using Microsoft.AspNetCore.Mvc;

namespace Alis.Reactive.Conformance.App.Care;

public sealed class SupplyRestockController : Controller
{
    private const string PlainText = "text/plain";

    [HttpGet(CarePages.SupplyRestock)]
    public IActionResult OfTheCupboard() => View("/Care/Round/SupplyRestock.cshtml", new SupplyRestock());

    [HttpPost(CareEndpoints.SupplyRestocks)]
    public IActionResult Save([FromForm] SupplyRestock restock)
    {
        var validation = this.Validate<SupplyRestock, SupplyRestockRules>(restock);
        if (!validation.IsValid) return validation.ToErrorResponse();
        return Content(restock.Item + ": " + restock.Count.ToString(CultureInfo.InvariantCulture), PlainText);
    }
}
