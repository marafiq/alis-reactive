using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.TriggersAndPipelines;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenThePersonCopiesTextOnAPageThatHandlesCopy(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M1_F2.M1_X4_1)]
    public async Task the_browsers_copy_runs_no_handler_and_the_button_that_raises_copy_runs_it()
    {
        var night = await NewWorld();
        await night.Page.GotoAsync(CarePages.NightPanelOfMondayAndTheWeekend);
        await night.Page.Keyboard.PressAsync("ControlOrMeta+a");
        await night.Page.Keyboard.PressAsync("ControlOrMeta+c");
        await Expect(night.Page.Locator("#days-copied")).ToHaveTextAsync("no");
        await night.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Copy the day panel's days", Exact = true }).ClickAsync();
        await Expect(night.Page.Locator("#days-copied")).ToHaveTextAsync("yes");
    }
}
