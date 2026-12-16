using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.FusionComponents;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenAMapIsClicked(string host) : FusionFixture(host)
{
    [Test]
    [FailsFor(Promises.M21_F71009.M21_X71009_0)]
    public async Task the_note_under_the_map_reads_what_its_click_listen_sets()
    {
        var ward = await NewWorld();
        await ward.Page.GotoAsync(CarePages.WingMap);
        await Expect(ward.Page.Locator("#wing-map").GetByText("Wings of the home", new LocatorGetByTextOptions { Exact = true })).ToBeVisibleAsync();
        await Expect(ward.Page.Locator("#wing-map-note")).ToHaveTextAsync("-");

        await ward.Page.Locator("#wing-map").ClickAsync();

        await Expect(ward.Page.Locator("#wing-map-note")).ToHaveTextAsync("Wing read");
    }
}
