using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.Realtime;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenAMessageIsNamedOpenOrError(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M10_F1.M10_X45008_0)]
    public async Task the_message_runs_its_handler_and_the_connections_own_open_logs_nothing()
    {
        var notes = await NewWorld();
        await notes.Page.GotoAsync(CarePages.LiveWardNotes);
        await Expect(notes.Page.Locator("#board-call")).ToHaveTextAsync("1");
        await notes.Push(CareEndpoints.WardBoard, "open", "{\"text\":\"Visiting opens at two.\"}");
        await Expect(notes.Page.Locator("#ward-opens")).ToHaveTextAsync("Visiting opens at two.");
        await notes.Push(CareEndpoints.WardBoard, "error", "{\"text\":\"The night chart was signed twice.\"}");
        await Expect(notes.Page.Locator("#charting-error")).ToHaveTextAsync("The night chart was signed twice.");
        Assert.That(notes.ConsoleErrors, Is.Empty);
    }
}
