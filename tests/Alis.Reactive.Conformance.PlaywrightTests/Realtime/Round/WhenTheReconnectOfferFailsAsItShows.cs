using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.Realtime;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenTheReconnectOfferFailsAsItShows(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M10_F1.M10_X45004_0)]
    public async Task the_stream_runs_its_closed_steps_and_the_console_names_the_offers_failure()
    {
        var jammed = await NewWorld();
        await jammed.Page.GotoAsync(CarePages.LiveWardNotesUnderAJammedOffer);
        await Expect(jammed.Page.Locator("#board-call")).ToHaveTextAsync("1");
        await jammed.Refuse(CareEndpoints.WardBoard);
        await Expect(jammed.Page.Locator("#board-given-up")).ToHaveTextAsync("given up");
        Assert.That(jammed.ConsoleErrors, Does.Contain("The plugin 'reconnect' threw from show(retry): The offer's banner is torn."));

        var rejecting = await NewWorld();
        await rejecting.Page.GotoAsync(CarePages.LiveWardNotesUnderARejectingOffer);
        await Expect(rejecting.Page.Locator("#board-call")).ToHaveTextAsync("1");
        await rejecting.Refuse(CareEndpoints.WardBoard);
        await Expect(rejecting.Page.Locator("#board-given-up")).ToHaveTextAsync("given up");
        Assert.That(rejecting.ConsoleErrors, Does.Contain("The plugin 'reconnect' rejected from show(retry): The offer's banner did not load."));
    }
}
