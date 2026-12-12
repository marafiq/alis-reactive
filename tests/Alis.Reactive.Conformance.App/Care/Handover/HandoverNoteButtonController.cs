using Alis.Reactive.Conformance.World;
using Alis.Reactive.TriggersAndPipelines;
using Microsoft.AspNetCore.Mvc;

namespace Alis.Reactive.Conformance.App.Care;

public sealed class HandoverNoteButtonController : Controller
{
    [HttpGet(CarePages.HandoverNoteButton)]
    public IActionResult Open() => View("/Care/Handover/HandoverNoteButton.cshtml", new HandoverNoteButton("Add note"));
}

public sealed record HandoverNoteButton(string Caption);

public static class HandoverNoteButtonReads
{
    public static readonly AppEvent Read = AppEvent.Declare();
}
