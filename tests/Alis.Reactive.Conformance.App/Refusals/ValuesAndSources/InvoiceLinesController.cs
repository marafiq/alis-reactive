using System.Collections.Generic;
using Alis.Reactive.Conformance.World;
using Alis.Reactive.Declarations;
using Alis.Reactive.TriggersAndPipelines;
using Microsoft.AspNetCore.Mvc;

namespace Alis.Reactive.Conformance.App.Refusals;

public sealed class InvoiceLinesController : Controller
{
    private const long TheLastWholeNumberJavaScriptHolds = 9007199254740991L;
    private const long PastTheWholeNumbersJavaScriptHolds = TheLastWholeNumberJavaScriptHolds + 2;
    private const long IssuedCents = 1250L;

    [HttpGet(RefusalPages.InvoiceLinesCorrectedPastWholeNumbers)]
    public IActionResult CorrectedPastWholeNumbers()
        => View("/Refusals/ValuesAndSources/InvoiceLines.cshtml", new InvoiceLinesChoice("Ada Hart", IssuedCents, PastTheWholeNumbersJavaScriptHolds));

    [HttpGet(RefusalPages.InvoiceLinesCorrectedWithinWholeNumbers)]
    public IActionResult CorrectedWithinWholeNumbers()
        => View("/Refusals/ValuesAndSources/InvoiceLines.cshtml", new InvoiceLinesChoice("Ada Hart", IssuedCents, TheLastWholeNumberJavaScriptHolds));

    [HttpPost(InvoiceLinesEndpoints.Sent)]
    public IActionResult Sent([FromBody] InvoiceLinesSent sent) => Content(sent.Lines[InvoiceLinesSent.Cents].ToString() ?? "", "text/plain");
}

public sealed record InvoiceLinesChoice(string Resident, long IssuedCents, long CorrectedCents);

public sealed class InvoiceLinesSent
{
    public const string Cents = "cents";

    [TypedDslExemption("The ledger keeps an invoice's lines as free-form entries of any JSON value.")]
    public Dictionary<string, object> Lines { get; set; } = new();
}

public static class InvoiceLinesEndpoints
{
    public const string Sent = RefusalPages.Area + "values-and-sources/invoice-lines/sent";
}

public static class InvoiceLinesButtons
{
    public static readonly AppEvent Send = AppEvent.Declare();
}
