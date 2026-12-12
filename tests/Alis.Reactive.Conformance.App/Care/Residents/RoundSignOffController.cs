using System.Globalization;
using Alis.Reactive.Conformance.World;
using Alis.Reactive.TriggersAndPipelines;
using Microsoft.AspNetCore.Mvc;

namespace Alis.Reactive.Conformance.App.Care;

public sealed class RoundSignOffController : Controller
{
    private const string PlainText = "text/plain";

    [HttpGet(CarePages.RoundSignOff)]
    public IActionResult OfTheWing() => View("/Care/Residents/RoundSignOff.cshtml", new RoundSignOff("North wing", false, [ResidentsScripts.RosterRounds]));

    [HttpPost(RoundSignOffEndpoints.Signed)]
    public IActionResult Signed([FromBody] RoundSigned signed) => Content("Round " + signed.Round.ToString(CultureInfo.InvariantCulture), PlainText);
}

public sealed record RoundSignOff(string Wing, bool CountTheRound, IReadOnlyList<string> Scripts) : IScriptedResidentsPage;

public sealed class RoundSigned
{
    public int Round { get; set; }
}

public static class RoundSignOffEndpoints
{
    public const string Signed = CarePages.RoundSignOff + "/signed";
}

public static class RoundSignOffs
{
    public static readonly AppEvent SignOff = AppEvent.Declare();

    public static readonly AppEvent CountARound = AppEvent.Declare();
}
