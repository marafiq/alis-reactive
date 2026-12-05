using System.Web.Mvc;
using Alis.Reactive.Conformance.World;

namespace Alis.Reactive.Conformance.App.Care;

public sealed class SavedStayController : Controller
{
    [HttpGet]
    [Address(CarePages.SavedStay)]
    public ActionResult Open() => View("/Care/Admission/SavedStay.cshtml", SavedStay.ForConfirmation());

    [HttpPost]
    [Address(CarePages.SavedStay)]
    public ActionResult Save(SavedStay stay) => Content(stay.Receipt(), "text/plain");
}
