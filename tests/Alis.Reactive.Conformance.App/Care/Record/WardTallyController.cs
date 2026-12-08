using Alis.Reactive.Conformance.World;
using Alis.Reactive.TriggersAndPipelines;
using Microsoft.AspNetCore.Mvc;

namespace Alis.Reactive.Conformance.App.Care;

public sealed class WardTallyController : Controller
{
    private const string PlainText = "text/plain";

    [HttpGet(CarePages.WardTally)]
    public IActionResult OfTheWard() => View("/Care/Record/WardTally.cshtml", new WardTally { Ward = "North", Σ = "12" });

    [HttpPost(WardTallyEndpoints.Totals)]
    public IActionResult Totals([FromForm] WardTally sent) => Content("Σ " + sent.Σ, PlainText);
}

public sealed class WardTally
{
    public string Ward { get; set; } = "";

    public string? Σ { get; set; }
}

public static class WardTallyEndpoints
{
    public const string Totals = CarePages.WardTally + "/totals";
}

public static class WardTallies
{
    public static readonly AppEvent SendTheNewTotal = AppEvent.Declare();

    public static readonly AppEvent SendTheTypedTotal = AppEvent.Declare();
}
