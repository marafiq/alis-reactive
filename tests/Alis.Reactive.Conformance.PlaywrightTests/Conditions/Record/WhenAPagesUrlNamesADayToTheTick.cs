using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.Conditions;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenAPagesUrlNamesADayToTheTick(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M3_F1.M3_X12_0)]
    public async Task the_urls_day_equals_the_booked_day_to_the_tick_and_a_tick_before_is_another_day()
    {
        var arrival = await NewWorld();
        await arrival.Page.GotoAsync(CarePages.VisitArrivalOnTheBookedTick);
        await Expect(arrival.Page.Locator("#day-check")).ToHaveTextAsync("the booked day");
        await arrival.Page.GotoAsync(CarePages.VisitArrivalATickBefore);
        await Expect(arrival.Page.Locator("#day-check")).ToHaveTextAsync("another day");
    }
}
