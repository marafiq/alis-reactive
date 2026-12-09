using Alis.Reactive.Conformance.World;
using Microsoft.AspNetCore.Mvc;

namespace Alis.Reactive.Conformance.App.Care;

public sealed class WardOfTheAlphaWingController : Controller
{
    [HttpGet(CarePages.WardOfTheAlphaWing)]
    public IActionResult OfAWardOfTheAlphaWing(WardOnFile page) => View("/Care/Residents/WardOfTheAlphaWing.cshtml", page);
}
