using Alis.Reactive.Conformance.World;
using Microsoft.AspNetCore.Mvc;

namespace Alis.Reactive.Conformance.App.Care;

public sealed class MedicationRoundController : Controller
{
    [HttpGet(CarePages.MedicationRound)]
    public IActionResult Round() => View("/Care/RecordContacts/MedicationRound.cshtml", new MedicationRound { DosesGiven = 40 });
}

public sealed class MedicationRound
{
    public double DosesGiven { get; set; }
}
