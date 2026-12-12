using Alis.Reactive.Conformance.World;
using Alis.Reactive.TriggersAndPipelines;
using Microsoft.AspNetCore.Mvc;

namespace Alis.Reactive.Conformance.App.Care;

public sealed class RoundCardController : Controller
{
    private const string Html = "text/html";

    [HttpGet(CarePages.RoundCard)]
    public IActionResult Card() => View("/Care/Round/RoundCard.cshtml", new RoundCard("Ruth"));

    [HttpGet(CareEndpoints.RoundCardHtml)]
    public IActionResult CardHtml() => Content("<p>Ruth, room 4</p>", Html);
}

public sealed record RoundCard(string Resident);

public static class RoundCardEvents
{
    public static readonly AppEvent Open = AppEvent.Declare();

    public static readonly AppEvent Close = AppEvent.Declare();
}
