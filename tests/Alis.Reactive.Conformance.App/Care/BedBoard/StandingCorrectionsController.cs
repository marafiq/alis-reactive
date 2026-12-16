using System.Text.Json.Serialization;
using Alis.Reactive.Conformance.World;
using Microsoft.AspNetCore.Mvc;

namespace Alis.Reactive.Conformance.App.Care;

public sealed class StandingCorrectionsController : Controller
{
    [HttpGet(CarePages.StandingCorrections)]
    public IActionResult InTheCell() => View("/Care/BedBoard/StandingCorrections.cshtml", OfTheWing());

    [HttpGet(CarePages.StandingCorrectionDialog)]
    public IActionResult InTheDialog() => View("/Care/BedBoard/StandingCorrectionDialog.cshtml", OfTheWing());

    private static StandingCorrections OfTheWing() => new(
        [new ResidentOfStanding("R-101", "Ann", ResidentStanding.Discharged), new ResidentOfStanding("R-102", "Bo", ResidentStanding.OnLeave)],
        [ResidentStanding.Admitted, ResidentStanding.Discharged, ResidentStanding.OnLeave]);
}

public sealed record StandingCorrections(IReadOnlyList<ResidentOfStanding> Residents, IReadOnlyList<ResidentStanding> Standings)
{
    public static string Named(ResidentStanding standing) => standing switch
    {
        ResidentStanding.Admitted => "Admitted",
        ResidentStanding.Discharged => "Discharged",
        _ => "On leave",
    };
}

public sealed record ResidentOfStanding(string ResidentId, string Name, ResidentStanding Standing);

[JsonConverter(typeof(JsonStringEnumConverter<ResidentStanding>))]
public enum ResidentStanding
{
    Admitted,
    Discharged,
    [JsonStringEnumMemberName("on-leave")]
    OnLeave,
}
