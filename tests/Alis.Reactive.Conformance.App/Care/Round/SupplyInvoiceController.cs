using System.Globalization;
using Alis.Reactive.Conformance.World;
using Alis.Reactive.RequestsAndResponses;
using Alis.Reactive.Validation;
using Microsoft.AspNetCore.Mvc;

namespace Alis.Reactive.Conformance.App.Care;

public sealed class SupplyInvoiceController : Controller
{
    private const string PlainText = "text/plain";

    [HttpGet(CarePages.SupplyInvoice)]
    public IActionResult FromTheSupplier() => View("/Care/Round/SupplyInvoice.cshtml", new SupplyInvoice());

    [HttpPost(CareEndpoints.SupplyInvoices)]
    public IActionResult Save([FromForm] SupplyInvoice received)
    {
        var validation = this.Validate<SupplyInvoice, SupplyInvoiceRules>(received);
        if (!validation.IsValid) return validation.ToErrorResponse();
        return Content(received.Supplier + ": " + received.Invoice.ToString(CultureInfo.InvariantCulture), PlainText);
    }
}
