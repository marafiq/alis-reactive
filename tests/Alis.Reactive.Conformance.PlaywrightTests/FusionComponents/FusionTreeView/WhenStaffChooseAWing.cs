using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.FusionComponents;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenStaffChooseAWing(string host) : FusionFixture(host)
{
    [Test]
    [FailsFor(Promises.M21_F68.M21_X70016_0)]
    public async Task the_chosen_wing_names_the_node_staff_clicked()
    {
        var world = await NewWorld();
        await world.Page.GotoAsync(CarePages.WingTree);
        await Expect(world.Page.Locator("#wing-chosen")).ToHaveTextAsync("No wing chosen");
        await world.Page.GetByRole(AriaRole.Treeitem, new PageGetByRoleOptions { Name = "Lily wing" }).ClickAsync();

        await Expect(world.Page.Locator("#wing-chosen")).ToHaveTextAsync("Lily wing");
    }
}
