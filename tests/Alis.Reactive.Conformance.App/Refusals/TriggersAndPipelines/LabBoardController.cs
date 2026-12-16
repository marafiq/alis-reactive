using Alis.Reactive.Conformance.World;
using Alis.Reactive.TriggersAndPipelines;
using Microsoft.AspNetCore.Mvc;

namespace Alis.Reactive.Conformance.App.Refusals;

public sealed class LabBoardController : Controller
{
    private const string Views = "/Refusals/TriggersAndPipelines/";

    private static readonly LabBoard WardThree = new("Ward 3 labs");

    [HttpGet(RefusalPages.LabBoardHearingTheMount)]
    public IActionResult HearingTheMount() => View(Views + "LabBoardHearingTheMount.cshtml", WardThree);

    [HttpGet(RefusalPages.LabBoardHearingTheRelease)]
    public IActionResult HearingTheRelease() => View(Views + "LabBoardHearingTheRelease.cshtml", WardThree);

    [HttpGet(RefusalPages.LabBoardNamedReady)]
    public IActionResult NamedReady() => View(Views + "LabBoardNamedReady.cshtml", WardThree);

    [HttpGet(RefusalPages.LabBoardOfResultsIn)]
    public IActionResult OfResultsIn() => View(Views + "LabBoardOfResultsIn.cshtml", WardThree);
}

public sealed record LabBoard(string Ward);

public static class MountedLabBoards
{
    public static readonly AppEvent Mounted = AppEvent.Declare(name: "alis:mount");
}

public static class ReleasedLabBoards
{
    public static readonly AppEvent Released = AppEvent.Declare(name: "alis:unmount");
}

public static class ReadyLabBoards
{
    public static readonly AppEvent Ready = AppEvent.Declare();
}

public static class LabBoards
{
    public static readonly AppEvent ResultsIn = AppEvent.Declare();
}
