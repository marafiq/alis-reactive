using System.Globalization;
using Alis.Reactive.Conformance.World;
using Alis.Reactive.RequestsAndResponses;
using Alis.Reactive.Validation;
using Microsoft.AspNetCore.Mvc;

namespace Alis.Reactive.Conformance.App.Care;

public sealed class LedgerCreditController : Controller
{
    private const string PlainText = "text/plain";

    [HttpGet(CarePages.LedgerCredit)]
    public IActionResult Open() => View("/Care/Round/LedgerCredit.cshtml", new LedgerCredit());

    [HttpPost(CareEndpoints.LedgerCredits)]
    public IActionResult Save([FromForm] LedgerCredit received)
    {
        var validation = this.Validate<LedgerCredit, LedgerCreditRules>(received);
        if (!validation.IsValid) return validation.ToErrorResponse();
        return Content(received.Resident + " " + received.Cents.ToString(null, CultureInfo.InvariantCulture), PlainText);
    }
}
