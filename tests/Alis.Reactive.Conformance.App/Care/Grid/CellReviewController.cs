using Alis.Reactive.Conformance.World;
using Alis.Reactive.Fusion.FusionComponents;
using Alis.Reactive.TriggersAndPipelines;
using Microsoft.AspNetCore.Mvc;

namespace Alis.Reactive.Conformance.App.Care;

public sealed class CellReviewController : Controller
{
    private readonly VisitHandoverSchedule _schedule = new(
    [
        new("Mara Ellis", "Oak", "Breakfast support", "Courtyard walk", "Art group"),
        new("Hugo Ives", "Oak", "Dressing support", "Reading visit", "Garden club"),
        new("Nina Rao", "Pine", "Breakfast visit", "Music group", "Speech practice"),
    ]);

    [HttpGet(CarePages.GridCellReview)]
    public IActionResult Schedule() => View("/Care/Grid/CellReview.cshtml", _schedule);

    [HttpGet(CarePages.GridVisitSwap)]
    public IActionResult Swap() => View("/Care/Grid/VisitSwap.cshtml", _schedule);

    [HttpPost(CellReviewEvents.PreviewUrl)]
    public IActionResult Preview([FromBody] MarkedVisits? selection)
    {
        if (!ModelState.IsValid || selection?.Rows is null) return BadRequest();
        var handover = new List<string>();
        foreach (var selected in selection.Rows)
        {
            if (selected is null || selected.CellIndexes is null || selected.RowIndex < 0 || selected.RowIndex >= _schedule.Residents.Count) return BadRequest();
            if (selected.CellIndexes.Any(index => index < 0 || index > 4)) return BadRequest();
            var resident = _schedule.Residents[selected.RowIndex];
            var visits = selected.CellIndexes.Select(resident.VisitAt).OfType<string>().ToList();
            if (visits.Count > 0) handover.Add($"{resident.Name}: {string.Join(", ", visits)}.");
        }
        return Content(handover.Count == 0 ? "No visits marked for handover." : string.Join(" ", handover), "text/plain");
    }
}

public sealed record VisitHandoverSchedule(IReadOnlyList<ResidentVisits> Residents);

public sealed record ResidentVisits(string Name, string Wing, string Early, string Midmorning, string Afternoon)
{
    public string? VisitAt(int column) => column switch
    {
        1 => Early,
        2 => Midmorning,
        3 => Afternoon,
        _ => null,
    };
}

public sealed class MarkedVisits
{
    public required IReadOnlyList<FusionGridSelectedCell> Rows { get; init; }
}

public static class CellReviewEvents
{
    public const string PreviewUrl = CarePages.GridCellReview + "/preview";

    public static readonly AppEvent MarkOakMornings = AppEvent.Declare();
    public static readonly AppEvent MarkPineSpeechPractice = AppEvent.Declare();

    public static readonly AppEvent MarkEscortVisits = AppEvent.Declare();
    public static readonly AppEvent ChooseCourtyardWalk = AppEvent.Declare();
    public static readonly AppEvent ToggleCourtyardWalk = AppEvent.Declare();
    public static readonly AppEvent ClearResidents = AppEvent.Declare();
    public static readonly AppEvent ClearMarks = AppEvent.Declare();

    public static readonly AppEvent Preview = AppEvent.Declare();
}
