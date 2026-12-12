using System.Globalization;
using Alis.Reactive.Conformance.World;
using Alis.Reactive.RequestsAndResponses;
using Alis.Reactive.Validation;
using Microsoft.AspNetCore.Mvc;

namespace Alis.Reactive.Conformance.App.Care;

public sealed class WarmthCheckController : Controller
{
    [HttpGet(CarePages.WarmthCheck)]
    public IActionResult Open() => View("/Care/Round/WarmthCheck.cshtml", new WarmthCheck());

    [HttpPost(CareEndpoints.WarmthChecks)]
    public IActionResult Save([FromBody] WarmthCheck? check)
    {
        if (check is null) return BadRequest();
        var validation = this.Validate<WarmthCheck, WarmthCheckRules>(check);
        if (!validation.IsValid) return validation.ToErrorResponse();
        return Content(check.Resident + " " + check.Temperature.ToString(CultureInfo.InvariantCulture), "text/plain");
    }
}

public sealed class WarmthCheck
{
    public string Resident { get; set; } = "Ada Brooks";

    public Half Temperature { get; set; }
}

public sealed class WarmthCheckRules : ReactiveValidator<WarmthCheck>
{
    public WarmthCheckRules()
    {
        RuleFor(check => check.Resident).NotEmpty().WithMessage("Name the resident.");
    }
}
