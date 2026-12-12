using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.FusionComponents;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenACircularGaugeIsPressed(string host) : FusionFixture(host)
{
    [Test]
    [FailsFor(Promises.M21_F71005.M21_X71005_0)]
    public async Task the_note_under_the_gauge_reads_what_its_mouse_down_listen_sets()
    {
        var ward = await NewWorld();
        await ward.Page.GotoAsync(CarePages.RoomTemperature);
        await Expect(ward.Page.Locator("#room-temperature").GetByText("Room temperature", new LocatorGetByTextOptions { Exact = true })).ToBeVisibleAsync();
        await Expect(ward.Page.Locator("#room-temperature-note")).ToHaveTextAsync("-");

        await ward.Page.Locator("#room-temperature").ClickAsync();

        await Expect(ward.Page.Locator("#room-temperature-note")).ToHaveTextAsync("Temperature read");
    }
}
