using System.Globalization;
using System.Web.Mvc;
using Alis.Reactive.Conformance.World;
using Alis.Reactive.RequestsAndResponses;
using Alis.Reactive.Validation;

namespace Alis.Reactive.Conformance.App.Care;

public sealed class SupplyInvoiceController : Controller
{
    private const string PlainText = "text/plain";

    [HttpGet]
    [Address(CarePages.SupplyInvoice)]
    public ActionResult FromTheSupplier() => View("/Care/Round/SupplyInvoice.cshtml", new SupplyInvoice());

    [HttpPost]
    [Address(CareEndpoints.SupplyInvoices)]
    public ActionResult Save(SupplyInvoice received)
    {
        var validation = this.Validate<SupplyInvoice, SupplyInvoiceRules>(received);
        if (!validation.IsValid) return validation.ToErrorResponse();
        return Content(received.Supplier + ": " + received.Invoice.ToString(CultureInfo.InvariantCulture), PlainText);
    }
}
