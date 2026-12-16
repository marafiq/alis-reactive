using Alis.Reactive.Conformance.World;
using Alis.Reactive.TriggersAndPipelines;
using Microsoft.AspNetCore.Mvc;

namespace Alis.Reactive.Conformance.App.Care;

public sealed class TransferSlipController : Controller
{
    private const string PlainText = "text/plain";

    [HttpGet(CarePages.TransferSlip)]
    public IActionResult OfAResident() => View("/Care/Admission/TransferSlip.cshtml", new TransferSlip("Ada Hart", "North"));

    [HttpPost(TransferSlipEndpoints.Transferred)]
    [ValidateAntiForgeryToken]
    public IActionResult Transferred([FromForm] TransferSlipSent sent) => Content(sent.Resident + " transferred to " + sent.Ward, PlainText);
}

public sealed record TransferSlip(string Resident, string Ward);

public sealed class TransferSlipSent
{
    public string? Resident { get; set; }

    public string? Ward { get; set; }
}

public static class TransferSlipEndpoints
{
    public const string Transferred = CarePages.TransferSlip + "/transferred";
}

public static class TransferSlips
{
    public static readonly AppEvent Transfer = AppEvent.Declare();
}
