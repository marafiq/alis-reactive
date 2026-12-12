using System.Web.Mvc;
using Alis.Reactive.Conformance.World;

namespace Alis.Reactive.Conformance.App.Care;

public sealed class SignedNoteController : Controller
{
    [HttpGet]
    [Address(CarePages.SignedNote)]
    public ActionResult Open() => View("/Care/Record/SignedNote.cshtml", SignedNote.ForReview());

    [HttpPost]
    [Address(CarePages.SignedNote)]
    public ActionResult Save(SignedNote note) => Content(note.Receipt(), "text/plain");
}
