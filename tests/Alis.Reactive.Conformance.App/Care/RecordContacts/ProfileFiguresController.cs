using System.Globalization;
using Alis.Reactive.Conformance.World;
using Alis.Reactive.TriggersAndPipelines;
using Microsoft.AspNetCore.Mvc;

namespace Alis.Reactive.Conformance.App.Care;

public sealed class ProfileFiguresController : Controller
{
    [HttpGet(CarePages.ProfileFigures)]
    public IActionResult OfAResident() => View("/Care/RecordContacts/ProfileFigures.cshtml", new ProfileFigures { WeeklyAllowance = 1250.75m, DailyFluidTarget = 1750.5m });

    [HttpPost(ProfileFiguresEndpoints.Figures)]
    public IActionResult Save([FromBody] ProfileFigures figures)
        => Json(new SavedFigures(figures.WeeklyAllowance.ToString(CultureInfo.InvariantCulture), figures.DailyFluidTarget.ToString(CultureInfo.InvariantCulture)));
}

public sealed class ProfileFigures
{
    public decimal WeeklyAllowance { get; set; }

    public decimal DailyFluidTarget { get; set; }
}

public sealed record SavedFigures(string WeeklyAllowance, string DailyFluidTarget);

public static class ProfileFiguresEndpoints
{
    public const string Figures = CarePages.ProfileFigures + "/figures";
}

public static class ProfileFiguresSaves
{
    public static readonly AppEvent Save = AppEvent.Declare();
}
