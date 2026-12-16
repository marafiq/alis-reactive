using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.FusionComponents;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenStaffDismissTheDischargeNotice(string host) : FusionFixture(host)
{
    [Test]
    [FailsFor(Promises.M21_F58.M21_X70006_0)]
    public async Task closing_the_notice_marks_it_dismissed()
    {
        var world = await NewWorld();
        await world.Page.GotoAsync(CarePages.DischargeNotice);
        await Expect(world.Page.GetByText("Discharge saved", new PageGetByTextOptions { Exact = true })).ToBeVisibleAsync();
        await Expect(world.Page.Locator("#notice-state")).ToHaveTextAsync("Showing");
        await world.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Close", Exact = true }).ClickAsync();

        await Expect(world.Page.Locator("#notice-state")).ToHaveTextAsync("Dismissed");
    }
}
