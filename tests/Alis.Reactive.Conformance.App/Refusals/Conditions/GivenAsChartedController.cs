using Alis.Reactive.Conformance.World;
using Alis.Reactive.TriggersAndPipelines;
using Microsoft.AspNetCore.Mvc;

namespace Alis.Reactive.Conformance.App.Refusals;

public sealed class GivenAsChartedController : Controller
{
    [HttpGet(RefusalPages.GivenAsCharted)]
    public IActionResult Check() => View("/Refusals/Conditions/GivenAsCharted.cshtml", new GivenAsChartedCheck("Ada"));

    [HttpGet(ConditionEndpoints.GivenAsCharted)]
    public IActionResult Round()
    {
        var morning = new DoseOfTheRound("Morning", 1.0m, 1.00m);
        var evening = new DoseOfTheRound("Evening", 1.0m, 1.5m);
        return Json(new RoundOfDoses(morning, evening, [morning, evening], [1.0m, 2.0m]));
    }
}

public sealed record GivenAsChartedCheck(string Resident);

public sealed record RoundOfDoses(DoseOfTheRound Morning, DoseOfTheRound Evening, IReadOnlyList<DoseOfTheRound> Lines, IReadOnlyList<decimal> Strengths);

public sealed record DoseOfTheRound(string Round, decimal Charted, decimal Given);

public static class GivenAsChartedChecks
{
    public static readonly AppEvent Check = AppEvent.Declare();
}
