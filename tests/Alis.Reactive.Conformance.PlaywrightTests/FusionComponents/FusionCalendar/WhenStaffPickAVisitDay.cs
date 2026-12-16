using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.FusionComponents;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenStaffPickAVisitDay(string host) : FusionFixture(host)
{
    [Test]
    [FailsFor(Promises.M21_F55.M21_X70003_0)]
    public async Task clicking_a_day_tells_the_page_the_visit_day_changed()
    {
        var world = await NewWorld();
        await world.Page.GotoAsync(CarePages.VisitDayCalendar);
        await Expect(world.Page.Locator("#visit-day-chosen")).ToHaveTextAsync("No day chosen");
        await world.Page.GetByText("15", new PageGetByTextOptions { Exact = true }).ClickAsync();

        await Expect(world.Page.Locator("#visit-day-chosen")).ToHaveTextAsync("Visit day chosen");
    }
}
