using System.Globalization;
using Alis.Reactive.Conformance.World;
using Alis.Reactive.TriggersAndPipelines;
using Microsoft.AspNetCore.Mvc;

namespace Alis.Reactive.Conformance.App.Care;

public sealed class PartyDeskController : Controller
{
    private const string PlainText = "text/plain";

    [HttpGet(CarePages.PartyDesk)]
    public IActionResult OfTheGate() => View("/Care/Record/PartyDesk.cshtml", new PartyDesk("Ada Hart"));

    [HttpPost(PartyDeskEndpoints.Logged)]
    public IActionResult Logged([FromBody] PartyLog log)
        => Content("Party of " + log.Party.Size.ToString(CultureInfo.InvariantCulture) + ", " + (log.Party.Escorted ? "escorted" : "alone"), PlainText);
}

public sealed record PartyDesk(string Resident);

public sealed class PartyGuests
{
    public int Size { get; set; }

    public bool Escorted { get; set; }
}

public sealed class PartyLog
{
    public PartyGuests Party { get; set; } = new();
}

public static class PartyDeskEndpoints
{
    public const string Logged = CarePages.PartyDesk + "/logged";
}

public static class PartyDesks
{
    public static readonly AppEvent<PartyGuests> Arrived = AppEvent.Declare<PartyGuests>();

    public static readonly AppEvent RingFromTheDesk = AppEvent.Declare();
}
