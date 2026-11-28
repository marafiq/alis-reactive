using Alis.Reactive.Conformance.World;
using Alis.Reactive.TriggersAndPipelines;
using Microsoft.AspNetCore.Mvc;

namespace Alis.Reactive.Conformance.App.Care;

public sealed class HandoverReportController : Controller
{
    [HttpGet(CarePages.GridReportLayout)]
    public IActionResult Layout() => View("/Care/Grid/HandoverReport.cshtml", new HandoverReportDesk(
    [
        new("Helen Brooks", "Cedar 12", "Breakfast support", "Wheelchair transport"),
        new("Ada Green", "Cedar 08", "Walking practice", "Escort to therapy"),
        new("Rose Ellis", "Cedar 15", "Garden walk", "Meet at reception")
    ]));

    [HttpPost(HandoverReportActions.FieldsEndpoint)]
    public IActionResult Prepare([FromBody] HandoverReportFields? request)
    {
        if (!ModelState.IsValid || request?.Fields is not { Count: > 0 } fields) return BadRequest();
        var names = fields.Select(field => field switch
        {
            "resident" => "Resident",
            "room" => "Room",
            "visit" => "Visit",
            "transportNote" => "Transport note",
            _ => null
        }).ToList();
        if (names.Any(name => name is null)) return BadRequest();
        return Content($"Handover fields: {string.Join(", ", names)}.", "text/plain");
    }
}

public sealed record HandoverReportDesk(IReadOnlyList<HandoverVisit> Visits);
public sealed record HandoverVisit(string Resident, string Room, string Visit, string TransportNote);
public sealed record HandoverReportFields(IReadOnlyList<string?> Fields);

public static class HandoverReportActions
{
    public const string FieldsEndpoint = CarePages.GridReportLayout + "/fields";
    public static readonly AppEvent LocationFirst = AppEvent.Declare();
    public static readonly AppEvent ResidentFirst = AppEvent.Declare();
    public static readonly AppEvent SharedHandover = AppEvent.Declare();
    public static readonly AppEvent StaffHandover = AppEvent.Declare();
    public static readonly AppEvent Prepare = AppEvent.Declare();
}
