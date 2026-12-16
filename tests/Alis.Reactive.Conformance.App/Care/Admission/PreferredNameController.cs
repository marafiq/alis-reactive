using Alis.Reactive.Conformance.World;
using Alis.Reactive.TriggersAndPipelines;
using Microsoft.AspNetCore.Mvc;

namespace Alis.Reactive.Conformance.App.Care;

public sealed class PreferredNameController : Controller
{
    private const string PlainText = "text/plain";

    [HttpGet(CarePages.PreferredName)]
    public IActionResult Preferred() => View("/Care/Admission/PreferredName.cshtml", new PreferredName());

    [HttpGet(CareEndpoints.PreferredNames)]
    public IActionResult Names([FromQuery] PreferredNameQuery sent) => Content($"Called {sent.Name ?? "by no name"}", PlainText);
}

public sealed class PreferredName
{
    public bool UseTheTypedName { get; set; }

    public string? Name { get; set; }
}

public sealed class PreferredNameQuery
{
    public string? Name { get; set; }
}

public static class PreferredNameButtons
{
    public static readonly AppEvent Save = AppEvent.Declare();
}
