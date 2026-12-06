using System.Text.Json.Serialization;
using Alis.Reactive.Conformance.World;
using Microsoft.AspNetCore.Mvc;

namespace Alis.Reactive.Conformance.App.Refusals;

public sealed class KinIntakeController : Controller
{
    private const string PlainText = "text/plain";

    [HttpGet(RefusalPages.KinIntakeNamedApart)]
    public IActionResult NamedApart() => View("/Refusals/PathsAndWire/KinIntakeNamedApart.cshtml", new KinIntake());

    [HttpGet(RefusalPages.KinIntakeNamedByCase)]
    public IActionResult NamedByCase() => View("/Refusals/PathsAndWire/KinIntakeNamedByCase.cshtml", new KinIntake());

    [HttpPost(KinIntakes.Saved)]
    public IActionResult Save([FromBody] KinIntake intake) => Content(intake.Deputy.Name ?? "(none)", PlainText);
}

public sealed class KinIntake
{
    [JsonPropertyName("nextOfKin")]
    public KinPerson Kin { get; set; } = new();

    [JsonPropertyName("DEPUTY")]
    public KinPerson Deputy { get; set; } = new();
}

public sealed class KinPerson
{
    public string? Name { get; set; }
}

public static class KinIntakes
{
    public const string Saved = RefusalPages.Area + "paths-and-wire/kin-intake/saved";
}
