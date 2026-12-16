using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.FusionComponents;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenStaffPickARoundAction(string host) : FusionFixture(host)
{
    [Test]
    [FailsFor(Promises.M21_F54.M21_X70002_0)]
    public async Task the_chosen_action_names_the_item_staff_clicked()
    {
        var world = await NewWorld();
        await world.Page.GotoAsync(CarePages.RoundActionDial);
        await Expect(world.Page.Locator("#round-action")).ToHaveTextAsync("Nothing chosen");
        await world.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Round actions" }).ClickAsync();
        await world.Page.GetByText("Print chart", new PageGetByTextOptions { Exact = true }).ClickAsync();

        await Expect(world.Page.Locator("#round-action")).ToHaveTextAsync("Print chart");
    }
}
