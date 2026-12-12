using Alis.Reactive.Conformance.App.World;
using Alis.Reactive.Conformance.World;
using Alis.Reactive.TriggersAndPipelines;
using Microsoft.AspNetCore.Mvc;

namespace Alis.Reactive.Conformance.App.Care;

public sealed class PharmacyCheckController : Controller
{
    private const string PlainText = "text/plain";

    [HttpGet(CarePages.PharmacyCheck)]
    public IActionResult Check()
        => View("/Care/Round/PharmacyCheck.cshtml", new PharmacyCheck("North", AtTheSecondOrigin(WorldEndpoints.PharmacyStock)));

    [HttpGet(CareEndpoints.WardStockMoved)]
    public IActionResult WardStockMoved() => Redirect(CareEndpoints.WardStock);

    [HttpGet(CareEndpoints.WardStock)]
    public IActionResult WardStock()
    {
        World.Data.Heard(Request.Headers.TraceParent, Request.Headers.Baggage);
        return Content(TraceEcho.Traceparent(Request, World.Key, Service<Collector>()), PlainText);
    }

    private CurrentWorld World => Service<CurrentWorld>();

    private string AtTheSecondOrigin(string path) => Service<SecondOrigin>().AddressBeside(Request) + path + "?" + WorldKey.AtTheSecondOrigin + "=" + World.Key;

    private TService Service<TService>()
        where TService : notnull
        => HttpContext.RequestServices.GetRequiredService<TService>();
}

public sealed record PharmacyCheck(string Ward, string PharmacyStock);

public static class PharmacyCheckEvents
{
    public static readonly AppEvent CheckPharmacy = AppEvent.Declare();
    public static readonly AppEvent CheckWard = AppEvent.Declare();
    public static readonly AppEvent CheckMovedFormulary = AppEvent.Declare();
    public static readonly AppEvent CheckMovedPharmacy = AppEvent.Declare();
    public static readonly AppEvent CheckMovedWard = AppEvent.Declare();
}
