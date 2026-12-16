using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.Realtime;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenAMessageIsNamedClosed(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M10_F1.X21_17_0)]
    public async Task the_message_runs_its_handler_with_its_data_and_giving_up_runs_the_closed_steps()
    {
        var notes = await NewWorld();
        await notes.Page.GotoAsync(CarePages.LiveWardNotes);
        await Expect(notes.Page.Locator("#board-call")).ToHaveTextAsync("1");
        await notes.Opened(CareEndpoints.RoundFeed);
        await notes.Push(CareEndpoints.WardBoard, "closed", "{\"text\":\"The ward closes for cleaning at noon.\"}");
        await Expect(notes.Page.Locator("#ward-note")).ToHaveTextAsync("The ward closes for cleaning at noon.");
        await notes.Push(CareEndpoints.RoundFeed, "closed", "[{\"text\":\"The round feed closes at noon.\"}]");
        await Expect(notes.Page.Locator("#feed-note")).ToHaveTextAsync("The round feed closes at noon.");
        await notes.Refuse(CareEndpoints.WardBoard);
        await Expect(notes.Page.Locator("#board-given-up")).ToHaveTextAsync("given up");
        await Expect(notes.Page.Locator("#ward-note")).ToHaveTextAsync("The ward closes for cleaning at noon.");
    }
}
