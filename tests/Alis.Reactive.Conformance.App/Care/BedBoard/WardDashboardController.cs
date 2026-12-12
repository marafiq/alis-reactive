using Alis.Reactive.Conformance.World;
using Microsoft.AspNetCore.Mvc;

namespace Alis.Reactive.Conformance.App.Care;

public sealed class WardDashboardController : Controller
{
    [HttpGet(CarePages.WardDashboard)]
    public IActionResult Open() => View("/Care/BedBoard/WardDashboard.cshtml", new WardDashboard("<div>42 residents</div>", "<div>None today</div>"));
}

public sealed record WardDashboard(string Census, string Falls);
