using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.FusionComponents;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenAHeatMapsCellIsClicked(string host) : FusionFixture(host)
{
    [Test]
    [FailsFor(Promises.M21_F71007.M21_X71007_0)]
    public async Task the_note_under_the_heat_map_reads_what_its_cell_click_listen_sets()
    {
        var ward = await NewWorld();
        await ward.Page.GotoAsync(CarePages.VisitHours);
        await Expect(ward.Page.Locator("#visit-hours").GetByText("Visits by day", new LocatorGetByTextOptions { Exact = true })).ToBeVisibleAsync();
        await Expect(ward.Page.Locator("#visit-hours-note")).ToHaveTextAsync("-");

        await ward.Page.Locator("#visit-hours_HeatMapRect_1").ClickAsync(new LocatorClickOptions { Position = new Position { X = 4, Y = 4 }, Force = true });

        await Expect(ward.Page.Locator("#visit-hours-note")).ToHaveTextAsync("Visits read");
    }
}
