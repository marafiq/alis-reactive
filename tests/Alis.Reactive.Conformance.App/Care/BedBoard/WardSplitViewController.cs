using Alis.Reactive.Conformance.World;
using Microsoft.AspNetCore.Mvc;

namespace Alis.Reactive.Conformance.App.Care;

public sealed class WardSplitViewController : Controller
{
    [HttpGet(CarePages.WardSplitView)]
    public IActionResult Open() => View("/Care/BedBoard/WardSplitView.cshtml", new WardSplitView("<div>Residents</div>", "<div>Notes</div>"));
}

public sealed record WardSplitView(string Left, string Right);
