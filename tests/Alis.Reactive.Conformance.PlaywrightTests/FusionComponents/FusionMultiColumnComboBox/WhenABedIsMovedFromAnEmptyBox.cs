using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.FusionComponents;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenABedIsMovedFromAnEmptyBox(string host) : FusionFixture(host)
{
    [Test]
    [FailsFor(Promises.M21_F31.M21_X53002_0)]
    public async Task the_first_choice_shows_its_bed_and_the_next_shows_the_bed_it_left()
    {
        var allocation = await NewWorld();
        await allocation.Page.GotoAsync(CarePages.BedAllocation);
        await allocation.Page.GetByRole(AriaRole.Group, new PageGetByRoleOptions { Name = "Bed move", Exact = true }).GetByRole(AriaRole.Combobox).PressAsync("Alt+ArrowDown");
        await allocation.Page.GetByRole(AriaRole.Gridcell, new PageGetByRoleOptions { Name = "12A Maple", Exact = true }).ClickAsync();
        await Expect(allocation.Page.Locator("#move-to")).ToHaveTextAsync("12A Maple");
        await Expect(allocation.Page.GetByRole(AriaRole.Gridcell, new PageGetByRoleOptions { Name = "12A Maple", Exact = true })).ToBeHiddenAsync();
        await allocation.Page.GetByRole(AriaRole.Group, new PageGetByRoleOptions { Name = "Bed move", Exact = true }).GetByRole(AriaRole.Combobox).PressAsync("Alt+ArrowDown");
        await allocation.Page.GetByRole(AriaRole.Gridcell, new PageGetByRoleOptions { Name = "14B Cedar", Exact = true }).ClickAsync();
        await Expect(allocation.Page.Locator("#move-to")).ToHaveTextAsync("14B Cedar");
        await Expect(allocation.Page.Locator("#move-from")).ToHaveTextAsync("12A Maple");
    }
}
