using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.FusionComponents;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenStaffPrepareTheShiftHandoff(string host) : FusionFixture(host)
{
    [Test]
    [FailsFor(Promises.M21_F23.M21_X231_0)]
    public async Task the_handoff_includes_the_two_residents_due_for_review_and_skips_the_current_review()
    {
        var shift = await NewWorld();
        await shift.Page.GotoAsync(CarePages.GridSelection);
        var preview = shift.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Prepare handoff preview" });
        var selectedCells = shift.Page.GetByRole(AriaRole.Row, new PageGetByRoleOptions { Selected = true }).GetByRole(AriaRole.Gridcell);
        await shift.Page.GetByRole(AriaRole.Gridcell, new PageGetByRoleOptions { Name = "Milo Hart" }).ClickAsync();
        await preview.ClickAsync();
        await Expect(shift.Page.Locator("#handoff-preview")).ToHaveTextAsync("Milo Hart");
        await shift.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Select residents due for review" }).ClickAsync();
        await preview.ClickAsync();
        await Expect(shift.Page.Locator("#handoff-preview")).ToHaveTextAsync("Helen Park,June Silva");
        await Expect(selectedCells).ToHaveTextAsync(["Helen Park", "Overdue", "June Silva", "Overdue"]);
    }

    [Test]
    [FailsFor(Promises.M21_F23.M21_X232_0)]
    public async Task the_coordinator_can_remove_and_restore_the_next_individual_follow_up()
    {
        var shift = await NewWorld();
        await shift.Page.GotoAsync(CarePages.GridSelection);
        await shift.Page.GetByRole(AriaRole.Link, new PageGetByRoleOptions { Name = "Individual follow-up" }).ClickAsync();
        var followUp = shift.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Include or remove Helen Park" });
        var preview = shift.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Prepare handoff preview" });
        var selectedCells = shift.Page.GetByRole(AriaRole.Row, new PageGetByRoleOptions { Selected = true }).GetByRole(AriaRole.Gridcell);
        await followUp.ClickAsync();
        await preview.ClickAsync();
        await Expect(shift.Page.Locator("#handoff-preview")).ToHaveTextAsync("Helen Park");
        await Expect(selectedCells).ToHaveTextAsync(["Helen Park", "Overdue"]);
        await followUp.ClickAsync();
        await preview.ClickAsync();
        await Expect(shift.Page.Locator("#handoff-preview")).ToHaveTextAsync("No residents selected");
        await Expect(selectedCells).ToHaveCountAsync(0);
        await followUp.ClickAsync();
        await preview.ClickAsync();
        await Expect(shift.Page.Locator("#handoff-preview")).ToHaveTextAsync("Helen Park");
    }

    [Test]
    [FailsFor(Promises.M21_F23.M21_X41003_0)]
    public async Task overdue_reviews_are_highlighted_until_staff_clear_their_pins()
    {
        var shift = (await NewWorld()).Page;
        await shift.GotoAsync(CarePages.GridSelection);
        var helen = shift.GetByRole(AriaRole.Row).Filter(new() { Has = shift.GetByRole(AriaRole.Gridcell, new() { Name = "Helen Park", Exact = true }) });
        var june = shift.GetByRole(AriaRole.Row).Filter(new() { Has = shift.GetByRole(AriaRole.Gridcell, new() { Name = "June Silva", Exact = true }) });
        var milo = shift.GetByRole(AriaRole.Row).Filter(new() { Has = shift.GetByRole(AriaRole.Gridcell, new() { Name = "Milo Hart", Exact = true }) });
        await shift.GetByRole(AriaRole.Button, new() { Name = "Pin overdue reviews" }).ClickAsync();
        await Expect(helen).ToHaveClassAsync("e-row e-grid-pin-row");
        await Expect(june).ToHaveClassAsync("e-row e-grid-pin-row");
        await Expect(milo).ToHaveClassAsync("e-row e-altrow");
        await shift.GetByRole(AriaRole.Button, new() { Name = "Clear review pins" }).ClickAsync();
        await Expect(helen).ToHaveClassAsync("e-row");
        await Expect(june).ToHaveClassAsync("e-row");
    }
}
