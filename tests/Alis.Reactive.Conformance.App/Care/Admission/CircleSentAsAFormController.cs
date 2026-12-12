using Alis.Reactive.Conformance.App.World;
using Alis.Reactive.Conformance.World;
using Microsoft.AspNetCore.Mvc;

namespace Alis.Reactive.Conformance.App.Care;

public sealed class CircleSentAsAFormController : Controller
{
    private const string PlainText = "text/plain";

    [HttpGet(CarePages.CircleSentAsAForm)]
    public IActionResult OfAResident() => View("/Care/Admission/CircleSentAsAForm.cshtml", new Circle { Members = [new CircleMember(), new CircleMember()] });

    [HttpPost(CareEndpoints.CircleForms)]
    [AtTheAnswerGate]
    public IActionResult Save([FromForm] Circle circle)
        => Content(string.Join(" and ", circle.Members.Select((member, position) => $"member {position} {member.Name}")), PlainText);
}
