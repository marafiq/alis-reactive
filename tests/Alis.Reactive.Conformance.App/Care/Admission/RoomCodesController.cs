using Alis.Reactive.Conformance.World;
using Alis.Reactive.TriggersAndPipelines;
using Microsoft.AspNetCore.Mvc;

namespace Alis.Reactive.Conformance.App.Care;

public sealed class RoomCodesController : Controller
{
    private const string PlainText = "text/plain";

    [HttpGet(CarePages.RoomCodes)]
    public IActionResult OfTheWing() => View("/Care/Admission/RoomCodes.cshtml", new RoomCodes { Wing = "North wing", Codes = new Dictionary<string, string?> { ["007"] = "K4" } });

    [HttpPost(RoomCodesEndpoints.Saved)]
    public IActionResult Saved([FromForm] RoomCodes sent)
        => Content(string.Join("; ", sent.Codes.Select(code => "room " + code.Key + " " + code.Value)), PlainText);
}

public sealed class RoomCodes
{
    public string Wing { get; set; } = "";

    public Dictionary<string, string?> Codes { get; set; } = [];
}

public static class RoomCodesEndpoints
{
    public const string Saved = CarePages.RoomCodes + "/saved";
}

public static class RoomCodeButtons
{
    public static readonly AppEvent Save = AppEvent.Declare();
}
