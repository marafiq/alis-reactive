using Alis.Reactive.Conformance.World;
using Microsoft.AspNetCore.Mvc;

namespace Alis.Reactive.Conformance.App.Care;

public sealed class CensusPagerController : Controller
{
    [HttpGet(CarePages.CensusPager)]
    public IActionResult Open() => View("/Care/BedBoard/CensusPager.cshtml", new CensusPager(120));
}

public sealed record CensusPager(int Residents);
