using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.FusionComponents;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenStaffConsultTheWardReferralDirectory(string host) : FusionFixture(host)
{
    [Test]
    [FailsFor(Promises.M21_F20.M21_X1833_0)]
    public async Task the_published_ward_notice_follows_the_selected_order()
    {
        var priority = await NewWorld();
        await priority.Page.GotoAsync(CarePages.WardReferralDirectory);
        var priorityOrderedWardsList = priority.Page.GetByRole(AriaRole.Combobox).Filter(new LocatorFilterOptions { Has = priority.Page.GetByRole(AriaRole.Combobox, new PageGetByRoleOptions { Name = "Ordered wards", Exact = true }) });
        await priority.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Clinical priority", Exact = true }).ClickAsync();
        await priority.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Print call order", Exact = true }).ClickAsync();
        await Expect(priority.Page.Locator("#printed-order")).ToHaveTextAsync("Call the wards in clinical priority order.");
        await priorityOrderedWardsList.ClickAsync();
        await Expect(priority.Page.GetByRole(AriaRole.Listbox).GetByRole(AriaRole.Option)).ToHaveTextAsync(new[] { "Willow", "Cedar", "Maple" });

        var az = await NewWorld();
        await az.Page.GotoAsync(CarePages.WardReferralDirectory);
        var azOrderedWardsList = az.Page.GetByRole(AriaRole.Combobox).Filter(new LocatorFilterOptions { Has = az.Page.GetByRole(AriaRole.Combobox, new PageGetByRoleOptions { Name = "Ordered wards", Exact = true }) });
        await az.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Alphabetical notice", Exact = true }).ClickAsync();
        await az.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Print call order", Exact = true }).ClickAsync();
        await Expect(az.Page.Locator("#printed-order")).ToHaveTextAsync("Work from the first ward name to the last.");
        await azOrderedWardsList.ClickAsync();
        await Expect(az.Page.GetByRole(AriaRole.Listbox).GetByRole(AriaRole.Option)).ToHaveTextAsync(new[] { "Cedar", "Maple", "Willow" });

        var za = await NewWorld();
        await za.Page.GotoAsync(CarePages.WardReferralDirectory);
        var zaOrderedWardsList = za.Page.GetByRole(AriaRole.Combobox).Filter(new LocatorFilterOptions { Has = za.Page.GetByRole(AriaRole.Combobox, new PageGetByRoleOptions { Name = "Ordered wards", Exact = true }) });
        await za.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Reverse notice", Exact = true }).ClickAsync();
        await za.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Print call order", Exact = true }).ClickAsync();
        await Expect(za.Page.Locator("#printed-order")).ToHaveTextAsync("Start at the end of the alphabetical ward register.");
        await zaOrderedWardsList.ClickAsync();
        await Expect(za.Page.GetByRole(AriaRole.Listbox).GetByRole(AriaRole.Option)).ToHaveTextAsync(new[] { "Willow", "Maple", "Cedar" });
    }

    [Test]
    [FailsFor(Promises.M21_F20.M21_X1834_0)]
    public async Task referral_search_offers_the_right_hint_or_a_quick_pick_list()
    {
        var clinical = await NewWorld();
        await clinical.Page.GotoAsync(CarePages.WardReferralDirectory);
        var clinicalReferralSearchList = clinical.Page.GetByRole(AriaRole.Combobox).Filter(new LocatorFilterOptions { Has = clinical.Page.GetByRole(AriaRole.Combobox, new PageGetByRoleOptions { Name = "Referral search policy", Exact = true }) });
        await clinical.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Clinical search", Exact = true }).ClickAsync();
        await clinical.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Read referral instructions", Exact = true }).ClickAsync();
        await Expect(clinical.Page.Locator("#directory-search-guide")).ToHaveTextAsync("Use the clinical directory before calling the placement team.");
        await clinicalReferralSearchList.ClickAsync();
        await Expect(clinical.Page.GetByRole(AriaRole.Dialog).GetByRole(AriaRole.Combobox)).ToBeFocusedAsync();
        await Expect(clinical.Page.GetByRole(AriaRole.Dialog).GetByRole(AriaRole.Combobox)).ToHaveAttributeAsync("placeholder", "Search clinical wards");
        await clinical.Page.GetByRole(AriaRole.Dialog).GetByRole(AriaRole.Combobox).PressSequentiallyAsync("Ced");
        await Expect(clinical.Page.GetByRole(AriaRole.Listbox).GetByRole(AriaRole.Option)).ToHaveTextAsync(new[] { "Cedar" });

        var handover = await NewWorld();
        await handover.Page.GotoAsync(CarePages.WardReferralDirectory);
        var handoverReferralSearchList = handover.Page.GetByRole(AriaRole.Combobox).Filter(new LocatorFilterOptions { Has = handover.Page.GetByRole(AriaRole.Combobox, new PageGetByRoleOptions { Name = "Referral search policy", Exact = true }) });
        await handover.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Handover search", Exact = true }).ClickAsync();
        await handover.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Read referral instructions", Exact = true }).ClickAsync();
        await Expect(handover.Page.Locator("#directory-search-guide")).ToHaveTextAsync("Find the receiving ward before sending the handover.");
        await handoverReferralSearchList.ClickAsync();
        await Expect(handover.Page.GetByRole(AriaRole.Dialog).GetByRole(AriaRole.Combobox)).ToBeFocusedAsync();
        await Expect(handover.Page.GetByRole(AriaRole.Dialog).GetByRole(AriaRole.Combobox)).ToHaveAttributeAsync("placeholder", "Search receiving wards");
        await handover.Page.GetByRole(AriaRole.Dialog).GetByRole(AriaRole.Combobox).PressSequentiallyAsync("Ced");
        await Expect(handover.Page.GetByRole(AriaRole.Listbox).GetByRole(AriaRole.Option)).ToHaveTextAsync(new[] { "Cedar" });

        var quick = await NewWorld();
        await quick.Page.GotoAsync(CarePages.WardReferralDirectory);
        var quickReferralSearchList = quick.Page.GetByRole(AriaRole.Combobox).Filter(new LocatorFilterOptions { Has = quick.Page.GetByRole(AriaRole.Combobox, new PageGetByRoleOptions { Name = "Referral search policy", Exact = true }) });
        await quick.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Quick ward choice", Exact = true }).ClickAsync();
        await quick.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Read referral instructions", Exact = true }).ClickAsync();
        await Expect(quick.Page.Locator("#directory-search-guide")).ToHaveTextAsync("Choose the ward from the current referral list.");
        await quickReferralSearchList.ClickAsync();
        await Expect(quick.Page.GetByRole(AriaRole.Listbox).GetByRole(AriaRole.Option)).ToHaveTextAsync(new[] { "Willow", "Cedar", "Maple", "Oak" });
        await Expect(quick.Page.GetByRole(AriaRole.Dialog).GetByRole(AriaRole.Combobox)).ToBeHiddenAsync();
    }

    [Test]
    [FailsFor(Promises.M21_F20.M21_X1835_0)]
    public async Task a_withdrawn_ward_stays_identifiable_and_an_available_ward_accepts_the_transfer()
    {
        var held = await NewWorld();
        await held.Page.GotoAsync(CarePages.WardReferralDirectory);
        var heldReceivingUnitList = held.Page.GetByRole(AriaRole.Combobox).Filter(new LocatorFilterOptions { Has = held.Page.GetByRole(AriaRole.Combobox, new PageGetByRoleOptions { Name = "Receiving unit", Exact = true }) });
        var heldReceivingUnit = heldReceivingUnitList.GetByRole(AriaRole.Combobox);
        await heldReceivingUnitList.PressAsync("End");
        await Expect(heldReceivingUnit).ToHaveValueAsync("Oak");
        await heldReceivingUnitList.PressAsync("Home");
        await Expect(heldReceivingUnit).ToHaveValueAsync("Willow");
        await held.Page.GetByRole(AriaRole.Checkbox, new PageGetByRoleOptions { Name = "Withdraw the highlighted ward", Exact = true }).CheckAsync();
        await heldReceivingUnitList.PressAsync("c");
        await Expect(held.Page.Locator("#receiving-desk")).ToHaveTextAsync("Cedar withdrawn from this round.");
        await heldReceivingUnitList.ClickAsync();
        await Expect(held.Page.GetByRole(AriaRole.Dialog).GetByRole(AriaRole.Combobox)).ToBeFocusedAsync();
        await Expect(held.Page.GetByRole(AriaRole.Listbox).GetByRole(AriaRole.Option, new LocatorGetByRoleOptions { Disabled = true })).ToHaveTextAsync(new[] { "Cedar" });
        await Expect(heldReceivingUnit).ToHaveValueAsync("");
        await held.Page.GetByRole(AriaRole.Option, new PageGetByRoleOptions { Name = "Maple", Exact = true }).ClickAsync();
        await Expect(held.Page.Locator("#receiving-desk")).ToHaveTextAsync("Maple admissions desk.");
        await Expect(heldReceivingUnit).ToHaveValueAsync("Maple");

        var released = await NewWorld();
        await released.Page.GotoAsync(CarePages.WardReferralDirectory);
        var releasedReceivingUnitList = released.Page.GetByRole(AriaRole.Combobox).Filter(new LocatorFilterOptions { Has = released.Page.GetByRole(AriaRole.Combobox, new PageGetByRoleOptions { Name = "Receiving unit", Exact = true }) });
        var releasedReceivingUnit = releasedReceivingUnitList.GetByRole(AriaRole.Combobox);
        await releasedReceivingUnitList.PressAsync("c");
        await Expect(releasedReceivingUnit).ToHaveValueAsync("Cedar");
        await Expect(released.Page.Locator("#receiving-desk")).ToHaveTextAsync("Call the Cedar charge nurse.");
    }

    [Test]
    [FailsFor(Promises.M21_F20.M21_X1836_0)]
    public async Task the_available_and_closed_service_directories_show_their_real_template_instructions()
    {
        var urgent = await NewWorld();
        await urgent.Page.GotoAsync(CarePages.WardReferralDirectory);
        var urgentChoicesList = urgent.Page.GetByRole(AriaRole.Combobox).Filter(new LocatorFilterOptions { Has = urgent.Page.GetByRole(AriaRole.Combobox, new PageGetByRoleOptions { Name = "Directory choices", Exact = true }) });
        await urgent.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Urgent directory", Exact = true }).ClickAsync();
        await urgentChoicesList.ClickAsync();
        await Expect(urgent.Page.GetByText("Urgent transfer wards", new PageGetByTextOptions { Exact = true })).ToBeVisibleAsync();
        await Expect(urgent.Page.GetByText("Clear the receiving bed before transfer.", new PageGetByTextOptions { Exact = true })).ToBeVisibleAsync();
        await Expect(urgent.Page.GetByText("Secure care contacts", new PageGetByTextOptions { Exact = true })).ToBeVisibleAsync();
        await Expect(urgent.Page.GetByText("Recovery contacts", new PageGetByTextOptions { Exact = true })).ToBeVisibleAsync();

        var routine = await NewWorld();
        await routine.Page.GotoAsync(CarePages.WardReferralDirectory);
        var routineChoicesList = routine.Page.GetByRole(AriaRole.Combobox).Filter(new LocatorFilterOptions { Has = routine.Page.GetByRole(AriaRole.Combobox, new PageGetByRoleOptions { Name = "Directory choices", Exact = true }) });
        await routine.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Routine directory", Exact = true }).ClickAsync();
        await routineChoicesList.ClickAsync();
        await Expect(routine.Page.GetByText("Routine placements", new PageGetByTextOptions { Exact = true })).ToBeVisibleAsync();
        await Expect(routine.Page.GetByText("Confirm the handover time.", new PageGetByTextOptions { Exact = true })).ToBeVisibleAsync();
        await Expect(routine.Page.GetByText("Memory care wards", new PageGetByTextOptions { Exact = true })).ToBeVisibleAsync();
        await Expect(routine.Page.GetByText("Recovery wards", new PageGetByTextOptions { Exact = true })).ToBeVisibleAsync();

        var closed = await NewWorld();
        await closed.Page.GotoAsync(CarePages.WardReferralDirectory);
        var closedChoicesList = closed.Page.GetByRole(AriaRole.Combobox).Filter(new LocatorFilterOptions { Has = closed.Page.GetByRole(AriaRole.Combobox, new PageGetByRoleOptions { Name = "Directory choices", Exact = true }) });
        await closed.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Close service directory", Exact = true }).ClickAsync();
        await closedChoicesList.ClickAsync();
        await Expect(closed.Page.GetByText("Telephone the night placement desk.", new PageGetByTextOptions { Exact = true })).ToBeVisibleAsync();
    }

    [Test]
    [FailsFor(Promises.M21_F20.M21_X1837_0)]
    public async Task the_empty_directory_gives_the_vacancy_notice_in_the_working_language()
    {
        var french = await NewWorld();
        await french.Page.GotoAsync(CarePages.WardReferralDirectory);
        var frenchReferralsList = french.Page.GetByRole(AriaRole.Combobox).Filter(new LocatorFilterOptions { Has = french.Page.GetByRole(AriaRole.Combobox, new PageGetByRoleOptions { Name = "Available referrals", Exact = true }) });
        await french.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "French notices", Exact = true }).ClickAsync();
        await french.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Print vacancy instructions", Exact = true }).ClickAsync();
        await Expect(french.Page.Locator("#printed-vacancy")).ToHaveTextAsync("Contactez le bureau des admissions.");
        await frenchReferralsList.ClickAsync();
        await Expect(french.Page.GetByText("Aucune place disponible.", new PageGetByTextOptions { Exact = true })).ToBeVisibleAsync();

        var english = await NewWorld();
        await english.Page.GotoAsync(CarePages.WardReferralDirectory);
        var englishReferralsList = english.Page.GetByRole(AriaRole.Combobox).Filter(new LocatorFilterOptions { Has = english.Page.GetByRole(AriaRole.Combobox, new PageGetByRoleOptions { Name = "Available referrals", Exact = true }) });
        await english.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "English notices", Exact = true }).ClickAsync();
        await english.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Print vacancy instructions", Exact = true }).ClickAsync();
        await Expect(english.Page.Locator("#printed-vacancy")).ToHaveTextAsync("Contact the admissions office.");
        await englishReferralsList.ClickAsync();
        await Expect(english.Page.GetByText("No ward vacancies.", new PageGetByTextOptions { Exact = true })).ToBeVisibleAsync();
    }

    [Test]
    [FailsFor(Promises.M21_F20.M21_X1838_0)]
    public async Task the_ward_itinerary_uses_its_configured_query_and_exact_page_boundaries()
    {
        var first = await NewWorld();
        await first.Page.GotoAsync(CarePages.WardReferralDirectory);
        var firstShortlistList = first.Page.GetByRole(AriaRole.Combobox).Filter(new LocatorFilterOptions { Has = first.Page.GetByRole(AriaRole.Combobox, new PageGetByRoleOptions { Name = "Shortlist wards", Exact = true }) });
        await firstShortlistList.ClickAsync();
        await Expect(first.Page.GetByRole(AriaRole.Dialog).GetByRole(AriaRole.Combobox)).ToBeFocusedAsync();
        await first.Page.GetByRole(AriaRole.Dialog).GetByRole(AriaRole.Combobox).PressSequentiallyAsync("f");
        await Expect(first.Page.GetByRole(AriaRole.Listbox).GetByRole(AriaRole.Option)).ToHaveTextAsync(new[] { "Willow" });

        await first.Page.GetByRole(AriaRole.Dialog).GetByRole(AriaRole.Combobox).FillAsync("");
        await first.Page.GetByRole(AriaRole.Dialog).GetByRole(AriaRole.Combobox).PressSequentiallyAsync("r");
        await Expect(first.Page.GetByRole(AriaRole.Listbox).GetByRole(AriaRole.Option)).ToHaveTextAsync(new[] { "Cedar", "Maple", "Oak" });

        var remaining = await NewWorld();
        await remaining.Page.GotoAsync(CarePages.WardReferralDirectory);
        var remainingShortlistList = remaining.Page.GetByRole(AriaRole.Combobox).Filter(new LocatorFilterOptions { Has = remaining.Page.GetByRole(AriaRole.Combobox, new PageGetByRoleOptions { Name = "Shortlist wards", Exact = true }) });
        await remainingShortlistList.ClickAsync();
        await Expect(remaining.Page.GetByRole(AriaRole.Dialog).GetByRole(AriaRole.Combobox)).ToBeFocusedAsync();
        await remaining.Page.GetByRole(AriaRole.Dialog).GetByRole(AriaRole.Combobox).PressSequentiallyAsync("r");
        await Expect(remaining.Page.GetByRole(AriaRole.Listbox).GetByRole(AriaRole.Option)).ToHaveTextAsync(new[] { "Cedar", "Maple", "Oak" });

        var middle = await NewWorld();
        await middle.Page.GotoAsync(CarePages.WardReferralDirectory);
        var middleShortlistList = middle.Page.GetByRole(AriaRole.Combobox).Filter(new LocatorFilterOptions { Has = middle.Page.GetByRole(AriaRole.Combobox, new PageGetByRoleOptions { Name = "Shortlist wards", Exact = true }) });
        await middleShortlistList.ClickAsync();
        await Expect(middle.Page.GetByRole(AriaRole.Dialog).GetByRole(AriaRole.Combobox)).ToBeFocusedAsync();
        await middle.Page.GetByRole(AriaRole.Dialog).GetByRole(AriaRole.Combobox).PressSequentiallyAsync("m");
        await Expect(middle.Page.GetByRole(AriaRole.Listbox).GetByRole(AriaRole.Option)).ToHaveTextAsync(new[] { "Cedar", "Maple" });

        var second = await NewWorld();
        await second.Page.GotoAsync(CarePages.WardReferralDirectory);
        var secondShortlistList = second.Page.GetByRole(AriaRole.Combobox).Filter(new LocatorFilterOptions { Has = second.Page.GetByRole(AriaRole.Combobox, new PageGetByRoleOptions { Name = "Shortlist wards", Exact = true }) });
        await secondShortlistList.ClickAsync();
        await Expect(second.Page.GetByRole(AriaRole.Dialog).GetByRole(AriaRole.Combobox)).ToBeFocusedAsync();
        await second.Page.GetByRole(AriaRole.Dialog).GetByRole(AriaRole.Combobox).PressSequentiallyAsync("p");
        await Expect(second.Page.GetByRole(AriaRole.Listbox).GetByRole(AriaRole.Option)).ToHaveTextAsync(new[] { "Maple", "Oak" });

        var whole = await NewWorld();
        await whole.Page.GotoAsync(CarePages.WardReferralDirectory);
        var wholeEveryWardList = whole.Page.GetByRole(AriaRole.Combobox).Filter(new LocatorFilterOptions { Has = whole.Page.GetByRole(AriaRole.Combobox, new PageGetByRoleOptions { Name = "Every ward", Exact = true }) });
        await wholeEveryWardList.ClickAsync();
        await Expect(whole.Page.GetByRole(AriaRole.Dialog).GetByRole(AriaRole.Combobox)).ToBeFocusedAsync();
        await whole.Page.GetByRole(AriaRole.Dialog).GetByRole(AriaRole.Combobox).PressSequentiallyAsync("f");
        await Expect(whole.Page.GetByRole(AriaRole.Listbox).GetByRole(AriaRole.Option)).ToHaveTextAsync(new[] { "Willow", "Cedar", "Maple", "Oak" });
    }

    [Test]
    [FailsFor(Promises.M21_F20.M21_X1839_0)]
    public async Task an_empty_or_focused_transfer_field_carries_its_chosen_caption()
    {
        var always = await NewWorld();
        await always.Page.GotoAsync(CarePages.WardReferralDirectory);
        await always.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Always label destination", Exact = true }).ClickAsync();
        await Expect(always.Page.GetByText("Receiving ward", new PageGetByTextOptions { Exact = true })).ToBeVisibleAsync();

        var automatic = await NewWorld();
        await automatic.Page.GotoAsync(CarePages.WardReferralDirectory);
        await automatic.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Float destination label", Exact = true }).ClickAsync();
        await Expect(automatic.Page.GetByText("Receiving ward", new PageGetByTextOptions { Exact = true })).ToHaveClassAsync("e-float-text e-label-bottom");
        await automatic.Page.GetByRole(AriaRole.Combobox).Filter(new LocatorFilterOptions { Has = automatic.Page.GetByRole(AriaRole.Combobox, new PageGetByRoleOptions { Name = "Receiving ward", Exact = true }) }).PressAsync("End");
        await Expect(automatic.Page.GetByText("Receiving ward", new PageGetByTextOptions { Exact = true })).ToHaveClassAsync("e-float-text e-label-top");

        var simple = await NewWorld();
        await simple.Page.GotoAsync(CarePages.WardReferralDirectory);
        var simpleDestinationList = simple.Page.GetByRole(AriaRole.Combobox).Filter(new LocatorFilterOptions { Has = simple.Page.GetByRole(AriaRole.Combobox, new PageGetByRoleOptions { Name = "Placement destination", Exact = true }) });
        var simpleDestination = simpleDestinationList.GetByRole(AriaRole.Combobox);
        await simple.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Use a simple field", Exact = true }).ClickAsync();
        await Expect(simpleDestination).ToHaveAttributeAsync("placeholder", "Receiving ward");
        await simpleDestinationList.PressAsync("End");
        await Expect(simpleDestination).ToHaveValueAsync("Oak");
    }
}
