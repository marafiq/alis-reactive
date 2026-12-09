using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.FusionComponents;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenStaffReadTheCareTimeline(string host) : FusionFixture(host)
{
    [Test]
    [FailsFor(Promises.M21_F61.M21_X70009_0)]
    public async Task the_timeline_shows_the_views_items_and_a_step_reads_its_layout()
    {
        var world = await NewWorld();
        await world.Page.GotoAsync(CarePages.CareTimelineView);
        await Expect(world.Page.GetByText("Admitted 09:00", new PageGetByTextOptions { Exact = true })).ToBeVisibleAsync();
        await Expect(world.Page.Locator("#timeline-layout")).ToHaveTextAsync("-");
        await world.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Read layout", Exact = true }).ClickAsync();

        await Expect(world.Page.Locator("#timeline-layout")).ToHaveTextAsync("Horizontal");
    }
}
