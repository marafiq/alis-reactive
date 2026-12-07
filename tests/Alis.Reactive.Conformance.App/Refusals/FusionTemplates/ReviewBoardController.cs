using Alis.Reactive.Conformance.World;
using Alis.Reactive.TriggersAndPipelines;
using Microsoft.AspNetCore.Mvc;

namespace Alis.Reactive.Conformance.App.Refusals;

public sealed class ReviewBoardController : Controller
{
    [HttpGet(RefusalPages.ReviewBoardByTemplatedEvent)]
    public IActionResult ByTemplatedEvent() => View("/Refusals/FusionTemplates/ReviewBoard.cshtml", new ReviewBoard([new BoardResident("R-101", "Ann"), new BoardResident("R-102", "Bo")]));

    [HttpGet(RefusalPages.ReviewBoardByPlainEvent)]
    public IActionResult ByPlainEvent() => View("/Refusals/FusionTemplates/ReviewBoardByPlainEvent.cshtml", new ReviewBoard([new BoardResident("R-101", "Ann"), new BoardResident("R-102", "Bo")]));
}

public sealed record ReviewBoard(IReadOnlyList<BoardResident> Residents);

public sealed record BoardResident(string ResidentId, string Name);

public sealed class ReviewBoardStart
{
    public string? ResidentId { get; init; }
}

public static class TemplatedReviewEvents
{
    public static readonly AppEvent<ReviewBoardStart> StartReview = AppEvent.Declare<ReviewBoardStart>(name: "review:${resident}");
}

public static class PlainReviewEvents
{
    public static readonly AppEvent<ReviewBoardStart> StartReview = AppEvent.Declare<ReviewBoardStart>(name: "review:resident");
}
