using System.Globalization;
using Alis.Reactive.Conformance.World;
using Alis.Reactive.TriggersAndPipelines;
using Microsoft.AspNetCore.Mvc;

namespace Alis.Reactive.Conformance.App.Care;

public sealed class DoseNoteController : Controller
{
    private const string PlainText = "text/plain";

    [HttpGet(CarePages.DoseNote)]
    public IActionResult OfADose() => View("/Care/Round/DoseNote.cshtml", new DoseNoteDesk("Ada Hart", false));

    [HttpPost(DoseNotes.Bound)]
    public IActionResult Bound([FromBody] DoseNoteSent sent)
        => Content("Bound " + sent.Doses.Count.ToString(CultureInfo.InvariantCulture) + " " + (sent.Doses.Count > 0 ? sent.Doses[0].Note : "with no dose"), PlainText);
}

public sealed record DoseNoteDesk(string Resident, bool Late);

public sealed class DoseNoteSent
{
    public List<DoseNoteLine> Doses { get; init; } = [];
}

public sealed class DoseNoteLine
{
    public string Note { get; init; } = "unnoted";
}

public static class DoseNotes
{
    public const string Bound = CarePages.DoseNote + "/bound";

    public static readonly AppEvent Send = AppEvent.Declare();
}
