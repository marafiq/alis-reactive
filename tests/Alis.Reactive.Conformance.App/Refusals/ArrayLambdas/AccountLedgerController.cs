using Alis.Reactive.Conformance.World;
using Microsoft.AspNetCore.Mvc;

namespace Alis.Reactive.Conformance.App.Refusals;

public sealed class AccountLedgerController : Controller
{
    private const long TheLastWholeNumberJavaScriptHolds = 9007199254740991L;

    [HttpGet(RefusalPages.AccountLedgerClosedPastWholeNumbers)]
    public IActionResult ClosedPastWholeNumbers()
        => View("/Refusals/ArrayLambdas/AccountLedger.cshtml", new AccountLedger(TheLastWholeNumberJavaScriptHolds + 2));

    [HttpGet(RefusalPages.AccountLedgerClosedWithinWholeNumbers)]
    public IActionResult ClosedWithinWholeNumbers()
        => View("/Refusals/ArrayLambdas/AccountLedger.cshtml", new AccountLedger(TheLastWholeNumberJavaScriptHolds));

    [HttpGet(ArrayLambdaEndpoints.AccountLedgerEntries)]
    public IActionResult Entries() => Json(new List<LedgerEntry>
    {
        new(TheLastWholeNumberJavaScriptHolds),
        new(12),
        new(TheLastWholeNumberJavaScriptHolds),
    });
}

public sealed record AccountLedger(long Closed);

public sealed record LedgerEntry(long Account);
