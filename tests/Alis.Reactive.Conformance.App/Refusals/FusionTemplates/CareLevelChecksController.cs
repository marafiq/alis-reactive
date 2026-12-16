using System.Text.Json.Serialization;
using Alis.Reactive.Conformance.World;
using Microsoft.AspNetCore.Mvc;

namespace Alis.Reactive.Conformance.App.Refusals;

public sealed class CareLevelChecksController : Controller
{
    [HttpGet(RefusalPages.CareLevelChecksByHyphenedName)]
    public IActionResult ByHyphenedName() => View("/Refusals/FusionTemplates/CareLevelChecks.cshtml", new CareLevelChecks([new HyphenedCareLevel("Ann", "nursing"), new HyphenedCareLevel("Bo", "residential")]));

    [HttpGet(RefusalPages.CareLevelChecksByIdentifierName)]
    public IActionResult ByIdentifierName() => View("/Refusals/FusionTemplates/CareLevelChecksByIdentifierName.cshtml", new IdentifiedCareLevelChecks([new IdentifiedCareLevel("Ann", "nursing"), new IdentifiedCareLevel("Bo", "residential")]));
}

public sealed record CareLevelChecks(IReadOnlyList<HyphenedCareLevel> Residents);

public sealed record HyphenedCareLevel(string Name, [property: JsonPropertyName("care-level")] string CareLevel);

public sealed record IdentifiedCareLevelChecks(IReadOnlyList<IdentifiedCareLevel> Residents);

public sealed record IdentifiedCareLevel(string Name, [property: JsonPropertyName("careLevel")] string CareLevel);
