using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.Conditions;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenAComponentsDayIsADateOfAFrame(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M3_F1.M3_X50005_0)]
    public async Task the_day_compares_by_its_value_as_a_day_of_the_page_does()
    {
        var framed = await NewWorld();
        await framed.Seed(Seed.TheComponentsVersion(ComponentVersion.Framed));
        await framed.Page.GotoAsync(BenchPages.DayCheck);
        await framed.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Check the day", Exact = true }).ClickAsync();
        await Expect(framed.Page.Locator("#checked")).ToHaveTextAsync("Booked day");
        await framed.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Check the next day", Exact = true }).ClickAsync();
        await Expect(framed.Page.Locator("#checked")).ToHaveTextAsync("Another day");
    }
}
