using Alis.Reactive.Conformance.World;
using Microsoft.AspNetCore.Mvc;

namespace Alis.Reactive.Conformance.App.Refusals;

public sealed class CareBandsController : Controller
{
    [HttpGet(RefusalPages.CareBandsByWeeklyFee)]
    public IActionResult ByWeeklyFee() => View("/Refusals/FusionComponents/CareBandsByWeeklyFee.cshtml", Choice());

    [HttpGet(RefusalPages.CareBandsByNumber)]
    public IActionResult ByNumber() => View("/Refusals/FusionComponents/CareBands.cshtml", Choice());

    private static CareBandChoice Choice() => new()
    {
        WeeklyFee = 1250.75m,
        BandNumber = 2,
        Bands = [new CareBand(1, "Residential", 950.5m), new CareBand(2, "Nursing", 1250.75m)],
    };
}

public sealed class CareBandChoice
{
    public decimal? WeeklyFee { get; set; }

    public int? BandNumber { get; set; }

    public IReadOnlyList<CareBand> Bands { get; set; } = [];
}

public sealed record CareBand(int Number, string Name, decimal WeeklyFee);
