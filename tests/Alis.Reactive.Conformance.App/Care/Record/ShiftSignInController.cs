using Alis.Reactive.Conformance.World;
using Alis.Reactive.TriggersAndPipelines;
using Microsoft.AspNetCore.Mvc;

namespace Alis.Reactive.Conformance.App.Care;

public sealed class ShiftSignInController : Controller
{
    private const string PlainText = "text/plain";

    [HttpGet(CarePages.ShiftSignIn)]
    public IActionResult SignIn() => View("/Care/Record/ShiftSignIn.cshtml", new ShiftSignIn { Badge = "B-12" });

    [HttpPost(CareEndpoints.ShiftSignIns)]
    public IActionResult SignedIn([FromForm] ShiftSignIn signIn)
    {
        if (!ModelState.IsValid) return BadRequest();
        return Content($"{signIn.Name} on the {signIn.Shift} shift with badge {signIn.Badge}", PlainText);
    }
}

public enum CareShift
{
    Day = 0,
    Night = 1,
}

public sealed class ShiftSignIn
{
    public string? Name { get; set; }

    public string? Badge { get; set; }

    public CareShift Shift { get; set; }
}

public static class ShiftSignInButtons
{
    public static readonly AppEvent SignInForTheNight = AppEvent.Declare();

    public static readonly AppEvent SignInForTheDay = AppEvent.Declare();
}
