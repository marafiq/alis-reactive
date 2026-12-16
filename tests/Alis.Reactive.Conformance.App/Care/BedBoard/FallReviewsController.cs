using Alis.Reactive.Conformance.World;
using Microsoft.AspNetCore.Mvc;

namespace Alis.Reactive.Conformance.App.Care;

public sealed class FallReviewsController : Controller
{
    [HttpGet(CarePages.FallReviews)]
    public IActionResult OfTheWing() => View("/Care/BedBoard/FallReviews.cshtml", new FallReviews([new FallRecord("Ann", 12), new FallRecord("Bo", 45), new FallRecord("Cy", null)]));

    [HttpGet(CarePages.FallReviewsEachRecorded)]
    public IActionResult EachRecorded() => View("/Care/BedBoard/FallReviews.cshtml", new FallReviews([new FallRecord("Ann", 12), new FallRecord("Bo", 45), new FallRecord("Cy", 0)]));
}

public sealed record FallReviews(IReadOnlyList<FallRecord> Residents);

public sealed record FallRecord(string Name, int? DaysSinceFall);
