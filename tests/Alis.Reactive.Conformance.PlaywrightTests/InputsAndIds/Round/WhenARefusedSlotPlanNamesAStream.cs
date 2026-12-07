using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.InputsAndIds;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenARefusedSlotPlanNamesAStream(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M7_F2.X14_17_0)]
    public async Task the_refused_plan_holds_no_connection_and_the_stream_closes_with_the_last_plan_that_started()
    {
        var refused = await NewWorld();
        await refused.Page.GotoAsync(CarePages.LiveAdmission);
        await Expect(refused.Page.Locator("#board-lines")).ToHaveTextAsync("0");
        await refused.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Open the refused card", Exact = true }).ClickAsync();
        await Expect(refused.Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions { Name = "Second admission form", Exact = true })).ToBeVisibleAsync();
        await refused.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Open the bed card", Exact = true }).ClickAsync();
        await Expect(refused.Page.Locator("#board-lines")).ToHaveTextAsync("1");
        await refused.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Close the bed card", Exact = true }).ClickAsync();
        await Expect(refused.Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions { Name = "Bed 4", Exact = true })).ToHaveCountAsync(0);
        await Expect(refused.Page.Locator("#board-lines")).ToHaveTextAsync("0");
        Assert.That(refused.ConsoleErrors, Is.EqualTo(new[] { "Input 'Alis_Reactive_Conformance_App_Care_LiveAdmission__Ward' is already held by plan 'Alis.Reactive.Conformance.App.Care.LiveAdmission' on the page; plan 'Alis.Reactive.Conformance.App.Care.LiveAdmission' in slot 'refused-slot' did not start." }));

        var started = await NewWorld();
        await started.Page.GotoAsync(CarePages.LiveAdmission);
        await Expect(started.Page.Locator("#board-lines")).ToHaveTextAsync("0");
        await started.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Open the bed card", Exact = true }).ClickAsync();
        await Expect(started.Page.Locator("#board-lines")).ToHaveTextAsync("1");
        await started.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Close the bed card", Exact = true }).ClickAsync();
        await Expect(started.Page.Locator("#board-lines")).ToHaveTextAsync("0");
        Assert.That(started.ConsoleErrors, Is.Empty);
    }
}
