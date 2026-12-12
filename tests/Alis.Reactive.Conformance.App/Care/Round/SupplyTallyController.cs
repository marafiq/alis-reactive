using System.Globalization;
using Alis.Reactive.Conformance.World;
using Alis.Reactive.RequestsAndResponses;
using Alis.Reactive.Validation;
using Microsoft.AspNetCore.Mvc;

namespace Alis.Reactive.Conformance.App.Care;

public sealed class SupplyTallyController : Controller
{
    private const string PlainText = "text/plain";

    [HttpGet(CarePages.SupplyTally)]
    public IActionResult OfTheCupboard() => View("/Care/Round/SupplyTally.cshtml", new SupplyTally());

    [HttpPost(CareEndpoints.SupplyTallies)]
    public IActionResult Save([FromBody] SupplyTally tally)
    {
        var validation = this.Validate<SupplyTally, SupplyTallyRules>(tally);
        if (!validation.IsValid) return validation.ToErrorResponse();
        return Content(tally.Item + ": " + tally.Tally.Count.ToString(CultureInfo.InvariantCulture), PlainText);
    }
}

public sealed class SupplyTally
{
    public string? Item { get; set; }

    public TallyCount Tally { get; set; } = new();
}

public sealed record TallyCount(int Count = 0);

public sealed class SupplyTallyRules : ReactiveValidator<SupplyTally>
{
    public SupplyTallyRules() => RuleFor(tally => tally.Item).NotEmpty().WithMessage("Name the item.");
}
