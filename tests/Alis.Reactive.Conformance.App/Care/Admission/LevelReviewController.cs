using System.Globalization;
using Alis.Reactive.Conformance.World;
using Alis.Reactive.TriggersAndPipelines;
using Microsoft.AspNetCore.Mvc;

namespace Alis.Reactive.Conformance.App.Care;

public sealed class LevelReviewController : Controller
{
    private const string PlainText = "text/plain";

    [HttpGet(CarePages.LevelReview)]
    public IActionResult Review() => View("/Care/Admission/LevelReview.cshtml", new LevelReview());

    [HttpPost(CareEndpoints.LevelReviews)]
    public IActionResult Save([FromBody] LevelReview review) => Reviewed(review);

    [HttpPost(CareEndpoints.LevelReviewsAsAForm)]
    public IActionResult SaveAsAForm([FromForm] LevelReview review) => Reviewed(review);

    private IActionResult Reviewed(LevelReview review)
    {
        if (!ModelState.IsValid) return BadRequest();
        return Content($"Reviewed at level {((int)review.Level).ToString(CultureInfo.InvariantCulture)}", PlainText);
    }
}

public sealed class LevelReview
{
    public ReviewLevel Level { get; set; }
}

public static class LevelReviewButtons
{
    public static readonly AppEvent SaveAsJson = AppEvent.Declare();

    public static readonly AppEvent SaveAsAForm = AppEvent.Declare();
}
