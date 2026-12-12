using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.FusionComponents;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenStaffPickAResidentInTheTree(string host) : FusionFixture(host)
{
    [Test]
    [FailsFor(Promises.M21_F73005.M21_X73005_0)]
    public async Task the_tree_names_the_row_staff_picked()
    {
        var tree = await NewWorld();
        await tree.Page.GotoAsync(CarePages.ResidentTree);
        await Expect(tree.Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions { Name = "Resident tree", Exact = true })).ToBeVisibleAsync();
        var selected = tree.Page.GetByRole(AriaRole.Status, new PageGetByRoleOptions { Name = "Selected row", Exact = true });
        await Expect(selected).ToHaveTextAsync("None");

        await tree.Page.GetByRole(AriaRole.Gridcell, new PageGetByRoleOptions { Name = "Ben", Exact = true }).ClickAsync();
        await Expect(selected).ToHaveTextAsync("2");
    }
}
