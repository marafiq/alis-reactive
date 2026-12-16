using System.Globalization;
using Alis.Reactive.Conformance.World;
using Alis.Reactive.TriggersAndPipelines;
using Microsoft.AspNetCore.Mvc;

namespace Alis.Reactive.Conformance.App.Care;

public sealed class WardDeskController : Controller
{
    private const string PlainText = "text/plain";

    [HttpGet(CarePages.WardDesk)]
    public IActionResult Desk() => View("/Care/Record/WardDesk.cshtml", new WardDesk("North ward", [RecordScripts.WardList, RecordScripts.NoteEditor, RecordScripts.TallyBoard]));

    [HttpGet(CareEndpoints.WardCodes)]
    public IActionResult Codes([FromQuery] WardCodes sent) => Content(string.Join(",", sent.Codes), PlainText);

    [HttpGet(CareEndpoints.WardPanel)]
    public IActionResult Panel() => NoContent();

    [HttpGet(CareEndpoints.WardNote)]
    public IActionResult Note([FromQuery] WardNoteQuery sent) => Json(new EditedNote { Name = sent.Name ?? "" });

    [HttpGet(CareEndpoints.WardTally)]
    public IActionResult Tally([FromQuery] TallyQuery sent) => Content(sent.Count.ToString(CultureInfo.InvariantCulture), PlainText);
}

public sealed record WardDesk(string Ward, IReadOnlyList<string> Scripts) : IScriptedRecordPage;

public sealed class WardCodes
{
    public List<string> Codes { get; set; } = [];
}

public sealed class WardNoteQuery
{
    public string? Name { get; set; }
}

public sealed class TallyQuery
{
    public int Count { get; set; }
}

public static class WardDeskButtons
{
    public static readonly AppEvent SendCodes = AppEvent.Declare();

    public static readonly AppEvent LoadPanel = AppEvent.Declare();

    public static readonly AppEvent LoadDrawnPanel = AppEvent.Declare();

    public static readonly AppEvent OpenNote = AppEvent.Declare();

    public static readonly AppEvent AnnounceTally = AppEvent.Declare();
}
