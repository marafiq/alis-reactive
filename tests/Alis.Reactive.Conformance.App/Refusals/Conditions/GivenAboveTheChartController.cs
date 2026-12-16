using Alis.Reactive.Conformance.World;
using Alis.Reactive.TriggersAndPipelines;
using Microsoft.AspNetCore.Mvc;

namespace Alis.Reactive.Conformance.App.Refusals;

public sealed class GivenAboveTheChartController : Controller
{
    [HttpGet(RefusalPages.GivenAboveTheChart)]
    public IActionResult Check() => View("/Refusals/Conditions/GivenAboveTheChart.cshtml", new GivenAboveTheChartCheck("Ada"));

    [HttpGet(RefusalPages.GivenLinesAboveTheChart)]
    public IActionResult Lines() => View("/Refusals/Conditions/GivenLinesAboveTheChart.cshtml", new GivenAboveTheChartCheck("Ada"));

    [HttpGet(GivenAboveTheChartEndpoints.Round)]
    public IActionResult Round()
    {
        var morning = new DoseAgainstTheChart("Morning", 1.0000000000000000m, 1.0000000000000001m);
        return Json(new RoundAgainstTheChart(morning, [morning]));
    }
}

public sealed record GivenAboveTheChartCheck(string Resident);

public sealed record RoundAgainstTheChart(DoseAgainstTheChart Morning, IReadOnlyList<DoseAgainstTheChart> Lines);

public sealed record DoseAgainstTheChart(string Round, decimal Charted, decimal Given);

public static class GivenAboveTheChartChecks
{
    public static readonly AppEvent Check = AppEvent.Declare();
}

public static class GivenAboveTheChartEndpoints
{
    private const string Root = RefusalPages.Area + "conditions/given-above-the-chart/";

    public const string Round = Root + "round";
}
