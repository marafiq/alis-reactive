using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.FusionComponents;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenBillingApprovesServiceCharges(string host) : FusionFixture(host)
{
    [Test]
    [FailsFor(Promises.M21_F23.M21_X271_0)]
    public async Task an_overnight_edit_needs_a_supervisor_note_before_the_batch_reaches_billing()
    {
        var desk = await NewWorld();
        await desk.Page.GotoAsync(CarePages.GridChargeApproval);
        var grid = desk.Page.GetByRole(AriaRole.Grid);
        var units = grid.GetByRole(AriaRole.Spinbutton);
        var post = desk.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Post staged corrections", Exact = true });
        var receipt = desk.Page.GetByRole(AriaRole.Status, new PageGetByRoleOptions { Name = "Approval status", Exact = true });

        await grid.GetByRole(AriaRole.Gridcell, new LocatorGetByRoleOptions { Name = "2", Exact = true }).DblClickAsync();
        await units.PressAsync("ControlOrMeta+a");
        await units.PressAsync("5");
        await units.PressAsync("Enter");
        await Expect(units).ToHaveValueAsync("3");
        await units.PressAsync("ControlOrMeta+a");
        await units.PressAsync("4");
        await units.PressAsync("Enter");
        await post.ClickAsync();

        await Expect(desk.Page.GetByText("Overnight escorts need a supervisor note of at least 12 characters.", new PageGetByTextOptions { Exact = true })).ToBeVisibleAsync();
        await Expect(receipt).ToHaveTextAsync("No corrections posted");
        Assert.That(desk.SentTo(CareEndpoints.GridChargeCorrections), Is.EqualTo(0));

        await grid.GetByRole(AriaRole.Gridcell, new LocatorGetByRoleOptions { Name = "Pending", Exact = true }).DblClickAsync();
        var note = grid.GetByRole(AriaRole.Textbox, new LocatorGetByRoleOptions { Name = "textbox", Exact = true });
        await note.FillAsync("Relief supervisor approved");
        await note.PressAsync("Enter");
        await post.ClickAsync();

        await Expect(receipt).ToHaveTextAsync("Posted 2 corrections · 9 units");
        await Expect(grid.GetByRole(AriaRole.Gridcell, new LocatorGetByRoleOptions { Name = "OK", Exact = true })).ToBeVisibleAsync();
    }

    [Test]
    [FailsFor(Promises.M21_F23.M21_X272_0)]
    public async Task billing_refuses_a_batch_over_the_combined_limit_and_keeps_both_edits()
    {
        var desk = await NewWorld();
        await desk.Page.GotoAsync(CarePages.GridChargeApproval);
        var grid = desk.Page.GetByRole(AriaRole.Grid);
        var units = grid.GetByRole(AriaRole.Spinbutton);
        var post = desk.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Post staged corrections", Exact = true });
        var receipt = desk.Page.GetByRole(AriaRole.Status, new PageGetByRoleOptions { Name = "Approval status", Exact = true });

        await grid.GetByRole(AriaRole.Gridcell, new LocatorGetByRoleOptions { Name = "3", Exact = true }).DblClickAsync();
        await units.PressAsync("ControlOrMeta+a");
        await units.PressAsync("7");
        await units.PressAsync("Enter");
        await Expect(units).ToBeVisibleAsync();
        await units.PressAsync("ControlOrMeta+a");
        await units.PressAsync("8");
        await units.PressAsync("Enter");
        var refusal = await desk.Arm(CompositionGate.Answer, CareEndpoints.GridChargeCorrections);
        await post.ClickAsync();
        var pending = await refusal.Held();
        await Expect(desk.Page.Locator("#approval-roster")).ToHaveAttributeAsync("aria-busy", "true");
        await Expect(grid).ToBeHiddenAsync();
        await pending.Release();

        await Expect(receipt).ToHaveTextAsync("Billing returned this batch");
        await Expect(desk.Page.GetByText("One approval can post up to 12 units across its changed charges.", new PageGetByTextOptions { Exact = true })).ToBeVisibleAsync();
        await Expect(grid.GetByRole(AriaRole.Gridcell, new LocatorGetByRoleOptions { Name = "8", Exact = true })).ToBeVisibleAsync();

        await grid.GetByRole(AriaRole.Gridcell, new LocatorGetByRoleOptions { Name = "7", Exact = true }).DblClickAsync();
        await units.PressAsync("ControlOrMeta+a");
        await units.PressAsync("5");
        await units.PressAsync("Enter");
        await Expect(units).ToBeVisibleAsync();
        await units.PressAsync("ControlOrMeta+a");
        await units.PressAsync("6");
        await units.PressAsync("Enter");
        await post.ClickAsync();

        await Expect(receipt).ToHaveTextAsync("Posted 2 corrections · 11 units");
        await Expect(grid.GetByRole(AriaRole.Gridcell, new LocatorGetByRoleOptions { Name = "5", Exact = true })).ToBeVisibleAsync();
        await post.ClickAsync();
        await Expect(desk.Page.GetByText("Edit at least one service charge.", new PageGetByTextOptions { Exact = true })).ToBeVisibleAsync();
    }
}
