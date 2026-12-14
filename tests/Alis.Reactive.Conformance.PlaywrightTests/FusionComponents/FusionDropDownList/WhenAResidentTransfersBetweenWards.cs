using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.FusionComponents;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenAResidentTransfersBetweenWards(string host) : FusionFixture(host)
{
    [Test]
    [FailsFor(Promises.M21_F20.M21_X1800_0)]
    public async Task the_transfer_retains_the_previous_ward_when_the_destination_is_cleared()
    {
        var desk = await NewWorld();
        await desk.Page.GotoAsync(CarePages.WardTransferDesk);
        var destination = desk.Page.GetByRole(AriaRole.Combobox).Filter(new LocatorFilterOptions { Has = desk.Page.GetByLabel("Destination", new PageGetByLabelOptions { Exact = true }) });
        await destination.PressAsync("End");
        await Expect(desk.Page.Locator("#arrival-instruction")).ToHaveTextAsync("Report to the Cedar admission desk.");
        await Expect(desk.Page.Locator("#previous-ward")).ToHaveTextAsync("None");
        await destination.PressAsync("Home");
        await Expect(desk.Page.Locator("#arrival-instruction")).ToHaveTextAsync("Report to the Maple charge nurse.");
        await Expect(desk.Page.Locator("#previous-ward")).ToHaveTextAsync("Cedar");
        await desk.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Remove destination", Exact = true }).ClickAsync();
        await Expect(desk.Page.Locator("#arrival-instruction")).ToHaveTextAsync("Choose a destination.");
        await Expect(desk.Page.Locator("#previous-ward")).ToHaveTextAsync("Maple");
    }

    [Test]
    [FailsFor(Promises.M21_F20.M21_X1801_0)]
    public async Task the_transfer_route_assigns_the_right_team_and_saves_the_route()
    {
        var desk = await NewWorld();
        await desk.Page.GotoAsync(CarePages.WardTransferDesk);
        var route = desk.Page.GetByRole(AriaRole.Combobox).Filter(new LocatorFilterOptions { Has = desk.Page.GetByLabel("Travel route", new PageGetByLabelOptions { Exact = true }) });
        await route.PressAsync("Home");
        await Expect(desk.Page.Locator("#route-action")).ToHaveTextAsync("Send the lift team.");
        await desk.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Save handover", Exact = true }).ClickAsync();
        await Expect(desk.Page.Locator("#handover-receipt")).ToHaveTextAsync("Lift team / Notice pending / Escort pending");
        await route.PressAsync("End");
        await Expect(desk.Page.Locator("#route-action")).ToHaveTextAsync("Arrange the outdoor escort.");
        await desk.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Save handover", Exact = true }).ClickAsync();
        await Expect(desk.Page.Locator("#handover-receipt")).ToHaveTextAsync("Outdoor escort / Notice pending / Escort pending");
    }

    [Test]
    [FailsFor(Promises.M21_F20.M21_X1802_0)]
    public async Task zero_minutes_and_thirty_minutes_have_distinct_transfer_instructions()
    {
        var desk = await NewWorld();
        await desk.Page.GotoAsync(CarePages.WardTransferDesk);
        var notice = desk.Page.GetByRole(AriaRole.Combobox).Filter(new LocatorFilterOptions { Has = desk.Page.GetByLabel("Minutes of notice", new PageGetByLabelOptions { Exact = true }) });
        await notice.PressAsync("Home");
        await Expect(desk.Page.Locator("#notice-action")).ToHaveTextAsync("Meet the resident now.");
        await desk.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Save handover", Exact = true }).ClickAsync();
        await Expect(desk.Page.Locator("#handover-receipt")).ToHaveTextAsync("Route pending / 0 minutes / Escort pending");
        await notice.PressAsync("End");
        await Expect(desk.Page.Locator("#notice-action")).ToHaveTextAsync("Prepare the room in thirty minutes.");
        await desk.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Save handover", Exact = true }).ClickAsync();
        await Expect(desk.Page.Locator("#handover-receipt")).ToHaveTextAsync("Route pending / 30 minutes / Escort pending");
    }

    [Test]
    [FailsFor(Promises.M21_F20.M21_X1803_0)]
    public async Task both_escort_answers_reach_the_handover_receipt()
    {
        var desk = await NewWorld();
        await desk.Page.GotoAsync(CarePages.WardTransferDesk);
        var escort = desk.Page.GetByRole(AriaRole.Combobox).Filter(new LocatorFilterOptions { Has = desk.Page.GetByLabel("Escort required", new PageGetByLabelOptions { Exact = true }) });
        await escort.PressAsync("Home");
        await Expect(desk.Page.Locator("#escort-action")).ToHaveTextAsync("Keep the escort team available.");
        await desk.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Save handover", Exact = true }).ClickAsync();
        await Expect(desk.Page.Locator("#handover-receipt")).ToHaveTextAsync("Route pending / Notice pending / Independent travel");
        await escort.PressAsync("End");
        await Expect(desk.Page.Locator("#escort-action")).ToHaveTextAsync("Reserve the bedside escort.");
        await desk.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Save handover", Exact = true }).ClickAsync();
        await Expect(desk.Page.Locator("#handover-receipt")).ToHaveTextAsync("Route pending / Notice pending / Escort reserved");
    }

    [Test]
    [FailsFor(Promises.M21_F20.M21_X1804_0)]
    public async Task the_chosen_receiving_team_supplies_its_own_handover_contact()
    {
        var desk = await NewWorld();
        await desk.Page.GotoAsync(CarePages.WardTransferDesk);
        var team = desk.Page.GetByRole(AriaRole.Combobox).Filter(new LocatorFilterOptions { Has = desk.Page.GetByLabel("Receiving team", new PageGetByLabelOptions { Exact = true }) });
        await team.PressAsync("Home");
        await Expect(desk.Page.Locator("#receiving-team")).ToHaveTextAsync("Night lead at extension 214.");
        await team.PressAsync("End");
        await Expect(desk.Page.Locator("#receiving-team")).ToHaveTextAsync("Day lead at extension 319.");
    }

    [Test]
    [FailsFor(Promises.M21_F20.M21_X1805_0)]
    public async Task incoming_referrals_reach_the_correct_ward_or_return_to_placement_review()
    {
        var desk = await NewWorld();
        await desk.Page.GotoAsync(CarePages.WardTransferDesk);
        await desk.Page.GetByRole(AriaRole.Combobox).Filter(new LocatorFilterOptions { Has = desk.Page.GetByLabel("Destination", new PageGetByLabelOptions { Exact = true }) }).PressAsync("Home");
        await desk.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Check referral M1", Exact = true }).ClickAsync();
        await Expect(desk.Page.Locator("#referral-contact")).ToHaveTextAsync("Report to the Maple charge nurse.");
        await desk.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Remove destination", Exact = true }).ClickAsync();
        await desk.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Check referral C2", Exact = true }).ClickAsync();
        await Expect(desk.Page.Locator("#referral-contact")).ToHaveTextAsync("Report to the Cedar admission desk.");
        await desk.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Check referral R9", Exact = true }).ClickAsync();
        await Expect(desk.Page.Locator("#referral-contact")).ToHaveTextAsync("Return this referral to placement review.");
    }

    [Test]
    [FailsFor(Promises.M21_F20.M21_X1806_0)]
    public async Task released_wards_enter_the_round_at_the_requested_position()
    {
        var release = await NewWorld();
        await release.Page.GotoAsync(CarePages.WardTransferDesk);
        await release.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Release both wards", Exact = true }).ClickAsync();
        await release.Page.GetByRole(AriaRole.Combobox).Filter(new LocatorFilterOptions { Has = release.Page.GetByLabel("Overflow ward", new PageGetByLabelOptions { Exact = true }) }).ClickAsync();
        await Expect(release.Page.GetByRole(AriaRole.Listbox).GetByRole(AriaRole.Option)).ToHaveTextAsync(new[] { "Maple", "Cedar", "Oak", "Willow" });

        var priority = await NewWorld();
        await priority.Page.GotoAsync(CarePages.WardTransferDesk);
        await priority.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Prioritize both wards", Exact = true }).ClickAsync();
        await priority.Page.GetByRole(AriaRole.Combobox).Filter(new LocatorFilterOptions { Has = priority.Page.GetByLabel("Overflow ward", new PageGetByLabelOptions { Exact = true }) }).ClickAsync();
        await Expect(priority.Page.GetByRole(AriaRole.Listbox).GetByRole(AriaRole.Option)).ToHaveTextAsync(new[] { "Maple", "Oak", "Willow", "Cedar" });

        var single = await NewWorld();
        await single.Page.GotoAsync(CarePages.WardTransferDesk);
        await single.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Release Oak", Exact = true }).ClickAsync();
        await single.Page.GetByRole(AriaRole.Combobox).Filter(new LocatorFilterOptions { Has = single.Page.GetByLabel("Overflow ward", new PageGetByLabelOptions { Exact = true }) }).ClickAsync();
        await Expect(single.Page.GetByRole(AriaRole.Listbox).GetByRole(AriaRole.Option)).ToHaveTextAsync(new[] { "Maple", "Cedar", "Oak" });

        var singlePriority = await NewWorld();
        await singlePriority.Page.GotoAsync(CarePages.WardTransferDesk);
        await singlePriority.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Prioritize Oak", Exact = true }).ClickAsync();
        await singlePriority.Page.GetByRole(AriaRole.Combobox).Filter(new LocatorFilterOptions { Has = singlePriority.Page.GetByLabel("Overflow ward", new PageGetByLabelOptions { Exact = true }) }).ClickAsync();
        await Expect(singlePriority.Page.GetByRole(AriaRole.Listbox).GetByRole(AriaRole.Option)).ToHaveTextAsync(new[] { "Maple", "Oak", "Cedar" });
    }

    [Test]
    [FailsFor(Promises.M21_F20.M21_X1807_0)]
    public async Task ward_directory_searches_offer_only_the_requested_service()
    {
        var secure = await NewWorld();
        await secure.Page.GotoAsync(CarePages.WardTransferDesk);
        await secure.Page.GetByRole(AriaRole.Combobox).Filter(new LocatorFilterOptions { Has = secure.Page.GetByLabel("Search the ward directory", new PageGetByLabelOptions { Exact = true }) }).ClickAsync();
        var secureSearch = secure.Page.GetByRole(AriaRole.Combobox, new PageGetByRoleOptions { Name = "Search by service", Exact = true });
        await Expect(secureSearch).ToBeFocusedAsync();
        await secureSearch.PressSequentiallyAsync("s");
        await Expect(secure.Page.GetByRole(AriaRole.Listbox).GetByRole(AriaRole.Option)).ToHaveTextAsync(new[] { "Oak", "Willow" });

        var assisted = await NewWorld();
        await assisted.Page.GotoAsync(CarePages.WardTransferDesk);
        await assisted.Page.GetByRole(AriaRole.Combobox).Filter(new LocatorFilterOptions { Has = assisted.Page.GetByLabel("Search the ward directory", new PageGetByLabelOptions { Exact = true }) }).ClickAsync();
        var assistedSearch = assisted.Page.GetByRole(AriaRole.Combobox, new PageGetByRoleOptions { Name = "Search by service", Exact = true });
        await Expect(assistedSearch).ToBeFocusedAsync();
        await assistedSearch.PressSequentiallyAsync("a");
        await Expect(assisted.Page.GetByRole(AriaRole.Listbox).GetByRole(AriaRole.Option)).ToHaveTextAsync(new[] { "Cedar" });

        var unmatched = await NewWorld();
        await unmatched.Page.GotoAsync(CarePages.WardTransferDesk);
        await unmatched.Page.GetByRole(AriaRole.Combobox).Filter(new LocatorFilterOptions { Has = unmatched.Page.GetByLabel("Search the ward directory", new PageGetByLabelOptions { Exact = true }) }).ClickAsync();
        var unmatchedSearch = unmatched.Page.GetByRole(AriaRole.Combobox, new PageGetByRoleOptions { Name = "Search by service", Exact = true });
        await Expect(unmatchedSearch).ToBeFocusedAsync();
        await unmatchedSearch.PressSequentiallyAsync("x");
        await Expect(unmatched.Page.GetByText("No wards provide this service.", new PageGetByTextOptions { Exact = true })).ToBeVisibleAsync();
    }

    [Test]
    [FailsFor(Promises.M21_F20.M21_X1808_0)]
    public async Task an_isolation_hold_keeps_the_existing_bed_assignment()
    {
        var desk = await NewWorld();
        await desk.Page.GotoAsync(CarePages.WardTransferDesk);
        var bed = desk.Page.GetByLabel("Bed assignment", new PageGetByLabelOptions { Exact = true });
        var beds = desk.Page.GetByRole(AriaRole.Combobox).Filter(new LocatorFilterOptions { Has = bed });
        await beds.PressAsync("c");
        await Expect(desk.Page.Locator("#bed-review")).ToHaveTextAsync("A nurse must release the isolation hold.");
        await Expect(bed).ToHaveValueAsync("Maple");
        await beds.PressAsync("End");
        await Expect(desk.Page.Locator("#bed-review")).ToHaveTextAsync("Willow is ready for transfer.");
        await Expect(bed).ToHaveValueAsync("Willow");
    }

    [Test]
    [FailsFor(Promises.M21_F20.M21_X1809_0)]
    public async Task placement_review_observes_the_opening_hold_and_confirmation()
    {
        var held = await NewWorld();
        await held.Page.GotoAsync(CarePages.WardTransferDesk);
        await held.Page.GetByRole(AriaRole.Checkbox, new PageGetByRoleOptions { Name = "Hold placement review", Exact = true }).CheckAsync();
        await held.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Review placement choices", Exact = true }).ClickAsync();
        await Expect(held.Page.Locator("#confirmation-instruction")).ToHaveTextAsync("A nurse must release the placement hold.");
        await Expect(held.Page.GetByRole(AriaRole.Listbox)).ToBeHiddenAsync();

        var desk = await NewWorld();
        await desk.Page.GotoAsync(CarePages.WardTransferDesk);
        await desk.Page.GetByRole(AriaRole.Checkbox, new PageGetByRoleOptions { Name = "Keep choices for confirmation", Exact = true }).CheckAsync();
        await desk.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Review placement choices", Exact = true }).ClickAsync();
        await Expect(desk.Page.GetByRole(AriaRole.Listbox).GetByRole(AriaRole.Option)).ToHaveTextAsync(new[] { "Maple", "Cedar" });
        await Expect(desk.Page.GetByRole(AriaRole.Combobox, new PageGetByRoleOptions { Name = "Find a destination", Exact = true })).ToBeFocusedAsync();
        await desk.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Return to transfer form", Exact = true }).ClickAsync();
        await Expect(desk.Page.Locator("#confirmation-instruction")).ToHaveTextAsync("Confirm a destination before closing.");
        await Expect(desk.Page.GetByRole(AriaRole.Listbox).GetByRole(AriaRole.Option)).ToHaveTextAsync(new[] { "Maple", "Cedar" });
        var directory = desk.Page.GetByLabel("Search the ward directory", new PageGetByLabelOptions { Exact = true });
        await desk.Page.GetByRole(AriaRole.Combobox).Filter(new LocatorFilterOptions { Has = directory }).ClickAsync();
        var directorySearch = desk.Page.GetByRole(AriaRole.Combobox, new PageGetByRoleOptions { Name = "Search by service", Exact = true });
        await Expect(directorySearch).ToBeFocusedAsync();
        await directorySearch.PressSequentiallyAsync("a");
        var directoryList = desk.Page.GetByRole(AriaRole.Dialog).Filter(new LocatorFilterOptions { Has = directorySearch });
        await Expect(directoryList.GetByRole(AriaRole.Option)).ToHaveTextAsync(new[] { "Cedar" });
        await directoryList.GetByRole(AriaRole.Option, new LocatorGetByRoleOptions { Name = "Cedar", Exact = true }).ClickAsync();
        await Expect(directory).ToHaveValueAsync("Cedar");
        await Expect(desk.Page.GetByRole(AriaRole.Listbox).GetByRole(AriaRole.Option)).ToHaveTextAsync(new[] { "Maple", "Cedar" });
        await desk.Page.GetByRole(AriaRole.Listbox).GetByRole(AriaRole.Option, new LocatorGetByRoleOptions { Name = "Cedar", Exact = true }).ClickAsync();
        await Expect(desk.Page.GetByLabel("Confirm destination", new PageGetByLabelOptions { Exact = true })).ToHaveValueAsync("Cedar");

        var finished = await NewWorld();
        await finished.Page.GotoAsync(CarePages.WardTransferDesk);
        await finished.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Review placement choices", Exact = true }).ClickAsync();
        await Expect(finished.Page.GetByRole(AriaRole.Listbox).GetByRole(AriaRole.Option)).ToHaveTextAsync(new[] { "Maple", "Cedar" });
        await Expect(finished.Page.GetByRole(AriaRole.Combobox, new PageGetByRoleOptions { Name = "Find a destination", Exact = true })).ToBeFocusedAsync();
        await finished.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Return to transfer form", Exact = true }).ClickAsync();
        await Expect(finished.Page.Locator("#confirmation-instruction")).ToHaveTextAsync("Placement review closed.");
        await Expect(finished.Page.GetByRole(AriaRole.Listbox)).ToBeHiddenAsync();
    }
}
