using Alis.Reactive.Conformance.World;
using Alis.Reactive.TriggersAndPipelines;
using Microsoft.AspNetCore.Mvc;

namespace Alis.Reactive.Conformance.App.Care;

public sealed class FamilyMemberEditController : Controller
{
    private const string PlainText = "text/plain";

    [HttpGet(CarePages.FamilyOfTheSecondMember)]
    public IActionResult OfTheSecondMember() => View("/Care/Admission/FamilyMemberEdit.cshtml", Family(false));

    [HttpGet(CarePages.FamilyOfBothMembers)]
    public IActionResult OfBothMembers() => View("/Care/Admission/FamilyMemberEdit.cshtml", Family(true));

    [HttpPost(FamilyMemberEditEndpoints.Saved)]
    public IActionResult Saved([FromForm] FamilySaved saved)
        => Content("Saved " + string.Join(" and ", saved.Members.Select(member => member.Name)), PlainText);

    private static FamilyMemberEdit Family(bool withTheFirst)
        => new() { Resident = "Ada Hart", WithTheFirst = withTheFirst, Members = [new() { Name = "Ada" }, new() { Name = "Ben" }] };
}

public sealed class FamilyMemberEdit
{
    public string Resident { get; init; } = "";

    public bool WithTheFirst { get; init; }

    public List<FamilyMember> Members { get; init; } = [];
}

public sealed class FamilySaved
{
    public List<FamilyMember> Members { get; set; } = [];
}

public static class FamilyMemberEditEndpoints
{
    public const string Saved = CarePages.Area + "admission/family-member-edit/saved";
}

public static class FamilyMemberEdits
{
    public static readonly AppEvent Save = AppEvent.Declare();
}
