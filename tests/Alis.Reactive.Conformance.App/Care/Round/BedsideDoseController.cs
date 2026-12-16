using Alis.Reactive.Conformance.World;
using Alis.Reactive.TriggersAndPipelines;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Alis.Reactive.Conformance.App.Care;

public sealed class BedsideDoseController : Controller
{
    [HttpGet(CarePages.BedsideDoseOfNoChartTheAppWrites)]
    public IActionResult OfNoChartTheAppWrites() => View("/Care/Round/BedsideDoseAgainstTheAppsChart.cshtml",
        new BedsideDose { Resident = "Ben Okafor", Chart = BedsideDoses.AppsChartOfAResidentWithNoChart, Statuses = TheStatuses() });

    [HttpGet(CarePages.BedsideDoseOfAMissedDoseTheAppWrites)]
    public IActionResult OfAMissedDoseTheAppWrites() => View("/Care/Round/BedsideDoseAgainstTheAppsChart.cshtml",
        new BedsideDose { Resident = "Ada Hart", Chart = BedsideDoses.AppsChartOfAResidentWithAMissedDose, Statuses = TheStatuses() });

    [HttpGet(BedsideDoses.AppsChartOfAResidentWithNoChart)]
    public IActionResult AppsChartOfAResidentWithNoChart() => Json(new BedsideAppsChartSearch { Resident = "Ben Okafor" });

    [HttpGet(BedsideDoses.AppsChartOfAResidentWithAMissedDose)]
    public IActionResult AppsChartOfAResidentWithAMissedDose() => Json(new BedsideAppsChartSearch { Resident = "Ada Hart", Chart = new BedsideAppsChart { Status = BedsideDoseStatus.Missed } });

    private static List<SelectListItem> TheStatuses() => new List<SelectListItem>
    {
        new("Due", nameof(BedsideDoseStatus.Due)),
        new("Given", nameof(BedsideDoseStatus.Given)),
        new("Missed", nameof(BedsideDoseStatus.Missed)),
    };
}

public sealed class BedsideDose
{
    public string Resident { get; init; } = "";

    public string Chart { get; init; } = "";

    public BedsideDoseStatus Status { get; set; }

    public IReadOnlyList<SelectListItem> Statuses { get; init; } = [];
}

public sealed class BedsideAppsChartSearch
{
    public string Resident { get; init; } = "";

    public BedsideAppsChart? Chart { get; init; }
}

public sealed class BedsideAppsChart
{
    public BedsideDoseStatus Status { get; init; }
}

public enum BedsideDoseStatus
{
    Due,

    Given,

    Missed,
}

public static class BedsideDoses
{
    private const string Root = CarePages.Area + "round/bedside-dose/";

    public const string AppsChartOfAResidentWithNoChart = Root + "chart-the-app-writes/none";

    public const string AppsChartOfAResidentWithAMissedDose = Root + "chart-the-app-writes/missed";

    public static readonly AppEvent CheckTheDose = AppEvent.Declare();
}
