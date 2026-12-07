using System.Collections.Generic;
using System.Linq;
using Alis.Reactive.Conformance.World;
using Alis.Reactive.TriggersAndPipelines;
using Microsoft.AspNetCore.Mvc;

namespace Alis.Reactive.Conformance.App.Care;

public sealed class NightTimelineController : Controller
{
    [HttpGet(CarePages.NightTimeline)]
    public IActionResult OfTheRecord()
        => View("/Care/Record/NightTimeline.cshtml", new NightTimeline("Ada Hart", Enumerable.Range(1, 48).Select(check => $"Check {check}: settled").ToList()));
}

public sealed record NightTimeline(string Resident, IReadOnlyList<string> Checks);

public static class NightTimelines
{
    public static readonly AppEvent Scroll = AppEvent.Declare();

    public static readonly AppEvent Signed = AppEvent.Declare();
}
