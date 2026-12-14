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
}
