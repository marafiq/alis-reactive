using System.Web.Mvc;
using Alis.Reactive.Conformance.World;

namespace Alis.Reactive.Conformance.App.Care;

public sealed class SupplyOrderController : Controller
{
    [HttpGet]
    [Address(CarePages.SupplyOrder)]
    public ActionResult Of(SupplyOrder order) => View("/Care/Round/SupplyOrder.cshtml", order);
}
