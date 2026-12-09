using Alis.Reactive.Conformance.World;
using Alis.Reactive.TriggersAndPipelines;
using Microsoft.AspNetCore.Mvc;

namespace Alis.Reactive.Conformance.App.Care;

public sealed class RoomQrCodeController : Controller
{
    [HttpGet(CarePages.RoomQrCode)]
    public IActionResult Open() => View("/Care/BedBoard/RoomQrCode.cshtml", new RoomQrCode("Room 12, Rose wing"));
}

public sealed record RoomQrCode(string Code);

public static class RoomQrCodeReads
{
    public static readonly AppEvent Read = AppEvent.Declare();
}
