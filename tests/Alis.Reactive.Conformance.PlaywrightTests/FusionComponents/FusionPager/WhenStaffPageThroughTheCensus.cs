using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.FusionComponents;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenStaffPageThroughTheCensus(string host) : FusionFixture(host)
{
    [Test]
    [FailsFor(Promises.M21_F56.M21_X70004_0)]
    public async Task the_census_page_names_the_page_staff_clicked()
    {
        var world = await NewWorld();
        await world.Page.GotoAsync(CarePages.CensusPager);
        await Expect(world.Page.Locator("#census-page")).ToHaveTextAsync("1");
        await world.Page.GetByText("2", new PageGetByTextOptions { Exact = true }).ClickAsync();

        await Expect(world.Page.Locator("#census-page")).ToHaveTextAsync("2");
    }
}
