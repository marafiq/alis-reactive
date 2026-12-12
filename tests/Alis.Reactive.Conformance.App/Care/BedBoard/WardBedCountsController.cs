using Alis.Reactive.Conformance.App.World;
using Alis.Reactive.Conformance.World;
using Alis.Reactive.RequestsAndResponses;
using Alis.Reactive.TriggersAndPipelines;
using Alis.Reactive.Validation;
using Microsoft.AspNetCore.Mvc;

namespace Alis.Reactive.Conformance.App.Care;

public sealed class WardBedCountsController : Controller
{
    private WardBedLedger Ledger => HttpContext.RequestServices.GetRequiredService<CurrentWorld>().Data.Owns(WardBedLedger.Open);

    [HttpGet(CarePages.WardBedCounts)]
    public IActionResult Review() => View("/Care/BedBoard/WardBedCounts.cshtml", new WardBedCounts { Rows = Ledger.Read() });

    [HttpPost(CareEndpoints.WardBedCounts)]
    [ValidateAntiForgeryToken]
    public IActionResult Save([FromBody] WardBedCounts batch)
    {
        if (!ModelState.IsValid) return ValidationProblem(ModelState);
        var verdict = this.Validate<WardBedCounts, WardBedCountRules>(batch);
        if (!verdict.IsValid) return verdict.ToErrorResponse();
        return Json(Ledger.Save(batch.Changes));
    }
}

public sealed class WardBedCounts
{
    public WardBedCount[] Changes { get; set; } = [];

    public IReadOnlyList<WardBedCount> Rows { get; init; } = [];
}

public sealed record WardBedCount(string Id, string Ward, int Beds);

public sealed record WardBedReceipt(IReadOnlyList<WardBedCount> Rows, string Message);

public sealed class WardBedCountRules : ReactiveValidator<WardBedCounts>
{
    public WardBedCountRules()
    {
        RuleForEach(batch => batch.Changes).SetValidator(new WardBedRules());
    }
}

internal sealed class WardBedRules : ReactiveValidator<WardBedCount>
{
    internal WardBedRules()
    {
        RuleFor(ward => ward.Beds).GreaterThan(0);
    }
}

internal static class WardBedCountsActions
{
    internal static readonly AppEvent Save = AppEvent.Declare();
}

internal sealed class WardBedLedger : IOwnedByAWorld
{
    private readonly Lock _gate = new();
    private WardBedCount[] _rows =
    [
        new("W-1", "East wing", 2),
        new("W-2", "North wing", 4),
    ];

    internal static WardBedLedger Open() => new();

    public void Take(Seed seed)
    {
    }

    internal IReadOnlyList<WardBedCount> Read()
    {
        lock (_gate) return _rows.ToArray();
    }

    internal WardBedReceipt Save(IReadOnlyList<WardBedCount> changes)
    {
        lock (_gate)
        {
            _rows = _rows.Select(row => changes.FirstOrDefault(change => change.Id == row.Id) ?? row).ToArray();
            return new WardBedReceipt(_rows.ToArray(), "Saved " + string.Join("; ", changes.Select(change => change.Ward + " · " + change.Beds + (change.Beds == 1 ? " bed" : " beds"))));
        }
    }
}
