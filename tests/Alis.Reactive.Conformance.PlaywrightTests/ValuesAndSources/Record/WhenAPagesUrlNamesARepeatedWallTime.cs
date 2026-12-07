using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.ValuesAndSources;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenAPagesUrlNamesARepeatedWallTime(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M2_F2.M2_X9_0)]
    public async Task the_repeated_wall_time_takes_the_zones_standard_offset_and_a_wall_time_held_once_keeps_its_own()
    {
        var arrival = await NewWorldInZone(Zones.NewYork);
        await arrival.Page.GotoAsync(CarePages.VisitArrivalInTheRepeatedHour);
        await Expect(arrival.Page.Locator("#arrives")).ToHaveTextAsync("2026-11-01T01:30:00-05:00");
        await arrival.Page.GotoAsync(CarePages.VisitArrivalAnHourBefore);
        await Expect(arrival.Page.Locator("#arrives")).ToHaveTextAsync("2026-11-01T00:30:00-04:00");
    }
}
