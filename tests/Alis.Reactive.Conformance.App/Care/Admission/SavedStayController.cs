using Alis.Reactive.Conformance.World;
using Microsoft.AspNetCore.Mvc;

namespace Alis.Reactive.Conformance.App.Care;

public sealed class SavedStayController : Controller
{
    [HttpGet(CarePages.SavedStay)]
    public IActionResult Open() => View("/Care/Admission/SavedStay.cshtml", SavedStay.ForConfirmation());

    [HttpPost(CarePages.SavedStay)]
    public IActionResult Save([FromForm] SavedStay stay) => Content(stay.Receipt(), "text/plain");
}
