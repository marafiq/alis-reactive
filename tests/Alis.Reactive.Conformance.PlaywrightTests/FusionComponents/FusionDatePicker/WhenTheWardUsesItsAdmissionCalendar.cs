using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.FusionComponents;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenTheWardUsesItsAdmissionCalendar(string host) : FusionFixture(host)
{
    [Test]
    [FailsFor(Promises.M21_F15.M21_X1754_0)]
    public async Task a_saved_assisted_calendar_opens_while_the_signed_profile_remains_protected()
    {
        var resident = await NewWorld();
        await resident.Page.GotoAsync(CarePages.ArrivalAssistedEntry);
        await resident.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Review saved access", Exact = true }).ClickAsync();
        await Expect(resident.Page.GetByRole(AriaRole.Dialog)).ToBeVisibleAsync();
        await Expect(resident.Page.GetByText("Jul", new PageGetByTextOptions { Exact = true })).ToBeVisibleAsync();
        await Expect(resident.Page.GetByLabel("close", new PageGetByLabelOptions { Exact = true })).ToHaveCountAsync(1);
        await Expect(resident.Page.GetByRole(AriaRole.Status, new PageGetByRoleOptions { Name = "Access instruction", Exact = true })).ToHaveTextAsync("Choose a month for the admission");

        var referral = await NewWorld();
        await referral.Page.GotoAsync(CarePages.ArrivalSignedEntry);
        await referral.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Review saved access", Exact = true }).ClickAsync();
        await Expect(referral.Page.GetByRole(AriaRole.Group, new PageGetByRoleOptions { Name = "Arrival date", Exact = true }).GetByRole(AriaRole.Combobox)).ToHaveAttributeAsync("readonly", "");
        await Expect(referral.Page.GetByRole(AriaRole.Group, new PageGetByRoleOptions { Name = "Arrival date", Exact = true }).GetByRole(AriaRole.Combobox)).ToHaveAttributeAsync("aria-disabled", "true");
        await Expect(referral.Page.GetByRole(AriaRole.Dialog)).ToHaveCountAsync(0);
        await Expect(referral.Page.GetByLabel("close", new PageGetByLabelOptions { Exact = true })).ToHaveCountAsync(0);
        await Expect(referral.Page.GetByRole(AriaRole.Status, new PageGetByRoleOptions { Name = "Access instruction", Exact = true })).ToHaveTextAsync("Consult the signed transfer");
    }

    [Test]
    [FailsFor(Promises.M21_F15.M21_X1755_0)]
    public async Task a_transfer_desk_loads_its_shortcut_and_incoming_referral_pattern()
    {
        var resident = await NewWorld();
        await resident.Page.GotoAsync(CarePages.ArrivalIncomingTransfer);
        await resident.Page.GetByRole(AriaRole.Group, new PageGetByRoleOptions { Name = "Arrival date", Exact = true }).GetByRole(AriaRole.Combobox).PressAsync("F2");
        await Expect(resident.Page.GetByRole(AriaRole.Dialog)).ToBeVisibleAsync();
        await resident.Page.GetByRole(AriaRole.Group, new PageGetByRoleOptions { Name = "Arrival date", Exact = true }).GetByRole(AriaRole.Combobox).PressAsync("Alt+ArrowUp");
        await resident.Page.GetByRole(AriaRole.Group, new PageGetByRoleOptions { Name = "Arrival date", Exact = true }).GetByRole(AriaRole.Combobox).FillAsync("23.07.2026");
        await resident.Page.GetByRole(AriaRole.Group, new PageGetByRoleOptions { Name = "Arrival date", Exact = true }).GetByRole(AriaRole.Combobox).PressAsync("Tab");
        await Expect(resident.Page.GetByRole(AriaRole.Group, new PageGetByRoleOptions { Name = "Arrival date", Exact = true }).GetByRole(AriaRole.Combobox)).ToHaveValueAsync("2026-07-23");

        var referral = await NewWorld();
        await referral.Page.GotoAsync(CarePages.ArrivalIncomingOrdinary);
        await referral.Page.GetByRole(AriaRole.Group, new PageGetByRoleOptions { Name = "Arrival date", Exact = true }).GetByRole(AriaRole.Combobox).PressAsync("F2");
        await Expect(referral.Page.GetByRole(AriaRole.Dialog)).ToHaveCountAsync(0);
        await referral.Page.GetByRole(AriaRole.Group, new PageGetByRoleOptions { Name = "Arrival date", Exact = true }).GetByRole(AriaRole.Combobox).FillAsync("23.07.2026");
        await referral.Page.GetByRole(AriaRole.Group, new PageGetByRoleOptions { Name = "Arrival date", Exact = true }).GetByRole(AriaRole.Combobox).PressAsync("Tab");
        await Expect(referral.Page.GetByRole(AriaRole.Group, new PageGetByRoleOptions { Name = "Arrival date", Exact = true }).GetByRole(AriaRole.Combobox)).ToHaveValueAsync("2026-07-14");
    }

    [Test]
    [FailsFor(Promises.M21_F15.M21_X1756_0)]
    public async Task the_saved_transfer_zone_changes_the_initial_booking_day()
    {
        var resident = await NewWorldInZone(Zones.Utc);
        await resident.Page.GotoAsync(CarePages.ArrivalSavedWest);
        await resident.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Review transfer time", Exact = true }).ClickAsync();
        await Expect(resident.Page.GetByRole(AriaRole.Group, new PageGetByRoleOptions { Name = "Arrival date", Exact = true }).GetByRole(AriaRole.Combobox)).ToHaveValueAsync("2026-07-13");
        await Expect(resident.Page.GetByRole(AriaRole.Status, new PageGetByRoleOptions { Name = "Transfer review", Exact = true })).ToHaveTextAsync("Western transfer schedule");

        var referral = await NewWorldInZone(Zones.Utc);
        await referral.Page.GotoAsync(CarePages.ArrivalSavedEast);
        await referral.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Review transfer time", Exact = true }).ClickAsync();
        await Expect(referral.Page.GetByRole(AriaRole.Group, new PageGetByRoleOptions { Name = "Arrival date", Exact = true }).GetByRole(AriaRole.Combobox)).ToHaveValueAsync("2026-07-14");
        await Expect(referral.Page.GetByRole(AriaRole.Status, new PageGetByRoleOptions { Name = "Transfer review", Exact = true })).ToHaveTextAsync("Eastern transfer schedule");
    }
}
