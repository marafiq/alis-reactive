using Alis.Reactive.Conformance.World;
using Microsoft.AspNetCore.Mvc;

namespace Alis.Reactive.Conformance.App.Care;

public sealed class SavedArrivalController : Controller
{
    [HttpGet(CarePages.SavedArrival)]
    public IActionResult Open() => View("/Care/Admission/SavedArrival.cshtml", SavedArrival.ForReview());

    [HttpPost(CarePages.SavedArrival)]
    public IActionResult Save([FromForm] SavedArrival arrival) => Content(arrival.Receipt(), "text/plain");
}
