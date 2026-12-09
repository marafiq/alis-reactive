using System;
using Alis.Reactive.Conformance.World;
using Microsoft.AspNetCore.Mvc;

namespace Alis.Reactive.Conformance.App.Care;

public sealed class SkinReadingController : Controller
{
    [HttpGet(CarePages.SkinReading)]
    public IActionResult Of(SkinReading reading) => View("/Care/Round/SkinReading.cshtml", reading);
}

public sealed class SkinReading
{
    public Half Temperature { get; set; }
}
