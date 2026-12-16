using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.FusionComponents;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenStaffReviewTheVisitRegister(string host) : FusionFixture(host)
{
    [Test]
    [FailsFor(Promises.M21_F23.M21_X18201_0)]
    public async Task restoring_booking_order_identifies_the_next_visit()
    {
        var desk = await NewWorld();
        await desk.Page.GotoAsync(CarePages.GridQueryTools);
        var register = desk.Page.GetByRole(AriaRole.Region, new PageGetByRoleOptions { Name = "Visit register", Exact = true });
        var cells = register.GetByRole(AriaRole.Gridcell);
        await register.GetByText("Resident", new LocatorGetByTextOptions { Exact = true }).ClickAsync();
        await Expect(cells).ToHaveTextAsync(new[] { "Ada Park", "Cedar", "Nursing", "30", "Inez Cole", "Maple", "Nursing", "45" });

        await register.GetByRole(AriaRole.Button, new LocatorGetByRoleOptions { Name = "Restore booking order", Exact = true }).ClickAsync();
        await Expect(desk.Page.Locator("#visit-handoff")).ToHaveTextAsync("Next visit: Rosa Velasquez.");
        await Expect(cells).ToHaveTextAsync(new[] { "Rosa Velasquez", "Maple", "Therapy", "20", "Noah Bell", "Cedar", "Therapy", "50" });
    }

    [Test]
    [FailsFor(Promises.M21_F23.M21_X18202_0)]
    public async Task the_nursing_workload_includes_visits_beyond_the_first_page()
    {
        var desk = await NewWorld();
        await desk.Page.GotoAsync(CarePages.GridQueryTools);
        var register = desk.Page.GetByRole(AriaRole.Region, new PageGetByRoleOptions { Name = "Visit register", Exact = true });
        await register.GetByRole(AriaRole.Button, new LocatorGetByRoleOptions { Name = "Nursing visits", Exact = true }).ClickAsync();
        await Expect(desk.Page.Locator("#visit-handoff")).ToHaveTextAsync("3 nursing visits, 105 minutes. First visit: Ada Park.");
        await Expect(register.GetByRole(AriaRole.Gridcell)).ToHaveTextAsync(new[] { "Ada Park", "Cedar", "Nursing", "30", "Inez Cole", "Maple", "Nursing", "45" });

        await register.GetByRole(AriaRole.Button, new LocatorGetByRoleOptions { Name = "Show all visits", Exact = true }).ClickAsync();
        await Expect(desk.Page.Locator("#visit-handoff")).ToHaveTextAsync("5 visits across all services. First visit: Rosa Velasquez.");
        await Expect(register.GetByRole(AriaRole.Gridcell)).ToHaveTextAsync(new[] { "Rosa Velasquez", "Maple", "Therapy", "20", "Noah Bell", "Cedar", "Therapy", "50" });
    }

    [Test]
    [FailsFor(Promises.M21_F23.M21_X18203_0)]
    public async Task staff_can_keep_ward_totals_or_return_to_individual_visits()
    {
        var desk = await NewWorld();
        await desk.Page.GotoAsync(CarePages.GridQueryTools);
        var staffing = desk.Page.GetByRole(AriaRole.Region, new PageGetByRoleOptions { Name = "Staffing breakdown", Exact = true });
        await staffing.GetByRole(AriaRole.Button, new LocatorGetByRoleOptions { Name = "Group by ward and service", Exact = true }).ClickAsync();
        await Expect(desk.Page.Locator("#staffing-handoff")).ToHaveTextAsync("Ward and service rounds. First visit: Ada Park.");
        await Expect(staffing.GetByText("Ward: Cedar - 2 items", new LocatorGetByTextOptions { Exact = true })).ToBeVisibleAsync();
        await Expect(staffing.GetByText("Service: Nursing - 2 items", new LocatorGetByTextOptions { Exact = true })).ToBeVisibleAsync();

        await staffing.GetByRole(AriaRole.Button, new LocatorGetByRoleOptions { Name = "Keep ward totals", Exact = true }).ClickAsync();
        await Expect(desk.Page.Locator("#staffing-handoff")).ToHaveTextAsync("Ward rounds. First visit: Noah Bell.");
        await Expect(staffing.GetByText("Ward: Cedar - 3 items", new LocatorGetByTextOptions { Exact = true })).ToBeVisibleAsync();
        await Expect(staffing.GetByRole(AriaRole.Columnheader)).ToHaveTextAsync(new[] { "Resident", "Service", "Minutes" }, new() { UseInnerText = true });

        await staffing.GetByRole(AriaRole.Button, new LocatorGetByRoleOptions { Name = "Return to individual visits", Exact = true }).ClickAsync();
        await Expect(desk.Page.Locator("#staffing-handoff")).ToHaveTextAsync("Individual visits. First visit: Rosa Velasquez.");
        await Expect(staffing.GetByRole(AriaRole.Columnheader)).ToHaveTextAsync(new[] { "Resident", "Ward", "Service", "Minutes" }, new() { UseInnerText = true });
    }
}
