using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.FusionComponents;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenStaffResizeTheWardPanes(string host) : FusionFixture(host)
{
    [Test]
    [FailsFor(Promises.M21_F60.M21_X70008_0)]
    public async Task dragging_the_bar_tells_the_page_the_panes_resized()
    {
        var world = await NewWorld();
        await world.Page.GotoAsync(CarePages.WardSplitView);
        await Expect(world.Page.Locator("#pane-state")).ToHaveTextAsync("Not resized");
        await world.Page.GetByRole(AriaRole.Separator, new PageGetByRoleOptions { IncludeHidden = true }).DragToAsync(world.Page.GetByText("Residents", new PageGetByTextOptions { Exact = true }));

        await Expect(world.Page.Locator("#pane-state")).ToHaveTextAsync("Panes resized");
    }
}
