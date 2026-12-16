using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.FusionComponents;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenStaffPickATaskOfAStay(string host) : FusionFixture(host)
{
    [Test]
    [FailsFor(Promises.M21_F73006.M21_X73006_0)]
    public async Task the_plan_names_the_task_row_staff_picked()
    {
        var stay = await NewWorld();
        await stay.Page.GotoAsync(CarePages.StayPlan);
        await Expect(stay.Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions { Name = "Stay plan", Exact = true })).ToBeVisibleAsync();
        var selected = stay.Page.GetByRole(AriaRole.Status, new PageGetByRoleOptions { Name = "Selected task row", Exact = true });
        await Expect(selected).ToHaveTextAsync("None");

        await stay.Page.GetByRole(AriaRole.Gridcell, new PageGetByRoleOptions { Name = "Care plan", Exact = true }).ClickAsync();
        await Expect(selected).ToHaveTextAsync("2");
    }
}
