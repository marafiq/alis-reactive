using Alis.Reactive.Conformance.World;
using Alis.Reactive.TriggersAndPipelines;
using Microsoft.AspNetCore.Mvc;

namespace Alis.Reactive.Conformance.App.Refusals;

public sealed class VisitorPassController : Controller
{
    private const string PlainText = "text/plain";

    [HttpGet(RefusalPages.VisitorPassSentInJson)]
    public IActionResult SentInJson() => View("/Refusals/RequestsAndResponses/VisitorPassSentInJson.cshtml", new VisitorPass());

    [HttpGet(RefusalPages.VisitorPassSentAsAForm)]
    public IActionResult SentAsAForm() => View("/Refusals/RequestsAndResponses/VisitorPassSentAsAForm.cshtml", new VisitorPass());

    [HttpGet(RefusalPages.VisitorPassReadByItsHolder)]
    public IActionResult ReadByItsHolder() => View("/Refusals/RequestsAndResponses/VisitorPassReadByItsHolder.cshtml", new VisitorPass());

    [HttpGet(RefusalPages.VisitorPassPhotoReadBack)]
    public IActionResult PhotoReadBack() => View("/Refusals/RequestsAndResponses/VisitorPassPhotoReadBack.cshtml", new VisitorPhoto());

    [HttpPost(RequestsAndResponsesEndpoints.VisitorPhotos)]
    public IActionResult PhotoTaken([FromForm] VisitorPhoto taken) => Content($"A photo of {taken.Photo?.Length ?? 0} bytes", PlainText);

    [HttpPost(RequestsAndResponsesEndpoints.VisitorPasses)]
    public IActionResult Issued([FromBody] VisitorPass pass) => Content($"A pass for {pass.Name}", PlainText);

    [HttpPost(RequestsAndResponsesEndpoints.VisitorPassesAsAForm)]
    public IActionResult IssuedAsAForm([FromForm] VisitorPass pass) => Content($"A pass for {pass.Name}", PlainText);
}

public sealed class VisitorPass
{
    public string? Name { get; set; }

    public PassVisitor Visitor { get; set; } = new();
}

public sealed class VisitorPhoto
{
    public IFormFile? Photo { get; set; }
}

public sealed class PassVisitor
{
    public string? Name { get; set; }
}

public static class VisitorPassButtons
{
    public static readonly AppEvent Issue = AppEvent.Declare();
}
