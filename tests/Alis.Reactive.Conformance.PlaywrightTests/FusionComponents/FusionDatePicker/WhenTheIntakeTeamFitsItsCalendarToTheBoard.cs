using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.FusionComponents;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenTheIntakeTeamFitsItsCalendarToTheBoard(string host) : FusionFixture(host)
{
    [Test]
    [FailsFor(Promises.M21_F15.M21_X1763_0)]
    public async Task the_last_bedside_booking_turns_back_into_view_while_the_printed_sheet_keeps_its_column()
    {
        var resident = await NewWorld();
        await resident.Page.GotoAsync(CarePages.ArrivalTurnedCalendar);
        await resident.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Open appointment board", Exact = true }).ClickAsync();
        await Expect(resident.Page.GetByRole(AriaRole.Dialog)).ToHaveAttributeAsync("style", "z-index: 2950; left: 592px; top: 192px; width: 320px; height: 300px; position: fixed;");
        await Expect(resident.Page.GetByRole(AriaRole.Status, new PageGetByRoleOptions { Name = "Desk instruction", Exact = true })).ToHaveTextAsync("Use the gap beside the last bedside record.");
        await resident.Page.GetByRole(AriaRole.Grid).PressAsync("ArrowRight");
        await resident.Page.GetByRole(AriaRole.Grid).PressAsync("ArrowRight");
        await resident.Page.GetByRole(AriaRole.Grid).PressAsync("Enter");
        await Expect(resident.Page.GetByRole(AriaRole.Group, new PageGetByRoleOptions { Name = "Arrival date", Exact = true }).GetByRole(AriaRole.Combobox)).ToHaveValueAsync("2026-07-16");

        var referral = await NewWorld();
        await referral.Page.GotoAsync(CarePages.ArrivalPrintedCalendar);
        await referral.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Open appointment board", Exact = true }).ClickAsync();
        await Expect(referral.Page.GetByRole(AriaRole.Dialog)).ToHaveAttributeAsync("style", "z-index: 2950; left: 800px; top: 236px; width: 320px; height: 300px; position: fixed;");
        await Expect(referral.Page.GetByRole(AriaRole.Status, new PageGetByRoleOptions { Name = "Desk instruction", Exact = true })).ToHaveTextAsync("Align with the printed date box.");
        await referral.Page.GetByRole(AriaRole.Grid).PressAsync("ArrowRight");
        await referral.Page.GetByRole(AriaRole.Grid).PressAsync("ArrowRight");
        await referral.Page.GetByRole(AriaRole.Grid).PressAsync("Enter");
        await Expect(referral.Page.GetByRole(AriaRole.Group, new PageGetByRoleOptions { Name = "Arrival date", Exact = true }).GetByRole(AriaRole.Combobox)).ToHaveValueAsync("2026-07-16");
    }
}
