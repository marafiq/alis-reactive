using Alis.Reactive.Conformance.World;
using Alis.Reactive.Realtime;
using Alis.Reactive.TriggersAndPipelines;
using Microsoft.AspNetCore.Mvc;

namespace Alis.Reactive.Conformance.App.Care;

public sealed class LoungeBoardController : Controller
{
    [HttpGet(CarePages.LoungeBoard)]
    public IActionResult OfTheLounge() => View("/Care/Round/LoungeBoard.cshtml", new LoungeBoard("Garden lounge"));
}

public sealed record LoungeBoard(string Lounge);

public sealed class LoungeNews : ServerPushStream
{
    public static readonly ServerPushSource<LoungeNews> Mistyped = At<LoungeNews>("http://[");

    public ServerEvent<LoungeNote> Notes => Message<LoungeNote>();
}

public sealed class LoungeNote
{
    public string Text { get; set; } = "";
}

public static class LoungeBoards
{
    public static readonly AppEvent Show = AppEvent.Declare();
}
