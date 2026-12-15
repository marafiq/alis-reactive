using Alis.Reactive.Conformance.App.Components;
using Alis.Reactive.Conformance.World;
using Microsoft.AspNetCore.Mvc;

namespace Alis.Reactive.Conformance.App.Bench;

public sealed class VendorAnswersController : Controller
{
    [HttpGet(BenchPages.VendorsAnswers)]
    public IActionResult Answers() => View("/Bench/Vendors/Answers.cshtml", new AnswersBoard(TheThreeResidents()));

    [HttpGet(BenchPages.VendorsPairedAnswers)]
    public IActionResult PairedAnswers() => View(
        "/Bench/Vendors/PairedAnswers.cshtml",
        new PairedAnswersBoard([new RecordStart { Name = "Ada", Count = 2 }, new RecordStart { Name = "Bea", Count = 4 }, new RecordStart { Name = "Cy", Count = 1 }]));

    private static List<ItemStart> TheThreeResidents() => [new ItemStart { Name = "Ada", Value = 2 }, new ItemStart { Name = "Bea", Value = 4 }, new ItemStart { Name = "Cy", Value = 1 }];
}

public sealed record AnswersBoard(IReadOnlyList<ItemStart> Items);

public sealed record PairedAnswersBoard(IReadOnlyList<RecordStart> Records);
