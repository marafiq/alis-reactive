using System.Globalization;
using System.Linq;
using System.Text.Json.Serialization;
using Alis.Reactive.Conformance.World;
using Alis.Reactive.RequestsAndResponses;
using Alis.Reactive.Validation;
using Microsoft.AspNetCore.Mvc;

namespace Alis.Reactive.Conformance.App.Care;

public sealed class DoseScheduleController : Controller
{
    private const string PlainText = "text/plain";

    [HttpGet(CarePages.DoseSchedule)]
    public IActionResult OfTheRound() => View("/Care/Admission/DoseSchedule.cshtml", new DoseSchedule());

    [HttpPost(CareEndpoints.DoseSchedules)]
    public IActionResult Schedule([FromBody] DoseSchedule schedule)
    {
        var validation = this.Validate<DoseSchedule, DoseScheduleRules>(schedule);
        if (!validation.IsValid) return validation.ToErrorResponse();
        return Content(string.Join(", ", schedule.Doses.Select(dose => dose.ToString(CultureInfo.InvariantCulture))), PlainText);
    }
}

[JsonObjectCreationHandling(JsonObjectCreationHandling.Populate)]
public sealed class DoseSchedule
{
    public int[] Doses { get; set; } = [0];
}

public sealed class DoseScheduleRules : ReactiveValidator<DoseSchedule>
{
    public DoseScheduleRules() => RuleForEach(schedule => schedule.Doses).GreaterThan(0).WithMessage("Give a dose above 0.");
}
