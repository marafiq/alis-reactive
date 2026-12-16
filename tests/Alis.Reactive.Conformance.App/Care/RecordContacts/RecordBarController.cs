using Alis.Reactive.Conformance.World;
using Alis.Reactive.TriggersAndPipelines;
using Microsoft.AspNetCore.Mvc;

namespace Alis.Reactive.Conformance.App.Care;

public sealed class RecordBarController : Controller
{
    [HttpGet(CarePages.RecordBar)]
    public IActionResult Open() => View("/Care/RecordContacts/RecordBar.cshtml", new RecordBar("Ada Lovelace"));
}

public sealed record RecordBar(string Resident);

public static class RecordBarReads
{
    public static readonly AppEvent Read = AppEvent.Declare();
}
