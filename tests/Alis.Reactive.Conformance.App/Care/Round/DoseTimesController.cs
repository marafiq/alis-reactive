using System.Globalization;
using Alis.Reactive.Conformance.World;
using Alis.Reactive.RequestsAndResponses;
using Alis.Reactive.Validation;
using Microsoft.AspNetCore.Mvc;

namespace Alis.Reactive.Conformance.App.Care;

public sealed class DoseTimesController : Controller
{
    private const string PlainText = "text/plain";

    [HttpGet(CarePages.DoseTimes)]
    public IActionResult OfTheDay() => View("/Care/Round/DoseTimes.cshtml", new DoseTimes());

    [HttpPost(CareEndpoints.DoseTimesSaved)]
    public IActionResult Save([FromForm] DoseTimes times)
    {
        var validation = this.Validate<DoseTimes, DoseTimesRules>(times);
        if (!validation.IsValid) return validation.ToErrorResponse();
        return Content(times.Nurse + ": " + string.Join(", ", times.Doses.OrderBy(dose => dose.Key, StringComparer.Ordinal)
            .Select(dose => dose.Key + " " + dose.Value.ToString(CultureInfo.InvariantCulture))), PlainText);
    }
}

public sealed class DoseTimes
{
    public string? Nurse { get; set; }

    public Dictionary<string, int> Doses { get; set; } = new(StringComparer.Ordinal) { ["am"] = 0, ["pm"] = 0 };
}

public sealed class DoseTimesRules : ReactiveValidator<DoseTimes>
{
    public DoseTimesRules() => RuleFor(times => times.Nurse).NotEmpty().WithMessage("Name the nurse.");
}
