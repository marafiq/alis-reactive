using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.FusionComponents;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenACensusCellIsClicked(string host) : FusionFixture(host)
{
    [Test]
    [FailsFor(Promises.M21_F34.M21_X74001_0)]
    public async Task the_page_hears_the_click_on_a_count()
    {
        var world = await NewWorld();
        await world.Page.GotoAsync(CarePages.WardCensusAsTable);
        var cell = world.Page.Locator("#census-cell");
        await Expect(cell).ToHaveTextAsync("No cell");

        await world.Page.GetByRole(AriaRole.Row, new PageGetByRoleOptions { Name = "North 2", Exact = true })
            .GetByRole(AriaRole.Gridcell, new LocatorGetByRoleOptions { Name = "2", Exact = true }).ClickAsync();

        await Expect(cell).ToHaveTextAsync("2");
    }
}
