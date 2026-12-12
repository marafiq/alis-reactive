using Alis.Reactive.Conformance.World;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace Alis.Reactive.Conformance.App.Care;

public sealed class CareRecordsController : Controller
{
    [HttpGet(CarePages.ResidentTree)]
    public IActionResult Residents() => View("/Care/Records/ResidentTree.cshtml", new ResidentTree(
    [
        new TreeResident("North", 0, [new TreeResident("Ada", 70, []), new TreeResident("Ben", 81, [])]),
        new TreeResident("South", 0, [new TreeResident("Cy", 64, [])]),
    ]));

    [HttpGet(CarePages.StayPlan)]
    public IActionResult Stay() => View("/Care/Records/StayPlan.cshtml", new StayTimeline(
    [
        new StayStep(1, "Admission", new DateTime(2026, 3, 2, 0, 0, 0, DateTimeKind.Unspecified), 4,
        [
            new StayStep(2, "Assessment", new DateTime(2026, 3, 2, 0, 0, 0, DateTimeKind.Unspecified), 2, []),
            new StayStep(3, "Care plan", new DateTime(2026, 3, 4, 0, 0, 0, DateTimeKind.Unspecified), 2, []),
        ]),
        new StayStep(4, "Review", new DateTime(2026, 3, 9, 0, 0, 0, DateTimeKind.Unspecified), 1, []),
    ]));

    [HttpGet(CarePages.CensusFieldList)]
    public IActionResult Census() => View("/Care/Records/CensusFieldList.cshtml", new CensusFieldList(
    [
        new CensusRow("North", "Day", 12, 14),
        new CensusRow("North", "Night", 10, 14),
        new CensusRow("South", "Day", 8, 10),
    ]));

    [HttpGet(CarePages.CareDocumentShelf)]
    public IActionResult Documents() => View("/Care/Records/CareDocumentShelf.cshtml", new CareDocumentShelf(
    [
        Document("0", "Records", false, true, null, ""),
        Document("1", "Care plans", false, false, "0", "\\"),
        Document("2", "Ruth.txt", true, false, "0", "\\"),
    ]));

    [HttpGet(CarePages.HandoverNote)]
    public IActionResult Handover() => View("/Care/Records/HandoverNote.cshtml", new HandoverDraft(
    [
        Paragraph("Ruth ate breakfast."),
        Paragraph("She walked to the garden."),
    ]));

    [HttpGet(CarePages.WardPhoto)]
    public IActionResult Photo() => View("/Care/Records/WardPhoto.cshtml", new WardPhoto("North ward"));

    private static CareDocument Document(string id, string name, bool isFile, bool hasChild, string? parentId, string within)
        => new(id, name, isFile, hasChild, parentId, within, isFile ? ".txt" : "", isFile ? 120 : 0, new DateTime(2026, 3, 4, 9, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 3, 4, 9, 0, 0, DateTimeKind.Unspecified));

    private static NoteBlock Paragraph(string text) => new("Paragraph", [new NoteText("Text", text)]);
}

public sealed record TreeResident([property: JsonProperty("Name")] string Name, [property: JsonProperty("Age")] int Age, [property: JsonProperty("Residents")] IReadOnlyList<TreeResident> Residents);

public sealed record ResidentTree(IReadOnlyList<TreeResident> Wards);

public sealed record StayStep([property: JsonProperty("TaskId")] int TaskId, [property: JsonProperty("TaskName")] string TaskName, [property: JsonProperty("StartDate")] DateTime StartDate, [property: JsonProperty("Duration")] int Duration, [property: JsonProperty("Subtasks")] IReadOnlyList<StayStep> Subtasks);

public sealed record StayTimeline(IReadOnlyList<StayStep> Tasks);

public sealed record CensusRow([property: JsonProperty("Ward")] string Ward, [property: JsonProperty("Shift")] string Shift, [property: JsonProperty("Residents")] int Residents, [property: JsonProperty("Beds")] int Beds);

public sealed record CensusFieldList(IReadOnlyList<CensusRow> Rows);

public sealed record CareDocument(
    [property: JsonProperty("id")] string Id,
    [property: JsonProperty("name")] string Name,
    [property: JsonProperty("isFile")] bool IsFile,
    [property: JsonProperty("hasChild")] bool HasChild,
    [property: JsonProperty("parentId")] string? ParentId,
    [property: JsonProperty("filterPath")] string Within,
    [property: JsonProperty("type")] string Type,
    [property: JsonProperty("size")] int Size,
    [property: JsonProperty("dateModified")] DateTime DateModified,
    [property: JsonProperty("dateCreated")] DateTime DateCreated);

public sealed record CareDocumentShelf(IReadOnlyList<CareDocument> Files);

public sealed record NoteText([property: JsonProperty("contentType")] string ContentType, [property: JsonProperty("content")] string Content);

public sealed record NoteBlock([property: JsonProperty("blockType")] string BlockType, [property: JsonProperty("content")] IReadOnlyList<NoteText> Content);

public sealed record HandoverDraft(IReadOnlyList<NoteBlock> Blocks);

public sealed record WardPhoto(string Ward);
