using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.FusionComponents;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenALinearGaugeIsPressed(string host) : FusionFixture(host)
{
    [Test]
    [FailsFor(Promises.M21_F71006.M21_X71006_0)]
    public async Task the_note_under_the_gauge_reads_what_its_mouse_down_listen_sets()
    {
        var ward = await NewWorld();
        await ward.Page.GotoAsync(CarePages.BathTemperature);
        await Expect(ward.Page.Locator("#bath-temperature").GetByText("Bath temperature", new LocatorGetByTextOptions { Exact = true })).ToBeVisibleAsync();
        await Expect(ward.Page.Locator("#bath-temperature-note")).ToHaveTextAsync("-");

        await ward.Page.Locator("#bath-temperature").ClickAsync();

        await Expect(ward.Page.Locator("#bath-temperature-note")).ToHaveTextAsync("Bath read");
    }
}
