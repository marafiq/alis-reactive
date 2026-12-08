using Alis.Reactive.Conformance.World;
using Alis.Reactive.TriggersAndPipelines;
using Microsoft.AspNetCore.Mvc;

namespace Alis.Reactive.Conformance.App.Care;

public sealed class OrderAmendController : Controller
{
    private const string PlainText = "text/plain";

    [HttpGet(CarePages.OrderAmend)]
    public IActionResult OfAnOrder() => View("/Care/Record/OrderAmend.cshtml", new OrderAmend { Code = "RX-1" });

    [HttpPost(OrderAmendEndpoints.Orders)]
    public IActionResult Amended(string code, [FromBody] OrderAmended amended) => Content("Order " + code + " amended as " + amended.Code, PlainText);
}

public sealed class OrderAmend
{
    public string Code { get; set; } = "";
}

public sealed class OrderAmended
{
    public string? Code { get; set; }
}

public static class OrderAmendEndpoints
{
    public const string Orders = CarePages.OrderAmend + "/orders/{Code}";
}

public static class OrderAmends
{
    public static readonly AppEvent Amend = AppEvent.Declare();
}
