using Alis.Reactive.Conformance.World;
using Microsoft.AspNetCore.Mvc;

namespace Alis.Reactive.Conformance.App.Care;

public sealed class WardMoveController : Controller
{
    private const string PlainText = "text/plain";

    [HttpGet(CarePages.WardMove)]
    public IActionResult OfAResident() => View("/Care/Admission/WardMove.cshtml", new MovedWard());

    [HttpPost(CareEndpoints.WardMoves)]
    public IActionResult Transfer([FromForm] MovedWard sent) => Content(sent.Ward, PlainText);
}

public sealed class MovedWard
{
    public string Ward { get; set; } = "";
}
