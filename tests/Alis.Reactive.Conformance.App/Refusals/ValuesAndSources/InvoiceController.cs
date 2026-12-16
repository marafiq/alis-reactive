using System;
using System.Globalization;
using Alis.Reactive.Conformance.World;
using Alis.Reactive.TriggersAndPipelines;
using Microsoft.AspNetCore.Mvc;

namespace Alis.Reactive.Conformance.App.Refusals;

public sealed class InvoiceController : Controller
{
    private const long TheLastWholeNumberJavaScriptHolds = 9007199254740991L;
    private const long PastTheWholeNumbersJavaScriptHolds = TheLastWholeNumberJavaScriptHolds + 2;
    private const long IssuedCents = 1250L;

    [HttpGet(RefusalPages.InvoiceCorrectedPastWholeNumbers)]
    public IActionResult CorrectedPastWholeNumbers()
        => View("/Refusals/ValuesAndSources/Invoice.cshtml", new InvoiceChoice("Ada Hart", new Invoice { Cents = IssuedCents }, new Invoice { Cents = PastTheWholeNumbersJavaScriptHolds }));

    [HttpGet(RefusalPages.InvoiceCorrectedWithinWholeNumbers)]
    public IActionResult CorrectedWithinWholeNumbers()
        => View("/Refusals/ValuesAndSources/Invoice.cshtml", new InvoiceChoice("Ada Hart", new Invoice { Cents = IssuedCents }, new Invoice { Cents = TheLastWholeNumberJavaScriptHolds }));

    [HttpPost(InvoiceEndpoints.Sent)]
    public IActionResult Sent([FromBody] InvoiceSent sent) => Content(sent.Invoice.Cents.ToString(CultureInfo.InvariantCulture), "text/plain");
}

public sealed record InvoiceChoice(string Resident, Invoice Issued, Invoice Corrected);

public sealed class Invoice
{
    public Int128 Cents { get; set; }
}

public sealed class InvoiceSent
{
    public Invoice Invoice { get; set; } = new();
}

public sealed class InvoiceQuery
{
    public bool Corrected { get; set; } = true;
}

public static class InvoiceEndpoints
{
    public const string Sent = RefusalPages.Area + "values-and-sources/invoice/sent";
}

public static class InvoiceButtons
{
    public static readonly AppEvent Send = AppEvent.Declare();
}
