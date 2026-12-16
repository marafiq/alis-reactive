using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.FusionComponents;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenASparklineIsClicked(string host) : FusionFixture(host)
{
    [Test]
    [FailsFor(Promises.M21_F71004.M21_X71004_0)]
    public async Task the_note_under_the_sparkline_reads_what_its_click_listen_sets()
    {
        var ward = await NewWorld();
        await ward.Page.GotoAsync(CarePages.PulseTrend);
        await Expect(ward.Page.Locator("#pulse-trend_svg")).ToBeVisibleAsync();
        await Expect(ward.Page.Locator("#pulse-trend-note")).ToHaveTextAsync("-");

        await ward.Page.Locator("#pulse-trend").ClickAsync();

        await Expect(ward.Page.Locator("#pulse-trend-note")).ToHaveTextAsync("Pulse read");
    }
}
