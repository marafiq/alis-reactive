using Alis.Reactive.Conformance.World;
using Alis.Reactive.RequestsAndResponses;
using Alis.Reactive.Validation;
using Microsoft.AspNetCore.Mvc;

namespace Alis.Reactive.Conformance.App.Care;

public sealed class VisitorLookupController : Controller
{
    private const string PlainText = "text/plain";

    [HttpGet(CarePages.VisitorLookup)]
    public IActionResult OfTheDesk() => View("/Care/Admission/VisitorLookup.cshtml", new VisitorLookup());

    [HttpGet(CareEndpoints.VisitorsFound)]
    public IActionResult Find([FromQuery] VisitorLookup lookup)
    {
        if (!Request.Query.ContainsKey(nameof(VisitorLookup.Name))) return Content("Name a visitor to find.", PlainText);
        var validation = this.Validate<VisitorLookup, VisitorLookupRules>(lookup);
        if (!validation.IsValid) return validation.ToErrorResponse();
        return Content("Found " + lookup.Name, PlainText);
    }
}

public sealed class VisitorLookup
{
    public string? Name { get; set; }
}

public sealed class VisitorLookupRules : ReactiveValidator<VisitorLookup>
{
    public VisitorLookupRules() => RuleFor(lookup => lookup.Name).NotNull().WithMessage("Name the visitor.");
}
