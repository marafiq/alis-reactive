using System;
using Alis.Reactive.Conformance.World;
using Microsoft.AspNetCore.Mvc;

namespace Alis.Reactive.Conformance.App.Care;

public sealed class SkinReadingCheckController : Controller
{
    [HttpGet(CarePages.SkinReadingCheck)]
    public IActionResult Of(SkinReading reading) => View("/Care/Round/SkinReadingCheck.cshtml", reading);

    [HttpGet(CareEndpoints.SkinReadingsTaken)]
    public IActionResult Taken() => Json(new SkinReadingTaken { Resident = "Ada Brooks", Temperature = (Half)36.5 });
}

public sealed class SkinReadingTaken
{
    public string Resident { get; set; } = "";

    public Half Temperature { get; set; }
}
