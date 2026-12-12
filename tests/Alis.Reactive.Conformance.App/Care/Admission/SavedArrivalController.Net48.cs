using System.Web.Mvc;
using Alis.Reactive.Conformance.World;

namespace Alis.Reactive.Conformance.App.Care;

public sealed class SavedArrivalController : Controller
{
    [HttpGet]
    [Address(CarePages.SavedArrival)]
    public ActionResult Open() => View("/Care/Admission/SavedArrival.cshtml", SavedArrival.ForReview());

    [HttpPost]
    [Address(CarePages.SavedArrival)]
    public ActionResult Save(SavedArrival arrival) => Content(arrival.Receipt(), "text/plain");
}
