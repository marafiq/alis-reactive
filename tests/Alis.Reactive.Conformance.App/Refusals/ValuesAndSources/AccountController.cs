using Alis.Reactive.Conformance.World;
using Microsoft.AspNetCore.Mvc;

namespace Alis.Reactive.Conformance.App.Refusals;

public sealed class AccountController : Controller
{
    private const long TheLastWholeNumberJavaScriptHolds = 9007199254740991L;
    private const long PastTheWholeNumbersJavaScriptHolds = TheLastWholeNumberJavaScriptHolds + 2;

    [HttpGet(RefusalPages.AccountFallingBackPastWholeNumbers)]
    public IActionResult FallingBackPastWholeNumbers()
        => View("/Refusals/ValuesAndSources/Account.cshtml", new ResidentAccount("Ada Hart", PastTheWholeNumbersJavaScriptHolds, TheLastWholeNumberJavaScriptHolds));

    [HttpGet(RefusalPages.AccountClosedPastWholeNumbers)]
    public IActionResult ClosedPastWholeNumbers()
        => View("/Refusals/ValuesAndSources/Account.cshtml", new ResidentAccount("Ada Hart", TheLastWholeNumberJavaScriptHolds, PastTheWholeNumbersJavaScriptHolds));

    [HttpGet(RefusalPages.AccountWithinWholeNumbers)]
    public IActionResult WithinWholeNumbers()
        => View("/Refusals/ValuesAndSources/Account.cshtml", new ResidentAccount("Ada Hart", TheLastWholeNumberJavaScriptHolds, TheLastWholeNumberJavaScriptHolds));
}

public sealed record ResidentAccount(string Resident, long Fallback, long Closed);

public sealed class AccountQuery
{
    public long? Account { get; set; }
}
