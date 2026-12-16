using Alis.Reactive.Conformance.World;
using Microsoft.AspNetCore.Mvc;

namespace Alis.Reactive.Conformance.App.Care;

public sealed class VisitRepeatController : Controller
{
    [HttpGet(CarePages.VisitRepeat)]
    public IActionResult Open() => View("/Care/RecordContacts/VisitRepeat.cshtml", new VisitRepeat { Rule = "FREQ=DAILY;INTERVAL=1" });
}

public sealed class VisitRepeat
{
    public required string Rule { get; init; }
}
