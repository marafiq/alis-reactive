using Alis.Reactive.Conformance.World;
using Alis.Reactive.TriggersAndPipelines;
using Microsoft.AspNetCore.Mvc;
using Syncfusion.EJ2.Diagrams;
using Syncfusion.EJ2.Spreadsheet;

namespace Alis.Reactive.Conformance.App.Care;

public sealed class CarePlanningController : Controller
{
    [HttpGet(CarePages.CarePathway)]
    public IActionResult Pathway() => View("/Care/Planning/CarePathway.cshtml", new CarePathway(
        [Step("admission", "Admission", 150), Step("assessment", "Assessment", 420)],
        [new DiagramConnector { Id = "next", SourceID = "admission", TargetID = "assessment" }]));

    [HttpGet(CarePages.RoomShapes)]
    public IActionResult Rooms() => View("/Care/Planning/RoomShapes.cshtml", new RoomShapes(
        [Room("bedroom", BasicShapes.Rectangle), Room("lounge", BasicShapes.Ellipse)]));

    [HttpGet(CarePages.WardSheet)]
    public IActionResult Ward() => View("/Care/Planning/WardSheet.cshtml", new WardSheet(
        [new Sheet { Name = "Ward", Rows = [Line("Resident", "Room"), Line("Ruth", "12"), Line("Ada", "4")] }]));

    [HttpGet(CarePages.CarePlanDocument)]
    public IActionResult PlanDocument() => View("/Care/Planning/CarePlanDocument.cshtml", new WrittenCarePlan("Ruth Okafor"));

    [HttpGet(CarePages.VisitNote)]
    public IActionResult Note() => View("/Care/Planning/VisitNote.cshtml", new VisitNote("Ada Byrne"));

    [HttpGet(CarePages.SignedCarePlan)]
    public IActionResult SignedPlan() => View("/Care/Planning/SignedCarePlan.cshtml", new SignedCarePlan(Request.Scheme + "://" + Request.Host + Url.Content("~/care/care-plan.pdf")));

    private static Row Line(string first, string second) => new() { Cells = [new Cell { Value = first }, new Cell { Value = second }] };

    private static DiagramNode Step(string id, string name, double offsetX) => new()
    {
        Id = id,
        OffsetX = offsetX,
        OffsetY = 120,
        Width = 140,
        Height = 50,
        Annotations = [new DiagramNodeAnnotation { Content = name }],
    };

    private static DiagramNode Room(string id, BasicShapes shape) => new()
    {
        Id = id,
        Width = 50,
        Height = 40,
        Shape = new { type = "Basic", shape = shape.ToString() },
    };
}

public sealed record CarePathway(List<DiagramNode> Steps, List<DiagramConnector> Links);

public sealed record RoomShapes(List<DiagramNode> Rooms);

public sealed record WardSheet(List<Sheet> Sheets);

public sealed record WrittenCarePlan(string Resident);

public sealed record VisitNote(string Resident);

public sealed record SignedCarePlan(string Document);

public static class CarePathwayReads
{
    public static readonly AppEvent ReadMap = AppEvent.Declare();
}
