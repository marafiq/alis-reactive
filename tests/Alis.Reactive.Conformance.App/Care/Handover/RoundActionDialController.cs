using Alis.Reactive.Conformance.World;
using Microsoft.AspNetCore.Mvc;

namespace Alis.Reactive.Conformance.App.Care;

public sealed class RoundActionDialController : Controller
{
    [HttpGet(CarePages.RoundActionDial)]
    public IActionResult Open() => View("/Care/Handover/RoundActionDial.cshtml", new RoundActionDial("Record dose", "Print chart"));
}

public sealed record RoundActionDial(string First, string Second);
