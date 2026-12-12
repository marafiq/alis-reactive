using Alis.Reactive.Conformance.World;
using Microsoft.AspNetCore.Mvc;

namespace Alis.Reactive.Conformance.App.Refusals;

public sealed class OfferedStatusesController : Controller
{
    [HttpGet(RefusalPages.ResidentStatusesWithAnApostrophe)]
    public IActionResult WithAnApostrophe() => View("/Refusals/FusionComponents/OfferedStatuses.cshtml", Statuses("Gone to St Mary's"));

    [HttpGet(RefusalPages.ResidentStatusesInPlainText)]
    public IActionResult InPlainText() => View("/Refusals/FusionComponents/OfferedStatuses.cshtml", Statuses("Gone to St Marys"));

    private static OfferedStatuses Statuses(string away)
        => new([new ResidentWithAStatus("R-101", "Ann", "Admitted"), new ResidentWithAStatus("R-102", "Bo", away)], ["Admitted", away]);
}

public sealed record OfferedStatuses(IReadOnlyList<ResidentWithAStatus> Residents, IReadOnlyList<string> Statuses);

public sealed record ResidentWithAStatus(string ResidentId, string Name, string Status);
