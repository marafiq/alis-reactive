using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.ValuesAndSources;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenANullDayFallsBackToADayTheViewHolds(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M2_F1.M2_X5_0)]
    public async Task the_panel_takes_the_views_day_as_a_date_and_a_day_set_in_its_field_in_its_place()
    {
        var planner = await NewWorld();
        await planner.Page.GotoAsync(CarePages.VisitPlanner);
        await planner.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Fall back to the visit day", Exact = true }).ClickAsync();
        await Expect(planner.Page.Locator("#care-panel").GetByRole(AriaRole.List, new LocatorGetByRoleOptions { Name = "Log", Exact = true }).GetByRole(AriaRole.Listitem))
            .ToHaveTextAsync(new[] { "Date 2026-11-12 00:00" });

        var typed = await NewWorld();
        await typed.Page.GotoAsync(CarePages.VisitPlanner);
        await typed.Page.Locator("#care-panel").GetByLabel("Day", new LocatorGetByLabelOptions { Exact = true }).FillAsync("2026-11-20");
        await typed.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Fall back to the visit day", Exact = true }).ClickAsync();
        await Expect(typed.Page.Locator("#care-panel").GetByRole(AriaRole.List, new LocatorGetByRoleOptions { Name = "Log", Exact = true }).GetByRole(AriaRole.Listitem))
            .ToHaveTextAsync(new[] { "Date 2026-11-20 00:00" });
    }
}
