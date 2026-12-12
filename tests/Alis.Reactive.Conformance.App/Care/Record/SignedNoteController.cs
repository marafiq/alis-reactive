using Alis.Reactive.Conformance.World;
using Microsoft.AspNetCore.Mvc;

namespace Alis.Reactive.Conformance.App.Care;

public sealed class SignedNoteController : Controller
{
    [HttpGet(CarePages.SignedNote)]
    public IActionResult Open() => View("/Care/Record/SignedNote.cshtml", SignedNote.ForReview());

    [HttpPost(CarePages.SignedNote)]
    public IActionResult Save([FromForm] SignedNote note) => Content(note.Receipt(), "text/plain");
}
