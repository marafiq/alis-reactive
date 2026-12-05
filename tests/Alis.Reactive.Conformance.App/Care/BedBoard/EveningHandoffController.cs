using Alis.Reactive.Conformance.World;
using Alis.Reactive.TriggersAndPipelines;
using Microsoft.AspNetCore.Mvc;

namespace Alis.Reactive.Conformance.App.Care;

public sealed class EveningHandoffController : Controller
{
    [HttpGet(CarePages.EveningHandoff)]
    public IActionResult Board() => View("/Care/BedBoard/EveningHandoff.cshtml", new EveningHandoff(
        "Willow House",
        [
            new HandoffEntry("17:30", "Nora Finch", "Alder 12", "Meet family at reception", "Resident services"),
            new HandoffEntry("18:00", "Ellis Vale", "Birch 04", "Deliver large-print welcome pack", "Front desk"),
            new HandoffEntry("18:30", "Iris Bell", "Alder 08", "Confirm shuttle return", "Transport"),
            new HandoffEntry("19:15", "Otis Reed", "Birch 19", "Escort to library evening", "Life enrichment"),
        ]));
}

public sealed record EveningHandoff(string Community, IReadOnlyList<HandoffEntry> Entries);

public sealed record HandoffEntry(string Time, string Resident, string Room, string Task, string Team);

public sealed record HandoffExport(HandoffFormat Format);

public enum HandoffFormat
{
    Excel,
    Csv,
    Pdf,
}

public static class HandoffExports
{
    public static readonly AppEvent<HandoffExport> Requested = AppEvent.Declare<HandoffExport>();
}
