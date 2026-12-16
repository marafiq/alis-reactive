using System.Globalization;
using Alis.Reactive.Conformance.World;
using Microsoft.AspNetCore.Mvc;

namespace Alis.Reactive.Conformance.App.Refusals;

public sealed class DoseCapController : Controller
{
    private const string PlainText = "text/plain";

    [HttpGet(RefusalPages.DoseCapWithAGetterAlone)]
    public IActionResult WithAGetterAlone() => View("/Refusals/RequestsAndResponses/DoseCapWithAGetterAlone.cshtml", new DoseCap());

    [HttpGet(RefusalPages.DoseCapWithAnInitSetter)]
    public IActionResult WithAnInitSetter() => View("/Refusals/RequestsAndResponses/DoseCapWithAnInitSetter.cshtml", new InitDoseCap());

    [HttpGet(RefusalPages.DoseCapInputWithAGetterAlone)]
    public IActionResult InputWithAGetterAlone() => View("/Refusals/RequestsAndResponses/DoseCapInputWithAGetterAlone.cshtml", new DoseCap());

    [HttpGet(RefusalPages.DoseCapInputWithAnInitSetter)]
    public IActionResult InputWithAnInitSetter() => View("/Refusals/RequestsAndResponses/DoseCapInputWithAnInitSetter.cshtml", new InitDoseCap());

    [HttpPost(RequestsAndResponsesEndpoints.DoseCaps)]
    public IActionResult Capped([FromBody] DoseCap cap) => Content("Max " + cap.Max.ToString(CultureInfo.InvariantCulture), PlainText);

    [HttpPost(RequestsAndResponsesEndpoints.InitDoseCaps)]
    public IActionResult CappedByItsInit([FromBody] InitDoseCap cap) => Content("Max " + cap.Max.ToString(CultureInfo.InvariantCulture), PlainText);
}

public sealed class DoseCap
{
    public int Max { get; } = 5;
}

public sealed class InitDoseCap
{
    public int Max { get; init; } = 5;
}
