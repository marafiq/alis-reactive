using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.FusionComponents;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenStaffAddAFieldToTheCensus(string host) : FusionFixture(host)
{
    [Test]
    [FailsFor(Promises.M21_F73007.M21_X73007_0)]
    public async Task the_list_names_the_axis_the_field_went_to()
    {
        var census = await NewWorld();
        await census.Page.GotoAsync(CarePages.CensusFieldList);
        await Expect(census.Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions { Name = "Census fields", Exact = true })).ToBeVisibleAsync();
        var placed = census.Page.GetByRole(AriaRole.Status, new PageGetByRoleOptions { Name = "Placed in", Exact = true });
        await Expect(placed).ToHaveTextAsync("Nowhere");

        await census.Page.GetByRole(AriaRole.Treeitem, new PageGetByRoleOptions { Name = "Beds" }).ClickAsync();
        await Expect(placed).ToHaveTextAsync("values");
    }
}
