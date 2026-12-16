using Alis.Reactive.Conformance.World;
using Alis.Reactive.TriggersAndPipelines;
using Microsoft.AspNetCore.Mvc;

namespace Alis.Reactive.Conformance.App.Care;

public sealed class BillingController : Controller
{
    [HttpGet(CarePages.BillingWithUnitsPastAnInt)]
    public IActionResult WithUnitsPastAnInt() => View("/Care/Residents/Billing.cshtml", new Billing("March", BillingEndpoints.FiguresPastAnInt));

    [HttpGet(CarePages.BillingWithUnitsWithinAnInt)]
    public IActionResult WithUnitsWithinAnInt() => View("/Care/Residents/Billing.cshtml", new Billing("April", BillingEndpoints.FiguresWithinAnInt));

    [HttpGet(CarePages.BillingWithRefundsPastADecimal)]
    public IActionResult WithRefundsPastADecimal() => View("/Care/Residents/Billing.cshtml", new Billing("May", BillingEndpoints.FiguresWithRefundsPastADecimal));

    [HttpGet(CarePages.BillingWithRefundsPastADecimalsDigits)]
    public IActionResult WithRefundsPastADecimalsDigits() => View("/Care/Residents/Billing.cshtml", new Billing("June", BillingEndpoints.FiguresWithRefundsPastADecimalsDigits));

    [HttpGet(CarePages.BillingWithRefundsWithinADecimalsDigits)]
    public IActionResult WithRefundsWithinADecimalsDigits() => View("/Care/Residents/Billing.cshtml", new Billing("July", BillingEndpoints.FiguresWithRefundsWithinADecimalsDigits));

    [HttpGet(BillingEndpoints.FiguresPastAnInt)]
    public IActionResult FiguresPastAnInt() => Json(TheFigures([], 2_147_483_000, 1_000, -1_000));

    [HttpGet(BillingEndpoints.FiguresWithinAnInt)]
    public IActionResult FiguresWithinAnInt() => Json(TheFigures([], 2_147_483_000, 600));

    [HttpGet(BillingEndpoints.FiguresWithRefundsPastADecimal)]
    public IActionResult FiguresWithRefundsPastADecimal() => Json(TheFigures([decimal.MaxValue, 1m, -1m], 2_147_483_000, 600));

    [HttpGet(BillingEndpoints.FiguresWithRefundsPastADecimalsDigits)]
    public IActionResult FiguresWithRefundsPastADecimalsDigits() => Json(TheFigures([10000000000000000000000000000m, 0.1m, -10000000000000000000000000000m], 2_147_483_000, 600));

    [HttpGet(BillingEndpoints.FiguresWithRefundsWithinADecimalsDigits)]
    public IActionResult FiguresWithRefundsWithinADecimalsDigits() => Json(TheFigures([1000000000000000000000000000m, 0.1m, -1000000000000000000000000000m], 2_147_483_000, 600));

    private static BillingFigures TheFigures(decimal[] refunds, params int[] units) => new(
        [new BillingCharge(0.1m), new BillingCharge(0.2m)],
        [new BillingRate(0.1), new BillingRate(0.2)],
        [.. refunds.Select(amount => new BillingCharge(amount))],
        [.. units.Select(billed => new BillingUnits(billed))]);
}

public sealed record Billing(string Month, string Figures);

public sealed record BillingFigures(List<BillingCharge> Charges, List<BillingRate> Rates, List<BillingCharge> Refunds, List<BillingUnits> Units);

public sealed record BillingCharge(decimal Amount);

public sealed record BillingRate(double Hourly);

public sealed record BillingUnits(int Billed);

public static class BillingEndpoints
{
    private const string Root = CarePages.Area + "residents/billing/";

    public const string FiguresPastAnInt = Root + "figures/past-an-int";

    public const string FiguresWithinAnInt = Root + "figures/within-an-int";

    public const string FiguresWithRefundsPastADecimal = Root + "figures/refunds-past-a-decimal";

    public const string FiguresWithRefundsPastADecimalsDigits = Root + "figures/refunds-past-a-decimals-digits";

    public const string FiguresWithRefundsWithinADecimalsDigits = Root + "figures/refunds-within-a-decimals-digits";
}

public static class Billings
{
    public static readonly AppEvent Sum = AppEvent.Declare();
}
