using Alis.Reactive.Conformance.World;
using Alis.Reactive.Realtime;
using Microsoft.AspNetCore.Mvc;

namespace Alis.Reactive.Conformance.App.Refusals;

public sealed class NightNotesController : Controller
{
    [HttpGet(RefusalPages.NightNotes)]
    public IActionResult Notes() => View("/Refusals/Realtime/NightNotes.cshtml", new NightNotes("Willow"));
}

public sealed record NightNotes(string Ward);

public sealed class NightNoteLine : SignalRHub
{
    public static readonly SignalRSource<NightNoteLine> Live = At<NightNoteLine>(RefusalPages.NightNoteLine);

    public HubPush<string> Note => Push<string>();
}
