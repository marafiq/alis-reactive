using Alis.Reactive.Conformance.World;
using Alis.Reactive.TriggersAndPipelines;
using Microsoft.AspNetCore.Mvc;

namespace Alis.Reactive.Conformance.App.Care;

public sealed class RoomBarcodeController : Controller
{
    [HttpGet(CarePages.RoomBarcode)]
    public IActionResult Open() => View("/Care/BedBoard/RoomBarcode.cshtml", new RoomBarcode("ROOM12"));
}

public sealed record RoomBarcode(string Code);

public static class RoomBarcodeReads
{
    public static readonly AppEvent Read = AppEvent.Declare();
}
