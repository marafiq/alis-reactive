using System.Globalization;
using Alis.Reactive.Conformance.World;
using Alis.Reactive.RequestsAndResponses;
using Alis.Reactive.Validation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace Alis.Reactive.Conformance.App.Care;

public sealed class FilteredNotesController : Controller
{
    private const string PlainText = "text/plain";

    [HttpGet(CarePages.FilteredNotes)]
    public IActionResult OfTheFilters() => View("/Care/Admission/FilteredNotes.cshtml", new FilteredNote());

    [HttpPost(CareEndpoints.FilteredNotesSaved)]
    public IActionResult Save([FromBody] FilteredNote note, [FromQuery] FilteredNote filter)
    {
        var validation = this.Validate<FilteredNote, FilteredNoteRules>(note);
        if (!validation.IsValid) return validation.ToErrorResponse();
        var shown = ModelState.GetFieldValidationState("filter.Count") == ModelValidationState.Invalid ? "a count it refused" : filter.Count.ToString(CultureInfo.InvariantCulture);
        return Content(note.Text + ", filtered by " + shown, PlainText);
    }
}

public sealed class FilteredNote
{
    public string? Text { get; set; }

    public int Count { get; set; }
}

public sealed class FilteredNoteRules : ReactiveValidator<FilteredNote>
{
    public FilteredNoteRules() => RuleFor(note => note.Text).NotEmpty().WithMessage("Write the note.");
}
