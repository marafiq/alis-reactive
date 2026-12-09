using Alis.Reactive.Conformance.World;
using Alis.Reactive.TriggersAndPipelines;
using Microsoft.AspNetCore.Mvc;

namespace Alis.Reactive.Conformance.App.Care;

public sealed class CareTimelineViewController : Controller
{
    [HttpGet(CarePages.CareTimelineView)]
    public IActionResult Open() => View("/Care/RecordContacts/CareTimelineView.cshtml", new CareTimelineView("Admitted 09:00", "Assessed 10:30"));
}

public sealed record CareTimelineView(string First, string Second);

public static class CareTimelineViewReads
{
    public static readonly AppEvent Read = AppEvent.Declare();
}
