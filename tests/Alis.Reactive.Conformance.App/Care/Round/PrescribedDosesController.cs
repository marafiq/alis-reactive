using System.Globalization;
using Alis.Reactive.Conformance.World;
using Alis.Reactive.RequestsAndResponses;
using Alis.Reactive.Validation;
using Microsoft.AspNetCore.Mvc;

namespace Alis.Reactive.Conformance.App.Care;

public sealed class PrescribedDosesController(PrescribedMaximum maximum) : Controller
{
    private const string PlainText = "text/plain";

    [HttpGet(CarePages.PrescribedDoses)]
    public IActionResult ForRuth()
    {
        maximum.Units = PrescribedMaximum.Ruths;
        return View("/Care/Round/PrescribedDoses.cshtml", new PrescribedDoseRound());
    }

    [HttpGet(CareEndpoints.BensDoseCard)]
    public IActionResult BensCard()
    {
        maximum.Units = PrescribedMaximum.Bens;
        return PartialView("/Care/Round/PrescribedDoseCard.cshtml", new PrescribedDose());
    }

    [HttpPost(CareEndpoints.RuthsDoses)]
    public IActionResult GiveRuths([FromForm] PrescribedDose dose)
    {
        maximum.Units = PrescribedMaximum.Ruths;
        return Given("Ruth", dose);
    }

    [HttpPost(CareEndpoints.BensDoses)]
    public IActionResult GiveBens([FromForm] PrescribedDose dose)
    {
        maximum.Units = PrescribedMaximum.Bens;
        return Given("Ben", dose);
    }

    private IActionResult Given(string resident, PrescribedDose dose)
    {
        var validation = this.Validate<PrescribedDose, PrescribedDoseRules>(dose);
        if (!validation.IsValid) return validation.ToErrorResponse();
        return Content(resident + ": " + dose.Amount.ToString(CultureInfo.InvariantCulture) + " units", PlainText);
    }
}
