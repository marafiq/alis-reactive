using Alis.Reactive.Conformance.App.World;
using Alis.Reactive.Conformance.World;
using Alis.Reactive.RequestsAndResponses;
using Alis.Reactive.TriggersAndPipelines;
using Alis.Reactive.Validation;
using Microsoft.AspNetCore.Mvc;

namespace Alis.Reactive.Conformance.App.Care;

public sealed class ServiceChargeApprovalController : Controller
{
    private ServiceChargeLedger Ledger => HttpContext.RequestServices.GetRequiredService<CurrentWorld>().Data.Owns(ServiceChargeLedger.Open);

    [HttpGet(CarePages.GridChargeApproval)]
    public IActionResult Review() => View("/Care/Grid/ServiceChargeApproval.cshtml", new ServiceChargeApproval { Rows = Ledger.Read() });

    [HttpPost(CareEndpoints.GridChargeCorrections)]
    [ValidateAntiForgeryToken]
    [AtTheAnswerGate]
    public IActionResult Post([FromBody] ServiceChargeApproval batch)
    {
        if (!ModelState.IsValid) return ValidationProblem(ModelState);
        var verdict = this.Validate<ServiceChargeApproval, ServiceChargeApprovalRules>(batch);
        if (!verdict.IsValid) return verdict.ToErrorResponse();

        var receipt = Ledger.Post(batch.Changes);
        return receipt is null ? Conflict("A charge changed in another review. Reload the grid before posting.") : Json(receipt);
    }
}

public sealed class ServiceChargeApproval
{
    public ServiceChargeRow[] Changes { get; set; } = [];

    public IReadOnlyList<ServiceChargeRow> Rows { get; init; } = [];
}

public sealed record ServiceChargeRow(string Id, string Resident, string Service, bool Overnight, int Units, string Note, int Revision);

public sealed record ServiceChargeReceipt(IReadOnlyList<ServiceChargeRow> Rows, string Message);

public sealed class ServiceChargeApprovalRules : ReactiveValidator<ServiceChargeApproval>
{
    public ServiceChargeApprovalRules()
    {
        RuleFor(batch => batch.Changes).NotEmpty().WithMessage("Edit at least one service charge.");
        RuleForEach(batch => batch.Changes).SetValidator(new ServiceChargeRowRules());
        RuleFor(batch => batch.Changes).Must(changes => changes.Sum(row => (long)row.Units) <= 12)
            .WithMessage("One approval can post up to 12 units across its changed charges.");
    }
}

internal sealed class ServiceChargeRowRules : ReactiveValidator<ServiceChargeRow>
{
    internal const int MinimumUnits = 1;
    internal const int MaximumUnits = 12;

    internal ServiceChargeRowRules()
    {
        RuleFor(row => row.Units).InclusiveBetween(MinimumUnits, MaximumUnits)
            .WithMessage($"Give each corrected charge {MinimumUnits} to {MaximumUnits} units.");
        RuleFor(row => row.Note).MinimumLength(12).WithMessage("Overnight escorts need a supervisor note of at least 12 characters.")
            .When(row => row.Overnight);
    }
}

internal static class ServiceChargeApprovalActions
{
    internal static readonly AppEvent PostStaged = AppEvent.Declare();
}

internal sealed class ServiceChargeLedger : IOwnedByAWorld
{
    private readonly Lock _gate = new();
    private ServiceChargeRow[] _rows =
    [
        new("SC-101", "Mara Ellis", "Overnight escort", true, 2, "Pending", 1),
        new("SC-102", "Inez Brooks", "Meal delivery", false, 3, "OK", 1),
        new("SC-103", "Owen Reed", "Day transport", false, 6, "Confirmed", 1),
        new("SC-104", "June Silva", "Resident activities", false, 10, "Approved session", 1),
        new("SC-105", "Milo Hart", "Meal delivery", false, 11, "Delivered", 1),
    ];

    internal static ServiceChargeLedger Open() => new();

    public void Take(Seed seed)
    {
        if (seed.Residents.Count == 0) return;
        lock (_gate)
        {
            _rows = _rows.Select((row, index) => index < seed.Residents.Count ? row with { Resident = seed.Residents[index] } : row).ToArray();
        }
    }

    internal IReadOnlyList<ServiceChargeRow> Read()
    {
        lock (_gate) return _rows.ToArray();
    }

    internal ServiceChargeReceipt? Post(IReadOnlyList<ServiceChargeRow> changes)
    {
        lock (_gate)
        {
            var edits = new Dictionary<string, ServiceChargeRow>(StringComparer.Ordinal);
            foreach (var changed in changes)
            {
                var current = Array.Find(_rows, row => row.Id == changed.Id);
                if (current is null || current.Revision != changed.Revision || current.Overnight != changed.Overnight
                    || !edits.TryAdd(current.Id, current with { Units = changed.Units, Note = changed.Note, Revision = current.Revision + 1 }))
                {
                    return null;
                }
            }

            _rows = _rows.Select(row => edits.TryGetValue(row.Id, out var edit) ? edit : row).ToArray();
            var noun = edits.Count == 1 ? "correction" : "corrections";
            return new ServiceChargeReceipt(_rows.ToArray(), $"Posted {edits.Count} {noun} · {edits.Values.Sum(row => row.Units)} units");
        }
    }
}
