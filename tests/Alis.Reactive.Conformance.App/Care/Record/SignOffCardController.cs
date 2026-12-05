using Alis.Reactive.Conformance.World;
using Alis.Reactive.TriggersAndPipelines;
using Microsoft.AspNetCore.Mvc;

namespace Alis.Reactive.Conformance.App.Care;

public sealed class SignOffCardController : Controller
{
    [HttpGet(CarePages.SignOffCard)]
    public IActionResult OfTheNightShift() => View("/Care/Record/SignOffCard.cshtml", new SignOffCard("Night shift", [RecordScripts.CardTally]));

    [HttpGet(SignOffCardEndpoints.Card)]
    public IActionResult Card() => PartialView("/Care/Record/SignOffCardSheet.cshtml", new SignOffCardSheet("Sign-off card"));

    [HttpPost(SignOffCardEndpoints.Save)]
    public IActionResult Save() => NoContent();

    [HttpPost(SignOffCardEndpoints.SignOff)]
    public IActionResult SignOff() => NoContent();
}

public sealed record SignOffCard(string Shift, IReadOnlyList<string> Scripts) : IScriptedRecordPage;

public sealed record SignOffCardSheet(string Title);

public static class SignOffCardEndpoints
{
    private const string Root = CarePages.Area + "record/sign-off-card/";

    public const string Card = Root + "card";

    public const string Save = Root + "saves";

    public const string SignOff = Root + "sign-offs";
}

public static class SignOffCardButtons
{
    public static readonly AppEvent OpenTheCard = AppEvent.Declare();

    public static readonly AppEvent SaveTheCard = AppEvent.Declare();

    public static readonly AppEvent SaveAndKeepTheCard = AppEvent.Declare();
}
