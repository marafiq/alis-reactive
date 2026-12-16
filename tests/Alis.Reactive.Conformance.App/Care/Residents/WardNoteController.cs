using Alis.Reactive.Conformance.World;
using Alis.Reactive.TriggersAndPipelines;
using Microsoft.AspNetCore.Mvc;

namespace Alis.Reactive.Conformance.App.Care;

public sealed class WardNoteController : Controller
{
    [HttpGet(CarePages.WardNote)]
    public IActionResult Check() => View("/Care/Residents/WardNote.cshtml", new WardNoteCheck("Ada"));

    [HttpGet(WardNoteEndpoints.Note)]
    public IActionResult Note() => Json(new WardNoteFigures("abc", 4, null, 2, 1, -0.0, 0.0, [0.0, 0.5]));
}

public sealed record WardNoteCheck(string Resident);

public sealed record WardNoteFigures(string Text, int Fewest, int? Pain, int? Score, int? Threshold, double Drift, double Baseline, IReadOnlyList<double> Baselines);

public static class WardNoteChecks
{
    public static readonly AppEvent Check = AppEvent.Declare();
}

public static class WardNoteEndpoints
{
    private const string Root = CarePages.Area + "residents/ward-note/";

    public const string Note = Root + "note";
}
