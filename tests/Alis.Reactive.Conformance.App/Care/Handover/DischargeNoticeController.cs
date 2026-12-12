using Alis.Reactive.Conformance.World;
using Microsoft.AspNetCore.Mvc;

namespace Alis.Reactive.Conformance.App.Care;

public sealed class DischargeNoticeController : Controller
{
    [HttpGet(CarePages.DischargeNotice)]
    public IActionResult Open() => View("/Care/Handover/DischargeNotice.cshtml", new DischargeNotice("Discharge saved"));
}

public sealed record DischargeNotice(string Notice);
