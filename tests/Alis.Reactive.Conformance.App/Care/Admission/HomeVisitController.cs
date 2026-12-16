using System.Globalization;
using Alis.Reactive.Conformance.World;
using Alis.Reactive.RequestsAndResponses;
using Alis.Reactive.Validation;
using Microsoft.AspNetCore.Mvc;

namespace Alis.Reactive.Conformance.App.Care;

public sealed class HomeVisitController : Controller
{
    private const string PlainText = "text/plain";

    [HttpGet(CarePages.HomeVisit)]
    public IActionResult OfTheHome() => View("/Care/Admission/HomeVisit.cshtml", new HomeVisit());

    [HttpPost(CareEndpoints.HomeVisits)]
    public IActionResult Count([FromBody] HomeVisit visit)
    {
        var validation = this.Validate<HomeVisit, HomeVisitRules>(visit);
        if (!validation.IsValid) return validation.ToErrorResponse();
        return Content(visit.Lead.Name + ": " + visit.Lead.Visits.ToString(CultureInfo.InvariantCulture), PlainText);
    }
}

public sealed class HomeVisit
{
    public VisitLead Lead { get; set; } = new("Ruth");
}

public sealed record VisitLead(string? Name = null, int Visits = 0);

public sealed class HomeVisitRules : ReactiveValidator<HomeVisit>
{
    public HomeVisitRules() => RuleFor(visit => visit.Lead.Name).NotNull().WithMessage("Name the lead.");
}
