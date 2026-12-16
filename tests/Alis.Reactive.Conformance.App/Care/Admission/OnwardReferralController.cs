using System.Globalization;
using Alis.Reactive.Conformance.World;
using Alis.Reactive.RequestsAndResponses;
using Alis.Reactive.Validation;
using Microsoft.AspNetCore.Mvc;

namespace Alis.Reactive.Conformance.App.Care;

public sealed class OnwardReferralController : Controller
{
    private const string PlainText = "text/plain";

    [HttpGet(CarePages.OnwardReferral)]
    public IActionResult OfAResident() => View("/Care/Admission/OnwardReferral.cshtml", new Referral());

    [HttpPost(CareEndpoints.OnwardReferrals)]
    public IActionResult Refer([FromBody] Referral referral)
    {
        var validation = this.Validate<Referral, ReferralRules>(referral);
        if (!validation.IsValid) return validation.ToErrorResponse();
        return Content("Onward " + referral.Onward?.Status + ", " + referral.Onward?.Copies.ToString(CultureInfo.InvariantCulture) + " copy", PlainText);
    }
}

public sealed class Referral
{
    public string Status { get; set; } = "ready";

    public Referral? Onward { get; set; }

    public int Copies { get; set; }
}

public sealed class ReferralRules : ReactiveValidator<Referral>
{
    public ReferralRules() => RuleFor(referral => referral.Onward!.Status).Equal("ready").WithMessage("The onward referral is not ready.");
}
