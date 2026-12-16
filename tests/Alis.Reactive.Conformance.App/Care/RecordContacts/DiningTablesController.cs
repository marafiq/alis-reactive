using Alis.Reactive.Conformance.World;
using Alis.Reactive.TriggersAndPipelines;
using Microsoft.AspNetCore.Mvc;

namespace Alis.Reactive.Conformance.App.Care;

public sealed class DiningTablesController : Controller
{
    [HttpGet(CarePages.DiningTables)]
    public IActionResult AtLunch() => View("/Care/RecordContacts/DiningTables.cshtml", new DiningTables([new SeatedCompanion("Carey", "Table 2"), new SeatedCompanion("Dev", "Table 4")]));
}

public sealed record DiningTables(IReadOnlyList<SeatedCompanion> Seated);

public sealed record SeatedCompanion(string Text, string Table);

public static class DiningTableLookups
{
    public static readonly AppEvent Dev = AppEvent.Declare();

    public static readonly AppEvent Carey = AppEvent.Declare();
}
