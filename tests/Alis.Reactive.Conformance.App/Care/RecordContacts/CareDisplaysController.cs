using Alis.Reactive.Conformance.World;
using Alis.Reactive.TriggersAndPipelines;
using Microsoft.AspNetCore.Mvc;

namespace Alis.Reactive.Conformance.App.Care;

public sealed class CareDisplaysController : Controller
{
    [HttpGet(CarePages.IntakeColumns)]
    public IActionResult IntakeColumns() => View("/Care/RecordContacts/IntakeColumns.cshtml", new CareDisplay { Title = "Fluid intake by hour" });

    [HttpGet(CarePages.WeightRange)]
    public IActionResult WeightRange() => View("/Care/RecordContacts/WeightRange.cshtml", new CareDisplay { Title = "Weight over the month" });

    [HttpGet(CarePages.NurseCallAerial)]
    public IActionResult NurseCallAerial() => View("/Care/RecordContacts/NurseCallAerial.cshtml", new CareDisplay { Title = "Nurse call aerial check" });

    [HttpGet(CarePages.PulseTrend)]
    public IActionResult PulseTrend() => View("/Care/RecordContacts/PulseTrend.cshtml", new CareDisplay { Title = "Pulse through the night" });

    [HttpGet(CarePages.RoomTemperature)]
    public IActionResult RoomTemperature() => View("/Care/RecordContacts/RoomTemperature.cshtml", new CareDisplay { Title = "Room temperature" });

    [HttpGet(CarePages.BathTemperature)]
    public IActionResult BathTemperature() => View("/Care/RecordContacts/BathTemperature.cshtml", new CareDisplay { Title = "Bath temperature" });

    [HttpGet(CarePages.VisitHours)]
    public IActionResult VisitHours() => View("/Care/RecordContacts/VisitHours.cshtml", new CareDisplay { Title = "Visits by day" });

    [HttpGet(CarePages.BedsByWard)]
    public IActionResult BedsByWard() => View("/Care/RecordContacts/BedsByWard.cshtml", new CareDisplay { Title = "Beds taken by ward" });

    [HttpGet(CarePages.WingMap)]
    public IActionResult WingMap() => View("/Care/RecordContacts/WingMap.cshtml", new CareDisplay { Title = "Wings of the home" });

    [HttpGet(CarePages.BloodSugar)]
    public IActionResult BloodSugar() => View("/Care/RecordContacts/BloodSugar.cshtml", new CareDisplay { Title = "Blood sugar over the week" });

    [HttpGet(CarePages.AdmissionsFlow)]
    public IActionResult AdmissionsFlow() => View("/Care/RecordContacts/AdmissionsFlow.cshtml", new CareDisplay { Title = "Admissions by ward" });

    [HttpGet(CarePages.MealsEaten)]
    public IActionResult MealsEaten() => View("/Care/RecordContacts/MealsEaten.cshtml", new CareDisplay { Title = "Meals eaten this week" });
}

public sealed class CareDisplay
{
    public required string Title { get; init; }
}

public static class CareDisplays
{
    public static readonly AppEvent PrintTheCheck = AppEvent.Declare();
}
