using Alis.Reactive.Conformance.World;
using Alis.Reactive.TriggersAndPipelines;
using Microsoft.AspNetCore.Mvc;

namespace Alis.Reactive.Conformance.App.Care;

public sealed class ResidentRenameController : Controller
{
    private const string PlainText = "text/plain";

    [HttpGet(CarePages.ResidentRename)]
    public IActionResult OfAResident() => View("/Care/Record/ResidentRename.cshtml", new ResidentRename("Ada Okafor", "North"));

    [HttpPost(ResidentRenameEndpoints.Renamed)]
    public IActionResult Renamed([FromForm] ResidentRenamed renamed) => Content("Renamed to " + renamed.Name + " in " + renamed.Ward, PlainText);
}

public sealed record ResidentRename(string Name, string Ward);

public sealed class ResidentRenamed
{
    public string? Name { get; set; }

    public string? Ward { get; set; }
}

public static class ResidentRenameEndpoints
{
    public const string Renamed = CarePages.ResidentRename + "/renamed";
}

public static class ResidentRenames
{
    public static readonly AppEvent Rename = AppEvent.Declare();
}
