using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.FusionComponents;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenStaffManageServiceExceptions(string host) : FusionFixture(host)
{
    [Test]
    [FailsFor(Promises.M21_F23.M21_X18101_0)]
    public async Task the_staff_queue_inserts_both_follow_ups_in_dispatch_order()
    {
        var queue = await NewWorld();
        await queue.Page.GotoAsync(CarePages.ServiceExceptions);
        await Expect(queue.Page.GetByRole(AriaRole.Gridcell)).ToHaveTextAsync(new[]
        {
            "RX-11", "Medication", "Duty nurse", "Awaiting call",
            "LN-22", "Laundry", "Housekeeping", "On hold",
            "CB-33", "Callback", "Reception", "Duplicate",
        });
        await queue.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Schedule follow-ups", Exact = true }).ClickAsync();
        await Expect(queue.Page.GetByRole(AriaRole.Gridcell)).ToHaveTextAsync(new[]
        {
            "ES-44", "Escort", "Porter", "On hold",
            "RX-11", "Medication", "Duty nurse", "Awaiting call",
            "PH-55", "Pharmacy callback", "Pharmacist", "Awaiting call",
            "LN-22", "Laundry", "Housekeeping", "On hold",
            "CB-33", "Callback", "Reception", "Duplicate",
        });
        await Expect(queue.Page.Locator("#outstanding")).ToHaveTextAsync("5");
        await Expect(queue.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Schedule follow-ups", Exact = true })).ToBeHiddenAsync();
    }

    [Test]
    [FailsFor(Promises.M21_F23.M21_X18102_0)]
    public async Task closed_and_selected_requests_leave_the_queue()
    {
        var queue = await NewWorld();
        await queue.Page.GotoAsync(CarePages.ServiceExceptions);
        await Expect(queue.Page.Locator("#outstanding")).ToHaveTextAsync("3");
        await queue.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Close selected", Exact = true }).ClickAsync();
        await Expect(queue.Page.Locator("#outstanding")).ToHaveTextAsync("3");
        await queue.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Close duplicate", Exact = true }).ClickAsync();
        await Expect(queue.Page.Locator("#outstanding")).ToHaveTextAsync("2");
        await queue.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Close duplicate", Exact = true }).ClickAsync();
        await Expect(queue.Page.Locator("#outstanding")).ToHaveTextAsync("2");
        await queue.Page.GetByRole(AriaRole.Gridcell, new PageGetByRoleOptions { Name = "Laundry", Exact = true }).ClickAsync();
        await queue.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Close selected", Exact = true }).ClickAsync();
        await Expect(queue.Page.Locator("#outstanding")).ToHaveTextAsync("1");
        await Expect(queue.Page.GetByRole(AriaRole.Gridcell)).ToHaveTextAsync(new[] { "RX-11", "Medication", "Duty nurse", "Awaiting call" });
    }

    [Test]
    [FailsFor(Promises.M21_F23.M21_X18103_0)]
    public async Task the_dispatch_count_includes_the_saved_inline_decision()
    {
        var queue = await NewWorld();
        await queue.Page.GotoAsync(CarePages.ServiceExceptions);
        await Expect(queue.Page.Locator("#ready")).ToHaveTextAsync("0");
        await Expect(queue.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Save decision", Exact = true })).ToBeHiddenAsync();
        await queue.Page.GetByRole(AriaRole.Gridcell, new PageGetByRoleOptions { Name = "Awaiting call", Exact = true }).DblClickAsync();
        await queue.Page.GetByRole(AriaRole.Combobox).SelectOptionAsync("Ready");
        await queue.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Save decision", Exact = true }).ClickAsync();
        await Expect(queue.Page.Locator("#ready")).ToHaveTextAsync("1");
        await Expect(queue.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Save decision", Exact = true })).ToBeHiddenAsync();
        await Expect(queue.Page.GetByRole(AriaRole.Gridcell)).ToHaveTextAsync(new[]
        {
            "RX-11", "Medication", "Duty nurse", "Ready",
            "LN-22", "Laundry", "Housekeeping", "On hold",
            "CB-33", "Callback", "Reception", "Duplicate",
        });
    }

    [Test]
    [FailsFor(Promises.M21_F23.M21_X18104_0)]
    public async Task the_reassigned_request_is_included_in_the_dispatch_count()
    {
        var queue = await NewWorld();
        await queue.Page.GotoAsync(CarePages.ServiceExceptions);
        await Expect(queue.Page.Locator("#ready")).ToHaveTextAsync("0");
        await Expect(queue.Page.GetByRole(AriaRole.Row).Filter(new() { HasText = "Medication" }).GetByRole(AriaRole.Gridcell, new() { Name = "Duty nurse", Exact = true })).ToBeVisibleAsync();
        await queue.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Assign pharmacy cover", Exact = true }).ClickAsync();
        await Expect(queue.Page.Locator("#ready")).ToHaveTextAsync("1");
        await Expect(queue.Page.GetByRole(AriaRole.Gridcell)).ToHaveTextAsync(new[]
        {
            "RX-11", "Medication", "Pharmacy runner", "Ready",
            "LN-22", "Laundry", "Housekeeping", "On hold",
            "CB-33", "Callback", "Reception", "Duplicate",
        });
        await queue.Page.GetByRole(AriaRole.Gridcell, new PageGetByRoleOptions { Name = "Medication", Exact = true }).ClickAsync();
        await queue.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Close selected", Exact = true }).ClickAsync();
        await Expect(queue.Page.Locator("#outstanding")).ToHaveTextAsync("2");
        await queue.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Assign pharmacy cover", Exact = true }).ClickAsync();
        await Expect(queue.Page.Locator("#ready")).ToHaveTextAsync("0");
    }

    [Test]
    [FailsFor(Promises.M21_F23.M21_X18105_0)]
    public async Task the_preview_updates_the_two_matching_requests_by_reference()
    {
        var queue = await NewWorld();
        await queue.Page.GotoAsync(CarePages.ServiceExceptions);
        await Expect(queue.Page.GetByRole(AriaRole.Gridcell)).ToHaveTextAsync(new[]
        {
            "RX-11", "Medication", "Duty nurse", "Awaiting call",
            "LN-22", "Laundry", "Housekeeping", "On hold",
            "CB-33", "Callback", "Reception", "Duplicate",
        });
        await queue.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Preview handover", Exact = true }).ClickAsync();
        await Expect(queue.Page.Locator("#filed-assignment")).ToHaveTextAsync("Housekeeping");
        await Expect(queue.Page.GetByRole(AriaRole.Gridcell)).ToHaveTextAsync(new[]
        {
            "RX-11", "Medication", "Duty nurse", "Call after lunch",
            "LN-22", "Linen delivery", "Evening porter", "Staged",
            "CB-33", "Callback", "Reception", "Duplicate",
        });
    }

    [Test]
    [FailsFor(Promises.M21_F23.M21_X18106_0)]
    public async Task the_handover_applies_added_changed_and_closed_requests_together()
    {
        var queue = await NewWorld();
        await queue.Page.GotoAsync(CarePages.ServiceExceptions);
        await queue.Page.GetByRole(AriaRole.Link, new() { Name = "Incoming handover" }).ClickAsync();
        await Expect(queue.Page.GetByRole(AriaRole.Gridcell)).ToHaveTextAsync(new[]
        {
            "RX-11", "Medication", "Duty nurse", "Awaiting call",
            "LN-22", "Laundry", "Housekeeping", "On hold",
            "CB-33", "Callback", "Reception", "Duplicate",
        });
        await queue.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Apply handover", Exact = true }).ClickAsync();
        await Expect(queue.Page.Locator("#at-handover")).ToHaveTextAsync("2");
        await Expect(queue.Page.GetByRole(AriaRole.Gridcell)).ToHaveTextAsync(new[]
        {
            "RX-11", "Medication", "Pharmacy runner", "Ready",
            "LN-22", "Laundry", "Housekeeping", "On hold",
            "ML-66", "Meal delivery", "Kitchen", "Ready",
        });
    }

    [Test]
    [FailsFor(Promises.M21_F23.M21_X18107_0)]
    public async Task the_two_incoming_changes_reach_the_same_handover()
    {
        var queue = await NewWorld();
        await queue.Page.GotoAsync(CarePages.ServiceExceptions);
        await queue.Page.GetByRole(AriaRole.Link, new() { Name = "Incoming handover" }).ClickAsync();
        await Expect(queue.Page.GetByRole(AriaRole.Gridcell)).ToHaveTextAsync(new[]
        {
            "RX-11", "Medication", "Duty nurse", "Awaiting call",
            "LN-22", "Laundry", "Housekeeping", "On hold",
            "CB-33", "Callback", "Reception", "Duplicate",
        });
        await queue.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Receive handover changes", Exact = true }).ClickAsync();
        await Expect(queue.Page.Locator("#at-handover")).ToHaveTextAsync("0");
        await Expect(queue.Page.GetByRole(AriaRole.Gridcell)).ToHaveTextAsync(new[]
        {
            "RX-11", "Medication", "Pharmacy runner", "Ready",
            "LN-22", "Laundry", "Housekeeping", "On hold",
            "ML-66", "Meal delivery", "Kitchen", "Ready",
        });
    }
}
