using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.FusionComponents;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenAChartIsClicked(string host) : FusionFixture(host)
{
    [Test]
    [FailsFor(Promises.M21_F71001.M21_X71001_0)]
    public async Task the_note_under_the_chart_reads_what_its_click_listen_sets()
    {
        var ward = await NewWorld();
        await ward.Page.GotoAsync(CarePages.IntakeColumns);
        await Expect(ward.Page.Locator("#intake-columns").GetByText("Fluid intake by hour", new LocatorGetByTextOptions { Exact = true })).ToBeVisibleAsync();
        await Expect(ward.Page.Locator("#intake-columns-note")).ToHaveTextAsync("-");

        await ward.Page.Locator("#intake-columns").ClickAsync();

        await Expect(ward.Page.Locator("#intake-columns-note")).ToHaveTextAsync("Chart read");
    }
}
