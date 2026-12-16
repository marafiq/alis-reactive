using Alis.Reactive.Conformance.World;
using Microsoft.AspNetCore.Mvc;

namespace Alis.Reactive.Conformance.App.Care;

public sealed class HandoverSignOffController : Controller
{
    [HttpGet(CarePages.HandoverSignOff)]
    public IActionResult Open() => View("/Care/Handover/HandoverSignOff.cshtml", new HandoverSignOff("Night"));
}

public sealed record HandoverSignOff(string Shift);
