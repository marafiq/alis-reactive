using System.Globalization;
using System.Web.Mvc;
using Alis.Reactive.Conformance.World;
using Alis.Reactive.RequestsAndResponses;
using Alis.Reactive.Validation;

namespace Alis.Reactive.Conformance.App.Care;

public sealed class SupplyRestockController : Controller
{
    private const string PlainText = "text/plain";

    [HttpGet]
    [Address(CarePages.SupplyRestock)]
    public ActionResult OfTheCupboard() => View("/Care/Round/SupplyRestock.cshtml", new SupplyRestock());

    [HttpPost]
    [Address(CareEndpoints.SupplyRestocks)]
    public ActionResult Save(SupplyRestock restock)
    {
        var validation = this.Validate<SupplyRestock, SupplyRestockRules>(restock);
        if (!validation.IsValid) return validation.ToErrorResponse();
        return Content(restock.Item + ": " + restock.Count.ToString(CultureInfo.InvariantCulture), PlainText);
    }
}
