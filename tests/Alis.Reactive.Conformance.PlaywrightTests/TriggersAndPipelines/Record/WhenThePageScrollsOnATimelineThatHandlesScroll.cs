using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.TriggersAndPipelines;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenThePageScrollsOnATimelineThatHandlesScroll(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M1_F2.M1_X4_4)]
    public async Task the_browsers_scroll_runs_no_handler_and_the_button_that_raises_scroll_runs_it()
    {
        var night = await NewWorld();
        await night.Page.GotoAsync(CarePages.NightTimeline);
        await night.Page.Keyboard.PressAsync("End");
        await night.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Sign the timeline", Exact = true }).ClickAsync();
        await Expect(night.Page.Locator("#timeline-signed")).ToHaveTextAsync("yes");
        await Expect(night.Page.Locator("#latest-check-shown")).ToHaveTextAsync("no");
        await night.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Show the latest check", Exact = true }).ClickAsync();
        await Expect(night.Page.Locator("#latest-check-shown")).ToHaveTextAsync("yes");
    }
}
