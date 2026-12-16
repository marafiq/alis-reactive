using Alis.Reactive.Conformance.World;
using Alis.Reactive.TriggersAndPipelines;
using Microsoft.AspNetCore.Mvc;

namespace Alis.Reactive.Conformance.App.Care;

public sealed class FamilyAllergiesController : Controller
{
    private const string PlainText = "text/plain";

    [HttpGet(CarePages.FamilyAllergies)]
    public IActionResult OfTheFamily() => View("/Care/Admission/FamilyAllergies.cshtml", new FamilyAllergies { Members = [new(), new() { Name = "Ada" }] });

    [HttpPost(CareEndpoints.FamilyAllergiesSaved)]
    public IActionResult Saved([FromForm] FamilyAllergies saved)
        => Content("Saved " + string.Join(" and ", saved.Members.Select(member => member.Name ?? string.Join(",", member.Codes))), PlainText);
}

public sealed class FamilyAllergies
{
    public List<AllergicMember> Members { get; set; } = [];
}

public sealed class AllergicMember
{
    public string? Name { get; set; }

    public List<string> Codes { get; set; } = [];
}

public static class FamilyAllergyEdits
{
    public static readonly AppEvent Save = AppEvent.Declare();
}
