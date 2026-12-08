using Alis.Reactive.Conformance.World;
using Alis.Reactive.TriggersAndPipelines;
using Microsoft.AspNetCore.Mvc;

namespace Alis.Reactive.Conformance.App.Care;

public sealed class DaySheetController : Controller
{
    [HttpGet(CarePages.DaySheet)]
    public IActionResult ForAResident() => View("/Care/Residents/DaySheetPage.cshtml", new DaySheetPage("Ada Hart", [ResidentsScripts.FramedDay]));
}

public sealed record DaySheetPage(string Resident, IReadOnlyList<string> Scripts) : IScriptedResidentsPage;

public static class DaySheets
{
    public static readonly AppEvent Carry = AppEvent.Declare();
}
