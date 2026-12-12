using System.Globalization;
using Alis.Reactive.Conformance.World;
using Alis.Reactive.RequestsAndResponses;
using Alis.Reactive.Validation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace Alis.Reactive.Conformance.App.Care;

public sealed class PagedNotesController : Controller
{
    private const string PlainText = "text/plain";

    [HttpGet(CarePages.PagedNotes)]
    public IActionResult OfThePages() => View("/Care/Admission/PagedNotes.cshtml", new PagedNote());

    [HttpPost(CareEndpoints.PagedNotesSaved)]
    public IActionResult Save([FromBody] PagedNote note, [FromQuery, System.ComponentModel.DataAnnotations.Range(1, 9)] int page = 0)
    {
        var validation = this.Validate<PagedNote, PagedNoteRules>(note);
        if (!validation.IsValid) return validation.ToErrorResponse();
        var shown = ModelState.GetFieldValidationState(nameof(page)) == ModelValidationState.Invalid ? 1 : page;
        return Content(note.Text + ", page " + shown.ToString(CultureInfo.InvariantCulture), PlainText);
    }
}

public sealed class PagedNote
{
    public string? Text { get; set; }
}

public sealed class PagedNoteRules : ReactiveValidator<PagedNote>
{
    public PagedNoteRules() => RuleFor(note => note.Text).NotEmpty().WithMessage("Write the note.");
}
