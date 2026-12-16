using Alis.Reactive.Conformance.World;
using Microsoft.AspNetCore.Mvc;

namespace Alis.Reactive.Conformance.App.Refusals;

public sealed class RoundSignOffLaterController : Controller
{
    [HttpGet(RefusalPages.RoundSignOffCountedLater)]
    public IActionResult CountedLater() => View("/Refusals/RequestsAndResponses/RoundSignOffCountedLater.cshtml", new RoundSignOffLater());
}

public sealed class RoundSignOffLater
{
    public string Wing { get; set; } = "North wing";

    public bool CountTheRound { get; set; }
}
