using Alis.Reactive.Conformance.World;
using Alis.Reactive.TriggersAndPipelines;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Alis.Reactive.Conformance.App.Care;

public sealed class BedsideStatusController : Controller
{
    [HttpGet(CarePages.BedsideStatusAgainstTheChart)]
    public IActionResult AgainstTheChart() => View("/Care/Round/BedsideStatusAgainstTheChart.cshtml", new BedsideStatusCheck
    {
        Resident = "Ada Hart",
        Statuses =
        [
            new("Due", nameof(RoundStatus.Due)),
            new("Given", nameof(RoundStatus.Given)),
            new("Held", nameof(RoundStatus.Held)),
        ],
    });

    [HttpGet(BedsideStatusEndpoints.Chart)]
    public IActionResult Chart() => Json(new BedsideStatusChart(RoundStatus.Given, [RoundStatus.Given]));
}

public sealed class BedsideStatusCheck
{
    public string Resident { get; init; } = "";

    public RoundStatus Status { get; set; }

    public IReadOnlyList<SelectListItem> Statuses { get; init; } = [];
}

public sealed record BedsideStatusChart(RoundStatus Status, List<RoundStatus> Allowed);

public enum RoundStatus
{
    Due,

    Given,

    Held,
}

public static class BedsideStatusChecks
{
    public static readonly AppEvent Compare = AppEvent.Declare();
}

public static class BedsideStatusEndpoints
{
    private const string Root = CarePages.Area + "round/bedside-status/";

    public const string Chart = Root + "chart";
}
