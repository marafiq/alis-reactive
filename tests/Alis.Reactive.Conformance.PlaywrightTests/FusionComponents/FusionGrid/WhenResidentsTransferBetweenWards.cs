using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.FusionComponents;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenResidentsTransferBetweenWards(string host) : FusionFixture(host)
{
    [Test]
    [FailsFor(Promises.M21_F23.M21_X281_0)]
    public async Task dragging_the_selection_moves_only_those_residents_between_the_two_wards()
    {
        var board = await NewWorld();
        await board.Page.GotoAsync(CarePages.GridWardTransfer);
        var cedar = board.Page.GetByRole(AriaRole.Region, new PageGetByRoleOptions { Name = "Cedar ward", Exact = true });
        var birch = board.Page.GetByRole(AriaRole.Region, new PageGetByRoleOptions { Name = "Birch ward", Exact = true });
        var miriam = cedar.GetByRole(AriaRole.Gridcell, new LocatorGetByRoleOptions { Name = "Miriam Cole", Exact = true });
        var nora = cedar.GetByRole(AriaRole.Gridcell, new LocatorGetByRoleOptions { Name = "Nora Singh", Exact = true });
        var owen = birch.GetByRole(AriaRole.Gridcell, new LocatorGetByRoleOptions { Name = "Owen Reed", Exact = true });
        await miriam.ClickAsync();
        await nora.ClickAsync(new LocatorClickOptions { Modifiers = [KeyboardModifier.ControlOrMeta] });
        await miriam.DragToAsync(owen, new LocatorDragToOptions { Steps = 12 });

        await Expect(cedar.GetByRole(AriaRole.Gridcell)).ToHaveTextAsync(["Eliza Bell", "Independent"]);
        await Expect(birch.GetByRole(AriaRole.Gridcell)).ToHaveTextAsync(["Miriam Cole", "Escort", "Nora Singh", "Escort", "Owen Reed", "Independent"]);

        var returning = birch.GetByRole(AriaRole.Gridcell, new LocatorGetByRoleOptions { Name = "Nora Singh", Exact = true });
        await returning.ClickAsync();
        await returning.DragToAsync(cedar.GetByRole(AriaRole.Gridcell, new LocatorGetByRoleOptions { Name = "Eliza Bell", Exact = true }), new LocatorDragToOptions { Steps = 12 });

        await Expect(cedar.GetByRole(AriaRole.Gridcell)).ToHaveTextAsync(["Nora Singh", "Escort", "Eliza Bell", "Independent"]);
        await Expect(birch.GetByRole(AriaRole.Gridcell)).ToHaveTextAsync(["Miriam Cole", "Escort", "Owen Reed", "Independent"]);
    }

    [Test]
    [FailsFor(Promises.M21_F23.M21_X282_0)]
    public async Task the_staffing_review_counts_the_residents_and_escorts_on_each_wards_current_roster()
    {
        var board = await NewWorld();
        await board.Page.GotoAsync(CarePages.GridWardTransfer);
        var review = board.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Review staffing", Exact = true });
        var cedar = board.Page.GetByRole(AriaRole.Status, new PageGetByRoleOptions { Name = "Cedar staffing", Exact = true });
        var birch = board.Page.GetByRole(AriaRole.Status, new PageGetByRoleOptions { Name = "Birch staffing", Exact = true });
        await review.ClickAsync();
        await Expect(cedar).ToHaveTextAsync("Residents 3 · escorts 2");
        await Expect(birch).ToHaveTextAsync("Residents 1 · escorts 0");

        var eliza = board.Page.GetByRole(AriaRole.Gridcell, new PageGetByRoleOptions { Name = "Eliza Bell", Exact = true });
        var owen = board.Page.GetByRole(AriaRole.Gridcell, new PageGetByRoleOptions { Name = "Owen Reed", Exact = true });
        await eliza.ClickAsync();
        await eliza.DragToAsync(owen, new LocatorDragToOptions { Steps = 12 });
        await review.ClickAsync();

        await Expect(cedar).ToHaveTextAsync("Residents 2 · escorts 2");
        await Expect(birch).ToHaveTextAsync("Residents 2 · escorts 0");
    }
}
