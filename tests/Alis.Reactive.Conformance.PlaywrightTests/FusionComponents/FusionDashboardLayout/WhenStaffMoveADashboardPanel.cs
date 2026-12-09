using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.FusionComponents;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenStaffMoveADashboardPanel(string host) : FusionFixture(host)
{
    [Test]
    [FailsFor(Promises.M21_F69.M21_X70017_0)]
    public async Task dragging_a_panel_tells_the_page_it_moved()
    {
        var world = await NewWorld();
        await world.Page.GotoAsync(CarePages.WardDashboard);
        await Expect(world.Page.Locator("#dashboard-state")).ToHaveTextAsync("Not moved");
        await world.Page.GetByText("Census", new PageGetByTextOptions { Exact = true }).DragToAsync(world.Page.GetByText("Falls", new PageGetByTextOptions { Exact = true }));

        await Expect(world.Page.Locator("#dashboard-state")).ToHaveTextAsync("Panel moved");
    }
}
