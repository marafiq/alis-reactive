using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.ArrayLambdas;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenALambdaComparesADatesDayWithADayTheAppWritesByName(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M4_F1.M4_X47002_0)]
    public async Task the_visits_on_their_booked_day_are_counted_by_the_days_number()
    {
        var week = await NewWorld();
        await week.Page.GotoAsync(CarePages.VisitDays);
        await Expect(week.Page.Locator("#visit-days-status")).ToHaveTextAsync("Counted");
        await Expect(week.Page.Locator("#on-day-count")).ToHaveTextAsync("2");
        await Expect(week.Page.Locator("#moved-count")).ToHaveTextAsync("1");
    }
}
