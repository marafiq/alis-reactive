using System.Text.Json.Serialization;
using Alis.Reactive.Conformance.World;
using Microsoft.AspNetCore.Mvc;

namespace Alis.Reactive.Conformance.App.Care;

public sealed class CareLevelBoardController : Controller
{
    [HttpGet(CarePages.CareLevelBoard)]
    public IActionResult OfTheWing() => View("/Care/BedBoard/CareLevelBoard.cshtml", new CareLevelBoard(CareLevelBoardEndpoints.Residents));

    [HttpGet(CarePages.CareLevelBoardNamedInCamelCase)]
    public IActionResult OfTheWingNamedInCamelCase() => View("/Care/BedBoard/CareLevelBoard.cshtml", new CareLevelBoard(CareLevelBoardEndpoints.ResidentsNamedInCamelCase));

    [HttpGet(CareLevelBoardEndpoints.Residents)]
    public IActionResult Residents() => Json(new[]
    {
        new CaredResident("Ann", "residential"),
        new CaredResident("Bo", "nursing"),
    });

    [HttpGet(CareLevelBoardEndpoints.ResidentsNamedInCamelCase)]
    public IActionResult ResidentsNamedInCamelCase() => Json(new object[]
    {
        new CaredResident("Ann", "residential"),
        new { Name = "Bo", CareLevel = "nursing" },
    });
}

public sealed record CareLevelBoard(string ResidentsEndpoint);

public sealed record CaredResident(string Name, [property: JsonPropertyName("care-level")] string? CareLevel);

public static class CareLevelBoardEndpoints
{
    public const string Residents = CarePages.CareLevelBoard + "/residents";

    public const string ResidentsNamedInCamelCase = CarePages.CareLevelBoardNamedInCamelCase + "/residents";
}
