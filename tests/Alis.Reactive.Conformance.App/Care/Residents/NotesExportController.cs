using System.Text;
using Alis.Reactive.Conformance.World;
using Alis.Reactive.TriggersAndPipelines;
using Microsoft.AspNetCore.Mvc;

namespace Alis.Reactive.Conformance.App.Care;

public sealed class NotesExportController : Controller
{
    private const string PlainText = "text/plain";

    [HttpGet(CarePages.NotesExport)]
    public IActionResult Export() => View("/Care/Residents/NotesExport.cshtml", new NotesExport("June"));

    [HttpGet(CareEndpoints.NotesOutsideTheirForm)]
    public IActionResult OutsideTheirForm()
    {
        Response.Headers.ContentDisposition = "attachment; filename*=UTF-8''June/notes.txt";
        return File(Encoding.UTF8.GetBytes("Ada Hart slept well"), PlainText);
    }

    [HttpGet(CareEndpoints.NotesUnderASpacedName)]
    public IActionResult UnderASpacedName()
    {
        Response.Headers.ContentDisposition = "attachment; filename*=UTF-8''June notes.txt";
        return File(Encoding.UTF8.GetBytes("Ada Hart slept well"), PlainText);
    }

    [HttpGet(CareEndpoints.NotesUnderAnUntaggedLanguage)]
    public IActionResult UnderAnUntaggedLanguage()
    {
        Response.Headers.ContentDisposition = "attachment; filename*=UTF-8'not a language'June.txt";
        return File(Encoding.UTF8.GetBytes("Ada Hart slept well"), PlainText);
    }

    [HttpGet(CareEndpoints.NotesInTheirForm)]
    public IActionResult InTheirForm()
    {
        Response.Headers.ContentDisposition = "attachment; filename*=UTF-8''June-notes.txt";
        return File(Encoding.UTF8.GetBytes("Ada Hart slept well"), PlainText);
    }
}

public sealed record NotesExport(string Month);

public static class NotesExportButtons
{
    public static readonly AppEvent ExportTheSlashedName = AppEvent.Declare();

    public static readonly AppEvent ExportTheSpacedName = AppEvent.Declare();

    public static readonly AppEvent ExportTheUntaggedLanguage = AppEvent.Declare();

    public static readonly AppEvent ExportTheNotes = AppEvent.Declare();
}
