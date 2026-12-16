using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.FusionComponents;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenWardAvailabilityIsPublished(string host) : FusionFixture(host)
{
    [Test]
    [FailsFor(Promises.M21_F20.M21_X1824_0)]
    public async Task the_ward_lookup_shows_loading_until_the_on_call_reply_or_refusal()
    {
        var published = await NewWorld();
        await published.Page.GotoAsync(CarePages.WardAvailabilityBulletin);
        var publishedOnCallList = published.Page.GetByRole(AriaRole.Combobox).Filter(new LocatorFilterOptions { Has = published.Page.GetByRole(AriaRole.Combobox, new PageGetByRoleOptions { Name = "On-call ward", Exact = true }) });
        var next = await published.Arm(LanesGate.Respond, CareEndpoints.WardAvailability);
        await published.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Check on-call wards", Exact = true }).ClickAsync();
        var waiting = await next.Held();
        await Expect(published.Page.GetByRole(AriaRole.Group, new PageGetByRoleOptions { Name = "On-call availability", Exact = true }).GetByRole(AriaRole.Img)).ToBeVisibleAsync();
        await waiting.Release();
        await Expect(published.Page.Locator("#on-call-status")).ToHaveTextAsync("On-call wards updated.");
        await Expect(published.Page.GetByRole(AriaRole.Group, new PageGetByRoleOptions { Name = "On-call availability", Exact = true }).GetByRole(AriaRole.Img)).ToBeHiddenAsync();
        await publishedOnCallList.ClickAsync();
        await Expect(published.Page.GetByRole(AriaRole.Listbox).GetByRole(AriaRole.Option)).ToHaveTextAsync(new[] { "Oak", "Willow", "Hazel" });

        var refused = await NewWorld();
        await refused.Seed(Seed.TheEndpointAnswers(CareEndpoints.WardAvailability, 500));
        await refused.Page.GotoAsync(CarePages.WardAvailabilityBulletin);
        var refusedOnCallList = refused.Page.GetByRole(AriaRole.Combobox).Filter(new LocatorFilterOptions { Has = refused.Page.GetByRole(AriaRole.Combobox, new PageGetByRoleOptions { Name = "On-call ward", Exact = true }) });
        var unavailable = await refused.Arm(LanesGate.Respond, CareEndpoints.WardAvailability);
        await refused.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Check on-call wards", Exact = true }).ClickAsync();
        var held = await unavailable.Held();
        await Expect(refused.Page.GetByRole(AriaRole.Group, new PageGetByRoleOptions { Name = "On-call availability", Exact = true }).GetByRole(AriaRole.Img)).ToBeVisibleAsync();
        await held.Release();
        await Expect(refused.Page.Locator("#on-call-status")).ToHaveTextAsync("The on-call directory is unavailable.");
        await Expect(refused.Page.GetByRole(AriaRole.Group, new PageGetByRoleOptions { Name = "On-call availability", Exact = true }).GetByRole(AriaRole.Img)).ToBeHiddenAsync();
        await refusedOnCallList.ClickAsync();
        await Expect(refused.Page.GetByRole(AriaRole.Listbox).GetByRole(AriaRole.Option)).ToHaveTextAsync(new[] { "Maple", "Cedar" });
    }

    [Test]
    [FailsFor(Promises.M21_F20.M21_X1825_0)]
    public async Task the_published_bulletin_changes_only_after_both_directory_checks()
    {
        var released = await NewWorld();
        await released.Page.GotoAsync(CarePages.WardAvailabilityBulletin);
        var releasedPublishedList = released.Page.GetByRole(AriaRole.Combobox).Filter(new LocatorFilterOptions { Has = released.Page.GetByRole(AriaRole.Combobox, new PageGetByRoleOptions { Name = "Published wards", Exact = true }) });
        await releasedPublishedList.ClickAsync();
        await Expect(released.Page.GetByRole(AriaRole.Listbox).GetByRole(AriaRole.Option)).ToHaveTextAsync(new[] { "Maple", "Cedar" });
        await releasedPublishedList.PressAsync("Alt+ArrowUp");
        await Expect(released.Page.GetByRole(AriaRole.Listbox)).ToBeHiddenAsync();
        await released.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Publish on-call bulletin", Exact = true }).ClickAsync();
        await Expect(released.Page.Locator("#bulletin-status")).ToHaveTextAsync("Three wards are on call.");
        await releasedPublishedList.ClickAsync();
        await Expect(released.Page.GetByRole(AriaRole.Listbox).GetByRole(AriaRole.Option)).ToHaveTextAsync(new[] { "Oak", "Willow", "Hazel" });

        var withheld = await NewWorld();
        await withheld.Page.GotoAsync(CarePages.WardAvailabilityBulletin);
        var withheldPublishedList = withheld.Page.GetByRole(AriaRole.Combobox).Filter(new LocatorFilterOptions { Has = withheld.Page.GetByRole(AriaRole.Combobox, new PageGetByRoleOptions { Name = "Published wards", Exact = true }) });
        await withheldPublishedList.ClickAsync();
        await Expect(withheld.Page.GetByRole(AriaRole.Listbox).GetByRole(AriaRole.Option)).ToHaveTextAsync(new[] { "Maple", "Cedar" });
        await withheldPublishedList.PressAsync("Alt+ArrowUp");
        await Expect(withheld.Page.GetByRole(AriaRole.Listbox)).ToBeHiddenAsync();
        await withheld.Page.GetByRole(AriaRole.Checkbox, new PageGetByRoleOptions { Name = "Withhold publication", Exact = true }).CheckAsync();
        await withheld.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Publish on-call bulletin", Exact = true }).ClickAsync();
        await Expect(withheld.Page.Locator("#bulletin-status")).ToHaveTextAsync("Publication withheld.");
        await withheldPublishedList.ClickAsync();
        await Expect(withheld.Page.GetByRole(AriaRole.Listbox).GetByRole(AriaRole.Option)).ToHaveTextAsync(new[] { "Maple", "Cedar" });

        var pending = await NewWorld();
        await pending.Page.GotoAsync(CarePages.WardAvailabilityBulletin);
        var pendingPublishedList = pending.Page.GetByRole(AriaRole.Combobox).Filter(new LocatorFilterOptions { Has = pending.Page.GetByRole(AriaRole.Combobox, new PageGetByRoleOptions { Name = "Published wards", Exact = true }) });
        await pendingPublishedList.ClickAsync();
        await Expect(pending.Page.GetByRole(AriaRole.Listbox).GetByRole(AriaRole.Option)).ToHaveTextAsync(new[] { "Maple", "Cedar" });
        await pendingPublishedList.PressAsync("Alt+ArrowUp");
        await Expect(pending.Page.GetByRole(AriaRole.Listbox)).ToBeHiddenAsync();
        await pending.Page.GetByRole(AriaRole.Checkbox, new PageGetByRoleOptions { Name = "Require final review", Exact = true }).CheckAsync();
        await pending.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Publish on-call bulletin", Exact = true }).ClickAsync();
        await Expect(pending.Page.Locator("#bulletin-status")).ToHaveTextAsync("The completed bulletin requires review.");
        await pendingPublishedList.ClickAsync();
        await Expect(pending.Page.GetByRole(AriaRole.Listbox).GetByRole(AriaRole.Option)).ToHaveTextAsync(new[] { "Maple", "Cedar" });
    }

    [Test]
    [FailsFor(Promises.M21_F20.M21_X1826_0)]
    public async Task a_personal_workstation_remembers_its_ward_and_a_shared_one_uses_the_default()
    {
        var personal = await NewWorld();
        await personal.Page.GotoAsync(CarePages.WardAvailabilityBulletin);
        var personalStationList = personal.Page.GetByRole(AriaRole.Group, new PageGetByRoleOptions { Name = "Workstation choice", Exact = true }).GetByRole(AriaRole.Combobox).Filter(new LocatorFilterOptions { Has = personal.Page.GetByRole(AriaRole.Combobox) });
        var personalStation = personalStationList.GetByRole(AriaRole.Combobox);
        await personal.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Remember this workstation", Exact = true }).ClickAsync();
        await Expect(personal.Page.Locator("#station-status")).ToHaveTextAsync("Ward choices are remembered here.");
        await personalStationList.PressAsync("End");
        await Expect(personalStation).ToHaveValueAsync("Cedar");
        await personal.Page.GotoAsync(CarePages.WardPlacement);
        await personal.Page.GotoAsync(CarePages.PersonalWardBulletin);
        await Expect(personalStation).ToHaveValueAsync("Cedar");

        var shared = await NewWorld();
        await shared.Page.GotoAsync(CarePages.WardAvailabilityBulletin);
        var sharedStationList = shared.Page.GetByRole(AriaRole.Group, new PageGetByRoleOptions { Name = "Workstation choice", Exact = true }).GetByRole(AriaRole.Combobox).Filter(new LocatorFilterOptions { Has = shared.Page.GetByRole(AriaRole.Combobox) });
        var sharedStation = sharedStationList.GetByRole(AriaRole.Combobox);
        await shared.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Use shared workstation", Exact = true }).ClickAsync();
        await Expect(shared.Page.Locator("#station-status")).ToHaveTextAsync("This workstation uses the default ward.");
        await sharedStationList.PressAsync("End");
        await Expect(sharedStation).ToHaveValueAsync("Cedar");
        await shared.Page.GotoAsync(CarePages.WardPlacement);
        await shared.Page.GotoAsync(CarePages.WardAvailabilityBulletin);
        await Expect(sharedStation).ToHaveValueAsync("Maple");
    }

    [Test]
    [FailsFor(Promises.M21_F20.M21_X1827_0)]
    public async Task the_accessible_and_compact_placement_cards_render_their_own_width_and_direction()
    {
        var accessible = await NewWorld();
        await accessible.Page.GotoAsync(CarePages.WardAvailabilityBulletin);
        var accessibleCardList = accessible.Page.GetByRole(AriaRole.Combobox).Filter(new LocatorFilterOptions { Has = accessible.Page.GetByRole(AriaRole.Combobox, new PageGetByRoleOptions { Name = "Ward on the card", Exact = true }) });
        var accessibleCard = accessibleCardList.GetByRole(AriaRole.Combobox);
        await accessible.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Accessible placement card", Exact = true }).ClickAsync();
        await Expect(accessibleCardList).ToHaveAttributeAsync("style", "width: 420px;");
        await Expect(accessibleCardList).ToHaveClassAsync("e-input-group e-control-wrapper e-ddl e-lib e-keyboard e-valid-input e-rtl accessible-placement");
        await Expect(accessibleCard).ToHaveValueAsync("Maple");
        await accessible.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Print placement card", Exact = true }).ClickAsync();
        await Expect(accessible.Page.Locator("#printed-card-route")).ToHaveTextAsync("Attach the large-print right-to-left card to the resident copy.");

        var compact = await NewWorld();
        await compact.Page.GotoAsync(CarePages.WardAvailabilityBulletin);
        var compactCardList = compact.Page.GetByRole(AriaRole.Combobox).Filter(new LocatorFilterOptions { Has = compact.Page.GetByRole(AriaRole.Combobox, new PageGetByRoleOptions { Name = "Ward on the card", Exact = true }) });
        var compactCard = compactCardList.GetByRole(AriaRole.Combobox);
        await compact.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Compact placement card", Exact = true }).ClickAsync();
        await Expect(compactCardList).ToHaveAttributeAsync("style", "width: 60%;");
        await Expect(compactCardList).ToHaveClassAsync("e-input-group e-control-wrapper e-ddl e-lib e-keyboard e-valid-input compact-placement");
        await Expect(compactCard).ToHaveValueAsync("Maple");
        await compact.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Print placement card", Exact = true }).ClickAsync();
        await Expect(compact.Page.Locator("#printed-card-route")).ToHaveTextAsync("File the compact left-to-right slip with the receiving ward.");
    }

    [Test]
    [FailsFor(Promises.M21_F20.M21_X1828_0)]
    public async Task a_held_transfer_panel_stays_closed_while_an_available_panel_lists_wards()
    {
        var available = await NewWorld();
        await available.Page.GotoAsync(CarePages.WardAvailabilityBulletin);
        await available.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Open transfer panel", Exact = true }).ClickAsync();
        await Expect(available.Page.Locator("#panel-status")).ToHaveTextAsync("Choose the receiving ward.");
        await Expect(available.Page.GetByRole(AriaRole.Listbox).GetByRole(AriaRole.Option)).ToHaveTextAsync(new[] { "Maple", "Cedar" });

        var held = await NewWorld();
        await held.Page.GotoAsync(CarePages.WardAvailabilityBulletin);
        await held.Page.GetByRole(AriaRole.Checkbox, new PageGetByRoleOptions { Name = "Hold transfer panel", Exact = true }).CheckAsync();
        await held.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Open transfer panel", Exact = true }).ClickAsync();
        await Expect(held.Page.Locator("#panel-status")).ToHaveTextAsync("Obtain placement clearance first.");
        await Expect(held.Page.GetByRole(AriaRole.Listbox)).ToBeHiddenAsync();
    }

    [Test]
    [FailsFor(Promises.M21_F20.M21_X1829_0)]
    public async Task only_provisional_placements_offer_a_clear_action()
    {
        var provisional = await NewWorld();
        await provisional.Page.GotoAsync(CarePages.WardAvailabilityBulletin);
        var provisionalWardList = provisional.Page.GetByRole(AriaRole.Combobox).Filter(new LocatorFilterOptions { Has = provisional.Page.GetByRole(AriaRole.Combobox, new PageGetByRoleOptions { Name = "Provisional ward", Exact = true }) });
        var provisionalWard = provisionalWardList.GetByRole(AriaRole.Combobox);
        await provisional.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Allow provisional changes", Exact = true }).ClickAsync();
        await provisionalWardList.PressAsync("End");
        await Expect(provisionalWard).ToHaveValueAsync("Cedar");
        await Expect(provisional.Page.GetByRole(AriaRole.Group, new PageGetByRoleOptions { Name = "Provisional destination", Exact = true }).GetByLabel("close")).ToBeVisibleAsync();
        await provisional.Page.GetByRole(AriaRole.Group, new PageGetByRoleOptions { Name = "Provisional destination", Exact = true }).GetByLabel("close").ClickAsync();
        await Expect(provisional.Page.Locator("#provisional-note")).ToHaveTextAsync("Choose a provisional destination.");
        await Expect(provisionalWard).ToHaveValueAsync("");

        var confirmed = await NewWorld();
        await confirmed.Page.GotoAsync(CarePages.WardAvailabilityBulletin);
        var confirmedWardList = confirmed.Page.GetByRole(AriaRole.Group, new PageGetByRoleOptions { Name = "Confirmed destination", Exact = true }).GetByRole(AriaRole.Combobox).Filter(new LocatorFilterOptions { Has = confirmed.Page.GetByRole(AriaRole.Combobox) });
        var confirmedWard = confirmedWardList.GetByRole(AriaRole.Combobox);
        await confirmed.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Confirm destination", Exact = true }).ClickAsync();
        await confirmedWardList.PressAsync("Home");
        await Expect(confirmedWard).ToHaveValueAsync("Maple");
        await Expect(confirmed.Page.Locator("#confirmed-note")).ToHaveTextAsync("Maple is confirmed.");
        await Expect(confirmed.Page.GetByRole(AriaRole.Group, new PageGetByRoleOptions { Name = "Confirmed destination", Exact = true }).GetByLabel("close")).ToBeHiddenAsync();
    }

    [Test]
    [FailsFor(Promises.M21_F20.M21_X1830_0)]
    public async Task each_ward_supplies_its_own_clinical_badge_and_selected_caption()
    {
        var detailed = await NewWorld();
        await detailed.Page.GotoAsync(CarePages.WardAvailabilityBulletin);
        var detailedBadgesList = detailed.Page.GetByRole(AriaRole.Combobox).Filter(new LocatorFilterOptions { Has = detailed.Page.GetByRole(AriaRole.Combobox, new PageGetByRoleOptions { Name = "Available wards", Exact = true }) });
        await detailed.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Show clinical badges", Exact = true }).ClickAsync();
        await detailedBadgesList.ClickAsync();
        await Expect(detailed.Page.GetByRole(AriaRole.Listbox).GetByRole(AriaRole.Option)).ToHaveTextAsync(new[] { "Open care ward", "Secure care ward" });
        await detailedBadgesList.PressAsync("Alt+ArrowUp");
        await Expect(detailed.Page.GetByRole(AriaRole.Listbox)).ToBeHiddenAsync();
        await detailedBadgesList.PressAsync("End");
        await Expect(detailed.Page.GetByText("Secure placement handover", new PageGetByTextOptions { Exact = true })).ToBeVisibleAsync();

        var compact = await NewWorld();
        await compact.Page.GotoAsync(CarePages.WardAvailabilityBulletin);
        var compactBadgesList = compact.Page.GetByRole(AriaRole.Combobox).Filter(new LocatorFilterOptions { Has = compact.Page.GetByRole(AriaRole.Combobox, new PageGetByRoleOptions { Name = "Available wards", Exact = true }) });
        await compact.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Show short badges", Exact = true }).ClickAsync();
        await compactBadgesList.ClickAsync();
        await Expect(compact.Page.GetByRole(AriaRole.Listbox).GetByRole(AriaRole.Option)).ToHaveTextAsync(new[] { "Open", "Secure" });
        await compactBadgesList.PressAsync("Alt+ArrowUp");
        await Expect(compact.Page.GetByRole(AriaRole.Listbox)).ToBeHiddenAsync();
        await compactBadgesList.PressAsync("Home");
        await Expect(compact.Page.GetByText("Open transfer", new PageGetByTextOptions { Exact = true })).ToBeVisibleAsync();
    }

    [Test]
    [FailsFor(Promises.M21_F20.M21_X1831_0)]
    public async Task numeric_and_boolean_keys_retrieve_their_own_full_referral_rows()
    {
        var desk = await NewWorld();
        await desk.Page.GotoAsync(CarePages.WardAvailabilityBulletin);
        await desk.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Review observation referral", Exact = true }).ClickAsync();
        await Expect(desk.Page.Locator("#bed-contact")).ToHaveTextAsync("Maple observation bed");
        await Expect(desk.Page.Locator("#escort-contact")).ToHaveTextAsync("Maple independent bay");
        await desk.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Review transfer referral", Exact = true }).ClickAsync();
        await Expect(desk.Page.Locator("#bed-contact")).ToHaveTextAsync("Cedar transfer bed");
        await Expect(desk.Page.Locator("#escort-contact")).ToHaveTextAsync("Cedar assisted bay");
        await desk.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Review unmatched referral", Exact = true }).ClickAsync();
        await Expect(desk.Page.Locator("#bed-contact")).ToHaveTextAsync("Send this bed referral to review.");
        await Expect(desk.Page.Locator("#escort-contact")).ToHaveTextAsync("Send this assistance flag to review.");
    }

    [Test]
    [FailsFor(Promises.M21_F20.M21_X1832_0)]
    public async Task short_and_held_searches_retain_the_published_ward_directory()
    {
        var abbreviated = await NewWorld();
        await abbreviated.Page.GotoAsync(CarePages.WardAvailabilityBulletin);
        var abbreviatedServiceList = abbreviated.Page.GetByRole(AriaRole.Combobox).Filter(new LocatorFilterOptions { Has = abbreviated.Page.GetByRole(AriaRole.Combobox, new PageGetByRoleOptions { Name = "Find ward service", Exact = true }) });
        await abbreviatedServiceList.ClickAsync();
        await Expect(abbreviated.Page.GetByRole(AriaRole.Dialog).GetByRole(AriaRole.Combobox)).ToBeFocusedAsync();
        await abbreviated.Page.GetByRole(AriaRole.Dialog).GetByRole(AriaRole.Combobox).PressSequentiallyAsync("s");
        await Expect(abbreviated.Page.Locator("#service-instruction")).ToHaveTextAsync("Enter a full service code.");
        await Expect(abbreviated.Page.GetByRole(AriaRole.Listbox).GetByRole(AriaRole.Option)).ToHaveTextAsync(new[] { "Maple", "Cedar" });

        var active = await NewWorld();
        await active.Page.GotoAsync(CarePages.WardAvailabilityBulletin);
        var activeServiceList = active.Page.GetByRole(AriaRole.Combobox).Filter(new LocatorFilterOptions { Has = active.Page.GetByRole(AriaRole.Combobox, new PageGetByRoleOptions { Name = "Find ward service", Exact = true }) });
        await activeServiceList.ClickAsync();
        await Expect(active.Page.GetByRole(AriaRole.Dialog).GetByRole(AriaRole.Combobox)).ToBeFocusedAsync();
        await active.Page.GetByRole(AriaRole.Dialog).GetByRole(AriaRole.Combobox).PressSequentiallyAsync("a");
        await Expect(active.Page.Locator("#service-instruction")).ToHaveTextAsync("Available on-call services.");
        await Expect(active.Page.GetByRole(AriaRole.Listbox).GetByRole(AriaRole.Option)).ToHaveTextAsync(new[] { "Oak", "Willow", "Hazel" });

        var held = await NewWorld();
        await held.Page.GotoAsync(CarePages.WardAvailabilityBulletin);
        var heldServiceList = held.Page.GetByRole(AriaRole.Combobox).Filter(new LocatorFilterOptions { Has = held.Page.GetByRole(AriaRole.Combobox, new PageGetByRoleOptions { Name = "Find ward service", Exact = true }) });
        await heldServiceList.ClickAsync();
        await Expect(held.Page.GetByRole(AriaRole.Dialog).GetByRole(AriaRole.Combobox)).ToBeFocusedAsync();
        await held.Page.GetByRole(AriaRole.Dialog).GetByRole(AriaRole.Combobox).PressSequentiallyAsync("h");
        await Expect(held.Page.Locator("#service-instruction")).ToHaveTextAsync("This service is held for review.");
        await Expect(held.Page.GetByRole(AriaRole.Listbox).GetByRole(AriaRole.Option)).ToHaveTextAsync(new[] { "Maple", "Cedar" });
    }
}
