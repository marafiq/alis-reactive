using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.FusionComponents;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenStaffArrangeARegionalTransfer(string host) : FusionFixture(host)
{
    [Test]
    [FailsFor(Promises.M21_F20.M21_X1840_0)]
    public async Task a_regional_referral_reaches_the_last_listed_or_searched_ward()
    {
        var paged = await NewWorld();
        await paged.Page.GotoAsync(CarePages.RegionalWardDirectory);
        await paged.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Use paged directory", Exact = true }).ClickAsync();
        await paged.Page.GetByRole(AriaRole.Combobox, new PageGetByRoleOptions { Name = "District transfer ward", Exact = true }).ClickAsync();
        var pagedSearch = paged.Page.GetByRole(AriaRole.Combobox, new PageGetByRoleOptions { Name = "Search the district directory", Exact = true });
        await Expect(pagedSearch).ToBeFocusedAsync();
        await Expect(paged.Page.GetByRole(AriaRole.Listbox).GetByRole(AriaRole.Option)).ToHaveCountAsync(30);
        await Expect(paged.Page.Locator("#district-navigation")).ToHaveTextAsync("Search by ward number outside the current page.");
        await Expect(paged.Page.GetByRole(AriaRole.Listbox).GetByRole(AriaRole.Option, new LocatorGetByRoleOptions { Name = "District ward 030", Exact = true })).ToBeVisibleAsync();
        await pagedSearch.PressAsync("End");
        await pagedSearch.PressAsync("Enter");
        await Expect(paged.Page.Locator("#district-referral")).ToHaveTextAsync("District ward 030 will receive the transfer.");

        var full = await NewWorld();
        await full.Page.GotoAsync(CarePages.RegionalWardDirectory);
        await full.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Use paged directory", Exact = true }).ClickAsync();
        await full.Page.GetByRole(AriaRole.Link, new PageGetByRoleOptions { Name = "Choose another directory format", Exact = true }).ClickAsync();
        await full.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Use full directory", Exact = true }).ClickAsync();
        await full.Page.GetByRole(AriaRole.Combobox, new PageGetByRoleOptions { Name = "District transfer ward", Exact = true }).ClickAsync();
        var fullSearch = full.Page.GetByRole(AriaRole.Combobox, new PageGetByRoleOptions { Name = "Search the district directory", Exact = true });
        await Expect(fullSearch).ToBeFocusedAsync();
        await Expect(full.Page.GetByRole(AriaRole.Listbox).GetByRole(AriaRole.Option)).ToHaveCountAsync(150);
        await Expect(full.Page.Locator("#district-navigation")).ToHaveTextAsync("Use End for the final district ward.");
        await Expect(full.Page.GetByRole(AriaRole.Listbox).GetByRole(AriaRole.Option, new LocatorGetByRoleOptions { Name = "District ward 150", Exact = true })).ToBeVisibleAsync();
        await fullSearch.PressAsync("End");
        await fullSearch.PressAsync("Enter");
        await Expect(full.Page.Locator("#district-referral")).ToHaveTextAsync("District ward 150 will receive the transfer.");

        var distant = await NewWorld();
        await distant.Page.GotoAsync(CarePages.RegionalWardDirectory);
        await distant.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Use paged directory", Exact = true }).ClickAsync();
        await distant.Page.GetByRole(AriaRole.Combobox, new PageGetByRoleOptions { Name = "District transfer ward", Exact = true }).ClickAsync();
        var distantSearch = distant.Page.GetByRole(AriaRole.Combobox, new PageGetByRoleOptions { Name = "Search the district directory", Exact = true });
        await Expect(distantSearch).ToBeFocusedAsync();
        await distantSearch.PressSequentiallyAsync("District ward 150");
        await Expect(distant.Page.GetByRole(AriaRole.Listbox).GetByRole(AriaRole.Option)).ToHaveTextAsync(new[] { "District ward 150" });
        await distant.Page.GetByRole(AriaRole.Listbox).GetByRole(AriaRole.Option, new LocatorGetByRoleOptions { Name = "District ward 150", Exact = true }).ClickAsync();
        await Expect(distant.Page.Locator("#district-referral")).ToHaveTextAsync("District ward 150 will receive the transfer.");
    }

    [Test]
    [FailsFor(Promises.M21_F20.M21_X1841_0)]
    public async Task the_empty_directory_shows_the_actual_district_closure_or_vacancy_notice()
    {
        var routine = await NewWorld();
        await routine.Page.GotoAsync(CarePages.RegionalWardDirectory);
        await routine.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Routine closure", Exact = true }).ClickAsync();
        await routine.Page.GetByRole(AriaRole.Combobox).Filter(new LocatorFilterOptions { Has = routine.Page.GetByLabel("Emergency receiving ward", new PageGetByLabelOptions { Exact = true }) }).ClickAsync();
        await Expect(routine.Page.GetByRole(AriaRole.Dialog).GetByText("Call the district transfer desk.", new LocatorGetByTextOptions { Exact = true })).ToBeVisibleAsync();

        var isolated = await NewWorld();
        await isolated.Page.GotoAsync(CarePages.RegionalWardDirectory);
        await isolated.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Isolation hold", Exact = true }).ClickAsync();
        await isolated.Page.GetByRole(AriaRole.Combobox).Filter(new LocatorFilterOptions { Has = isolated.Page.GetByLabel("Emergency receiving ward", new PageGetByLabelOptions { Exact = true }) }).ClickAsync();
        await Expect(isolated.Page.GetByRole(AriaRole.Dialog).GetByText("Call the district isolation coordinator.", new LocatorGetByTextOptions { Exact = true })).ToBeVisibleAsync();

        var normal = await NewWorld();
        await normal.Page.GotoAsync(CarePages.RegionalWardDirectory);
        await normal.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Resume normal service", Exact = true }).ClickAsync();
        await normal.Page.GetByRole(AriaRole.Combobox).Filter(new LocatorFilterOptions { Has = normal.Page.GetByLabel("Emergency receiving ward", new PageGetByLabelOptions { Exact = true }) }).ClickAsync();
        await Expect(normal.Page.GetByRole(AriaRole.Dialog).GetByText("No ward vacancies.", new LocatorGetByTextOptions { Exact = true })).ToBeVisibleAsync();
    }

    [Test]
    [FailsFor(Promises.M21_F20.M21_X1842_0)]
    public async Task the_regional_policy_search_applies_the_first_stop_query_to_each_local_value_type()
    {
        var all = await NewWorld();
        await all.Page.GotoAsync(CarePages.RegionalWardDirectory);
        var allSearch = all.Page.GetByRole(AriaRole.Combobox, new PageGetByRoleOptions { Name = "All, priority or standby choices", Exact = true });
        await all.Page.GetByRole(AriaRole.Combobox).Filter(new LocatorFilterOptions { Has = all.Page.GetByLabel("Search regional routes", new PageGetByLabelOptions { Exact = true }) }).ClickAsync();
        await Expect(allSearch).ToBeFocusedAsync();
        await allSearch.PressSequentiallyAsync("all");
        await Expect(all.Page.GetByRole(AriaRole.Listbox).GetByRole(AriaRole.Option)).ToHaveTextAsync(new[] { "Lift", "Courtyard" });
        await allSearch.PressAsync("Escape");
        await Expect(all.Page.GetByRole(AriaRole.Dialog)).ToBeHiddenAsync();
        await all.Page.GetByRole(AriaRole.Combobox).Filter(new LocatorFilterOptions { Has = all.Page.GetByLabel("Search notice intervals", new PageGetByLabelOptions { Exact = true }) }).ClickAsync();
        await Expect(allSearch).ToBeFocusedAsync();
        await allSearch.PressSequentiallyAsync("all");
        await Expect(all.Page.GetByRole(AriaRole.Listbox).GetByRole(AriaRole.Option)).ToHaveTextAsync(new[] { "0", "30" });
        await allSearch.PressAsync("Escape");
        await Expect(all.Page.GetByRole(AriaRole.Dialog)).ToBeHiddenAsync();
        await all.Page.GetByRole(AriaRole.Combobox).Filter(new LocatorFilterOptions { Has = all.Page.GetByLabel("Search escort choices", new PageGetByLabelOptions { Exact = true }) }).ClickAsync();
        await Expect(allSearch).ToBeFocusedAsync();
        await allSearch.PressSequentiallyAsync("all");
        await Expect(all.Page.GetByRole(AriaRole.Listbox).GetByRole(AriaRole.Option)).ToHaveTextAsync(new[] { "false", "true" });
        await allSearch.PressAsync("Escape");
        await Expect(all.Page.GetByRole(AriaRole.Dialog)).ToBeHiddenAsync();

        var priority = await NewWorld();
        await priority.Page.GotoAsync(CarePages.RegionalWardDirectory);
        var prioritySearch = priority.Page.GetByRole(AriaRole.Combobox, new PageGetByRoleOptions { Name = "All, priority or standby choices", Exact = true });
        await priority.Page.GetByRole(AriaRole.Combobox).Filter(new LocatorFilterOptions { Has = priority.Page.GetByLabel("Search regional routes", new PageGetByLabelOptions { Exact = true }) }).ClickAsync();
        await Expect(prioritySearch).ToBeFocusedAsync();
        await prioritySearch.PressSequentiallyAsync("priority");
        await Expect(priority.Page.GetByRole(AriaRole.Listbox).GetByRole(AriaRole.Option)).ToHaveTextAsync(new[] { "Lift" });
        await prioritySearch.PressAsync("Escape");
        await Expect(priority.Page.GetByRole(AriaRole.Dialog)).ToBeHiddenAsync();
        await priority.Page.GetByRole(AriaRole.Combobox).Filter(new LocatorFilterOptions { Has = priority.Page.GetByLabel("Search notice intervals", new PageGetByLabelOptions { Exact = true }) }).ClickAsync();
        await Expect(prioritySearch).ToBeFocusedAsync();
        await prioritySearch.PressSequentiallyAsync("priority");
        await Expect(priority.Page.GetByRole(AriaRole.Listbox).GetByRole(AriaRole.Option)).ToHaveTextAsync(new[] { "0" });
        await prioritySearch.PressAsync("Escape");
        await Expect(priority.Page.GetByRole(AriaRole.Dialog)).ToBeHiddenAsync();
        await priority.Page.GetByRole(AriaRole.Combobox).Filter(new LocatorFilterOptions { Has = priority.Page.GetByLabel("Search escort choices", new PageGetByLabelOptions { Exact = true }) }).ClickAsync();
        await Expect(prioritySearch).ToBeFocusedAsync();
        await prioritySearch.PressSequentiallyAsync("priority");
        await Expect(priority.Page.GetByRole(AriaRole.Listbox).GetByRole(AriaRole.Option)).ToHaveTextAsync(new[] { "false" });
        await prioritySearch.PressAsync("Escape");
        await Expect(priority.Page.GetByRole(AriaRole.Dialog)).ToBeHiddenAsync();
    }

    [Test]
    [FailsFor(Promises.M21_F20.M21_X1843_0)]
    public async Task the_regional_transport_release_respects_the_position_and_all_published_choices()
    {
        var routesAppend = await NewWorld();
        await routesAppend.Page.GotoAsync(CarePages.RegionalWardDirectory);
        await routesAppend.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Append released transport", Exact = true }).ClickAsync();
        await routesAppend.Page.GetByRole(AriaRole.Combobox).Filter(new LocatorFilterOptions { Has = routesAppend.Page.GetByLabel("District travel route", new PageGetByLabelOptions { Exact = true }) }).ClickAsync();
        await Expect(routesAppend.Page.GetByRole(AriaRole.Listbox).GetByRole(AriaRole.Option)).ToHaveTextAsync(new[] { "Lift", "Ambulance", "Courtyard" });

        var noticeAppend = await NewWorld();
        await noticeAppend.Page.GotoAsync(CarePages.RegionalWardDirectory);
        await noticeAppend.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Append released transport", Exact = true }).ClickAsync();
        await noticeAppend.Page.GetByRole(AriaRole.Combobox).Filter(new LocatorFilterOptions { Has = noticeAppend.Page.GetByLabel("District notice interval", new PageGetByLabelOptions { Exact = true }) }).ClickAsync();
        await Expect(noticeAppend.Page.GetByRole(AriaRole.Listbox).GetByRole(AriaRole.Option)).ToHaveTextAsync(new[] { "15", "0", "30" });

        var escortAppend = await NewWorld();
        await escortAppend.Page.GotoAsync(CarePages.RegionalWardDirectory);
        await escortAppend.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Append released transport", Exact = true }).ClickAsync();
        await escortAppend.Page.GetByRole(AriaRole.Combobox).Filter(new LocatorFilterOptions { Has = escortAppend.Page.GetByLabel("District escort choice", new PageGetByLabelOptions { Exact = true }) }).ClickAsync();
        await Expect(escortAppend.Page.GetByRole(AriaRole.Listbox).GetByRole(AriaRole.Option)).ToHaveTextAsync(new[] { "false", "true" });

        var routesPriority = await NewWorld();
        await routesPriority.Page.GotoAsync(CarePages.RegionalWardDirectory);
        await routesPriority.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Prioritize released transport", Exact = true }).ClickAsync();
        await routesPriority.Page.GetByRole(AriaRole.Combobox).Filter(new LocatorFilterOptions { Has = routesPriority.Page.GetByLabel("District travel route", new PageGetByLabelOptions { Exact = true }) }).ClickAsync();
        await Expect(routesPriority.Page.GetByRole(AriaRole.Listbox).GetByRole(AriaRole.Option)).ToHaveTextAsync(new[] { "Ambulance", "Courtyard", "Lift" });

        var noticePriority = await NewWorld();
        await noticePriority.Page.GotoAsync(CarePages.RegionalWardDirectory);
        await noticePriority.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Prioritize released transport", Exact = true }).ClickAsync();
        await noticePriority.Page.GetByRole(AriaRole.Combobox).Filter(new LocatorFilterOptions { Has = noticePriority.Page.GetByLabel("District notice interval", new PageGetByLabelOptions { Exact = true }) }).ClickAsync();
        await Expect(noticePriority.Page.GetByRole(AriaRole.Listbox).GetByRole(AriaRole.Option)).ToHaveTextAsync(new[] { "0", "30", "15" });

        var escortPriority = await NewWorld();
        await escortPriority.Page.GotoAsync(CarePages.RegionalWardDirectory);
        await escortPriority.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Prioritize released transport", Exact = true }).ClickAsync();
        await escortPriority.Page.GetByRole(AriaRole.Combobox).Filter(new LocatorFilterOptions { Has = escortPriority.Page.GetByLabel("District escort choice", new PageGetByLabelOptions { Exact = true }) }).ClickAsync();
        await Expect(escortPriority.Page.GetByRole(AriaRole.Listbox).GetByRole(AriaRole.Option)).ToHaveTextAsync(new[] { "true", "false" });
    }

    [Test]
    [FailsFor(Promises.M21_F20.M21_X1844_0)]
    public async Task staff_can_find_each_standby_policy_when_a_priority_service_is_unavailable()
    {
        var standby = await NewWorld();
        await standby.Page.GotoAsync(CarePages.RegionalWardDirectory);
        var standbySearch = standby.Page.GetByRole(AriaRole.Combobox, new PageGetByRoleOptions { Name = "All, priority or standby choices", Exact = true });
        await standby.Page.GetByRole(AriaRole.Combobox).Filter(new LocatorFilterOptions { Has = standby.Page.GetByLabel("Search regional routes", new PageGetByLabelOptions { Exact = true }) }).ClickAsync();
        await Expect(standbySearch).ToBeFocusedAsync();
        await standbySearch.PressSequentiallyAsync("standby");
        await Expect(standby.Page.GetByRole(AriaRole.Listbox).GetByRole(AriaRole.Option)).ToHaveTextAsync(new[] { "Courtyard" });
        await standbySearch.PressAsync("Escape");
        await Expect(standby.Page.GetByRole(AriaRole.Dialog)).ToBeHiddenAsync();
        await standby.Page.GetByRole(AriaRole.Combobox).Filter(new LocatorFilterOptions { Has = standby.Page.GetByLabel("Search notice intervals", new PageGetByLabelOptions { Exact = true }) }).ClickAsync();
        await Expect(standbySearch).ToBeFocusedAsync();
        await standbySearch.PressSequentiallyAsync("standby");
        await Expect(standby.Page.GetByRole(AriaRole.Listbox).GetByRole(AriaRole.Option)).ToHaveTextAsync(new[] { "30" });
        await standbySearch.PressAsync("Escape");
        await Expect(standby.Page.GetByRole(AriaRole.Dialog)).ToBeHiddenAsync();
        await standby.Page.GetByRole(AriaRole.Combobox).Filter(new LocatorFilterOptions { Has = standby.Page.GetByLabel("Search escort choices", new PageGetByLabelOptions { Exact = true }) }).ClickAsync();
        await Expect(standbySearch).ToBeFocusedAsync();
        await standbySearch.PressSequentiallyAsync("standby");
        await Expect(standby.Page.GetByRole(AriaRole.Listbox).GetByRole(AriaRole.Option)).ToHaveTextAsync(new[] { "true" });
        await standbySearch.PressAsync("Escape");
        await Expect(standby.Page.GetByRole(AriaRole.Dialog)).ToBeHiddenAsync();

        var priority = await NewWorld();
        await priority.Page.GotoAsync(CarePages.RegionalWardDirectory);
        var prioritySearch = priority.Page.GetByRole(AriaRole.Combobox, new PageGetByRoleOptions { Name = "All, priority or standby choices", Exact = true });
        await priority.Page.GetByRole(AriaRole.Combobox).Filter(new LocatorFilterOptions { Has = priority.Page.GetByLabel("Search regional routes", new PageGetByLabelOptions { Exact = true }) }).ClickAsync();
        await Expect(prioritySearch).ToBeFocusedAsync();
        await prioritySearch.PressSequentiallyAsync("priority");
        await Expect(priority.Page.GetByRole(AriaRole.Listbox).GetByRole(AriaRole.Option)).ToHaveTextAsync(new[] { "Lift" });
        await prioritySearch.PressAsync("Escape");
        await Expect(priority.Page.GetByRole(AriaRole.Dialog)).ToBeHiddenAsync();
        await priority.Page.GetByRole(AriaRole.Combobox).Filter(new LocatorFilterOptions { Has = priority.Page.GetByLabel("Search notice intervals", new PageGetByLabelOptions { Exact = true }) }).ClickAsync();
        await Expect(prioritySearch).ToBeFocusedAsync();
        await prioritySearch.PressSequentiallyAsync("priority");
        await Expect(priority.Page.GetByRole(AriaRole.Listbox).GetByRole(AriaRole.Option)).ToHaveTextAsync(new[] { "0" });
        await prioritySearch.PressAsync("Escape");
        await Expect(priority.Page.GetByRole(AriaRole.Dialog)).ToBeHiddenAsync();
        await priority.Page.GetByRole(AriaRole.Combobox).Filter(new LocatorFilterOptions { Has = priority.Page.GetByLabel("Search escort choices", new PageGetByLabelOptions { Exact = true }) }).ClickAsync();
        await Expect(prioritySearch).ToBeFocusedAsync();
        await prioritySearch.PressSequentiallyAsync("priority");
        await Expect(priority.Page.GetByRole(AriaRole.Listbox).GetByRole(AriaRole.Option)).ToHaveTextAsync(new[] { "false" });
        await prioritySearch.PressAsync("Escape");
        await Expect(priority.Page.GetByRole(AriaRole.Dialog)).ToBeHiddenAsync();
    }
}
