using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.ValuesAndSources;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenAPagesUrlHoldsAnInstantATickPastAValue(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M2_F2.M2_X44006_0)]
    public async Task the_instant_a_tick_past_noon_is_another_moment_and_noon_is_the_expected_one()
    {
        var past = await NewWorld();
        await past.Page.GotoAsync(CarePages.VisitArrivalATickPastNoon);
        await Expect(past.Page.Locator("#arrival-check")).ToHaveTextAsync("at another moment");

        var noon = await NewWorld();
        await noon.Page.GotoAsync(CarePages.VisitArrivalAtNoon);
        await Expect(noon.Page.Locator("#arrival-check")).ToHaveTextAsync("at the expected moment");
    }
}
