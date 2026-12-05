using Alis.Reactive.Conformance.World;
using Alis.Reactive.Validation;
using Microsoft.AspNetCore.Mvc;

namespace Alis.Reactive.Conformance.App.Care;

public sealed class CoverChangeController : Controller
{
    private const string PlainText = "text/plain";

    [HttpGet(CarePages.CoverChange)]
    public IActionResult OfTheShift() => View("/Care/Admission/CoverChange.cshtml", new CoverChangeShift());

    [HttpPost(CareEndpoints.CoverChanges)]
    public IActionResult Save([FromForm] CoverChangeShift shift) => Content($"{shift.Resident}: {shift.Cover}", PlainText);
}

public sealed class CoverChangeShift
{
    public string? Resident { get; set; }

    public NightCover Cover { get; set; }
}

public sealed class CoverChangeRules : ReactiveValidator<CoverChangeShift>
{
    public CoverChangeRules() => RuleFor(shift => shift.Resident).NotEmpty().WithMessage("Name the resident.");
}
