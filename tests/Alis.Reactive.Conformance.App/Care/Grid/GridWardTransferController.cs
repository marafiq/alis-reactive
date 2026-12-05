using System.Text.Json.Serialization;
using Alis.Reactive.Conformance.World;
using Alis.Reactive.TriggersAndPipelines;
using Microsoft.AspNetCore.Mvc;

namespace Alis.Reactive.Conformance.App.Care;

public sealed class GridWardTransferController : Controller
{
    [HttpGet(CarePages.GridWardTransfer)]
    public IActionResult PlanTransfers() => View("/Care/Grid/WardTransfer.cshtml", new GridWardTransfer(
        [new(101, "Miriam Cole", TransferSupport.Escort), new(102, "Eliza Bell", TransferSupport.Independent), new(103, "Nora Singh", TransferSupport.Escort)],
        [new(104, "Owen Reed", TransferSupport.Independent)]));
}

public sealed record GridWardTransfer(IReadOnlyList<WardTransferResident> Cedar, IReadOnlyList<WardTransferResident> Birch);

public sealed record WardTransferResident(int Id, string Name, TransferSupport Support);

[JsonConverter(typeof(JsonStringEnumConverter<TransferSupport>))]
public enum TransferSupport
{
    Independent,
    Escort,
}

public static class WardStaffing
{
    public static readonly AppEvent Review = AppEvent.Declare();
}
