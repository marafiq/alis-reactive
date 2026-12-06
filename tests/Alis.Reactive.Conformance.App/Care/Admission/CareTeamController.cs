using Alis.Reactive.Conformance.World;
using Alis.Reactive.Validation;
using Microsoft.AspNetCore.Mvc;

namespace Alis.Reactive.Conformance.App.Care;

public sealed class CareTeamController : Controller
{
    private const string PlainText = "text/plain";

    [HttpGet(CarePages.CareTeam)]
    public IActionResult OfAResident() => View("/Care/Admission/CareTeam.cshtml", new AdmissionTeam { Members = [new AdmissionTeamMember(), new AdmissionTeamMember()] });

    [HttpPost(CareEndpoints.CareTeams)]
    public IActionResult Save([FromBody] AdmissionTeam team)
        => Content(string.Join(" and ", team.Members.Select(member => $"{member.Name} as {member.Role}")), PlainText);
}

public sealed class AdmissionTeam
{
    public List<AdmissionTeamMember> Members { get; set; } = [];
}

public sealed class AdmissionTeamMember
{
    public string? Name { get; set; }

    public string? Role { get; set; }
}

public sealed class AdmissionTeamRules : ReactiveValidator<AdmissionTeam>
{
    public AdmissionTeamRules() => RuleForEach(team => team.Members).ChildRules(member =>
    {
        member.RuleFor(m => m.Name).NotEmpty().WithMessage("Give each member a name.");
        member.RuleFor(m => m.Role).NotEmpty().WithMessage("Give each member a role.");
    });
}
