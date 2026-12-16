using Alis.Reactive.Conformance.World;
using Microsoft.AspNetCore.Mvc;

namespace Alis.Reactive.Conformance.App.Refusals;

public sealed class DoseBookController : Controller
{
    private const string PlainText = "text/plain";

    [HttpGet(RefusalPages.DoseBookKeyedByNumber)]
    public IActionResult KeyedByNumber() => View("/Refusals/PathsAndWire/DoseBookKeyedByNumber.cshtml", DoseBook.OfTheResident());

    [HttpGet(RefusalPages.DoseBookKeyedByName)]
    public IActionResult KeyedByName() => View("/Refusals/PathsAndWire/DoseBookKeyedByName.cshtml", DoseBook.OfTheResident());

    [HttpPost(DoseBooks.Saved)]
    public IActionResult Save([FromBody] DoseBook book)
        => Content(string.Join("; ", book.Doses.Select(dose => $"dose {dose.Key} {dose.Value.Amount}")), PlainText);
}

public sealed class DoseBook
{
    public Dictionary<string, DoseBookEntry> Doses { get; set; } = [];

    internal static DoseBook OfTheResident() => new() { Doses = new Dictionary<string, DoseBookEntry> { ["0"] = new(), ["am"] = new() } };
}

public sealed class DoseBookEntry
{
    public string? Amount { get; set; }
}

public static class DoseBooks
{
    public const string Saved = RefusalPages.Area + "paths-and-wire/dose-book/saved";
}
