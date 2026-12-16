using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.FusionComponents;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenTheBedCardThePageRenderedIsReplaced(string host) : FusionFixture(host)
{
    [Test]
    [FailsFor(Promises.M21_F2.M21_X4_1)]
    public async Task a_right_click_on_its_area_runs_the_loaded_cards_menu()
    {
        var replaced = await NewWorld();
        await replaced.Page.GotoAsync(CarePages.BedMenusFromBed4);
        await Expect(replaced.Page.GetByRole(AriaRole.Region, new PageGetByRoleOptions { Name = "Beds", Exact = true }).GetByRole(AriaRole.Paragraph)).ToHaveTextAsync("Bed 4, North wing");
        await replaced.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Bed 5", Exact = true }).ClickAsync();
        await Expect(replaced.Page.GetByRole(AriaRole.Region, new PageGetByRoleOptions { Name = "Beds", Exact = true }).GetByRole(AriaRole.Paragraph)).ToHaveTextAsync("Bed 5, North wing");
        await replaced.Page.GetByRole(AriaRole.Region, new PageGetByRoleOptions { Name = "Beds", Exact = true }).ClickAsync(new LocatorClickOptions { Button = MouseButton.Right });

        await Expect(replaced.Page.Locator("#opening-status")).ToHaveTextAsync("Opened for Bed 5, North wing");

        var kept = await NewWorld();
        await kept.Page.GotoAsync(CarePages.BedMenusFromBed4);
        await Expect(kept.Page.GetByRole(AriaRole.Region, new PageGetByRoleOptions { Name = "Beds", Exact = true }).GetByRole(AriaRole.Paragraph)).ToHaveTextAsync("Bed 4, North wing");
        await kept.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Bed 5", Exact = true }).ClickAsync();
        await Expect(kept.Page.GetByRole(AriaRole.Region, new PageGetByRoleOptions { Name = "Beds", Exact = true }).GetByRole(AriaRole.Paragraph)).ToHaveTextAsync("Bed 5, North wing");
        await kept.Page.GetByRole(AriaRole.Region, new PageGetByRoleOptions { Name = "Wing", Exact = true }).ClickAsync(new LocatorClickOptions { Button = MouseButton.Right });

        await Expect(kept.Page.Locator("#wing-status")).ToHaveTextAsync("Opened");
    }
}
