using System.Collections.Generic;
using System.Text.Json.Serialization;
using Alis.Reactive.Conformance.World;
using Alis.Reactive.TriggersAndPipelines;
using Microsoft.AspNetCore.Mvc;

namespace Alis.Reactive.Conformance.App.Care;

public sealed class ListedStrengthCheckController : Controller
{
    [HttpGet(CarePages.ListedStrengthCheckAmongNoStrength)]
    public IActionResult AmongNoStrength() => View("/Care/Round/ListedStrengthCheck.cshtml", new ListedStrengthCheck("Aspirin", []));

    [HttpGet(CarePages.ListedStrengthCheckAmongTen)]
    public IActionResult AmongTen() => View("/Care/Round/ListedStrengthCheck.cshtml", new ListedStrengthCheck("Aspirin", [10]));

    [HttpGet(CareEndpoints.ListedStrengthDoses)]
    public IActionResult Doses() => Json(new List<ListedDose>
    {
        new("Aspirin", 10),
        new("Digoxin", 2),
    });
}

public sealed record ListedStrengthCheck(string Medicine, int[] Listed);

public sealed record ListedDose(string Medicine, [property: JsonNumberHandling(JsonNumberHandling.WriteAsString)] int Strength);

public static class ListedStrengthChecks
{
    public static readonly AppEvent Check = AppEvent.Declare();
}
