using Alis.Reactive.Conformance.World;
using Microsoft.AspNetCore.Mvc;

namespace Alis.Reactive.Conformance.App.Care;

public sealed class SleepNoteController : Controller
{
    private const string Slept = "USER_TEXT: Resident slept ^^^";

    [HttpGet(CarePages.SleepNote)]
    public IActionResult Blank() => View("/Care/Handover/SleepNote.cshtml", new SleepNote());

    [HttpPost(SleepNoteEndpoints.Suggestion)]
    [ValidateAntiForgeryToken]
    public IActionResult Suggestion([FromBody] SleepNoteChat? chat)
    {
        var typed = chat?.Messages.LastOrDefault(message => message.Role == "user")?.Content;
        return Content(typed is not null && typed.EndsWith(Slept, StringComparison.Ordinal) ? "OK:[through the night.]" : "NO_PREDICTION", "text/plain");
    }
}

public sealed class SleepNote
{
    public string? Note { get; set; }
}

public sealed record SleepNoteChat(IReadOnlyList<SleepNoteMessage> Messages);

public sealed record SleepNoteMessage(string Role, string Content);

public static class SleepNoteEndpoints
{
    public const string Suggestion = CarePages.SleepNote + "/suggestion";
}
