using Alis.Reactive.Conformance.World;
using Microsoft.AspNetCore.Mvc;

namespace Alis.Reactive.Conformance.App.Care;

public sealed class HandoverDictationController : Controller
{
    [HttpGet(CarePages.HandoverDictation)]
    public IActionResult Open() => View("/Care/Handover/HandoverDictation.cshtml", new HandoverDictation("Dictate the handover", "Dictate", "Stop dictating"));
}

public sealed record HandoverDictation(string Title, string Start, string Stop);
