using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.FusionComponents;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenLaundryStaffPrintScaleSlips(string host) : FusionFixture(host)
{
    [Test]
    [FailsFor(Promises.M21_F32.M21_X1619_0)]
    public async Task leaving_a_scale_column_width_unspecified_keeps_the_selected_print_width()
    {
        var narrow = await NewWorld();
        await narrow.Page.GotoAsync(CarePages.LinenScaleSheet);
        await narrow.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Print narrow Arabic column", Exact = true }).ClickAsync();
        await narrow.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Keep narrow width", Exact = true }).ClickAsync();
        await Expect(narrow.Page.GetByText("Scale Kilograms", new PageGetByTextOptions { Exact = true })).ToHaveAttributeAsync("style", "width: 180px;");

        var wide = await NewWorld();
        await wide.Page.GotoAsync(CarePages.LinenScaleSheet);
        await wide.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Print standard column", Exact = true }).ClickAsync();
        await wide.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Keep standard width", Exact = true }).ClickAsync();
        await Expect(wide.Page.GetByText("Scale Kilograms", new PageGetByTextOptions { Exact = true })).ToHaveAttributeAsync("style", "width: 75%;");
    }

    [Test]
    [FailsFor(Promises.M21_F32.M21_X1621_0)]
    public async Task community_and_ward_scales_use_their_selected_weighing_instructions()
    {
        var ward = await NewWorld();
        await ward.Page.GotoAsync(CarePages.LinenScaleSheet);
        await ward.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Use ward instructions", Exact = true }).ClickAsync();
        await Expect(ward.Page.GetByRole(AriaRole.Spinbutton)).ToHaveAttributeAsync("placeholder", "Weigh without the cart");
        await Expect(ward.Page.GetByRole(AriaRole.Status, new PageGetByRoleOptions { Name = "Weighing instructions", Exact = true })).ToHaveTextAsync("Ward weighing instructions");

        var community = await NewWorld();
        await community.Page.GotoAsync(CarePages.LinenScaleSheet);
        await community.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Use ward instructions", Exact = true }).ClickAsync();
        await community.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Use community language", Exact = true }).ClickAsync();
        await Expect(community.Page.GetByRole(AriaRole.Spinbutton)).ToHaveAttributeAsync("placeholder", "Weight to record");
        await Expect(community.Page.GetByRole(AriaRole.Status, new PageGetByRoleOptions { Name = "Weighing instructions", Exact = true })).ToHaveTextAsync("Community weighing instructions");
    }

    [Test]
    [FailsFor(Promises.M21_F32.M21_X1622_0)]
    public async Task the_printed_guide_distinguishes_no_local_wording_from_suppressed_wording()
    {
        var handbook = await NewWorld();
        await handbook.Page.GotoAsync(CarePages.LinenScaleSheet);
        await handbook.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Remove local wording", Exact = true }).ClickAsync();
        await Expect(handbook.Page.GetByRole(AriaRole.Status, new PageGetByRoleOptions { Name = "Weighing guide", Exact = true })).ToHaveTextAsync("Use the ward weighing handbook");

        var diagram = await NewWorld();
        await diagram.Page.GotoAsync(CarePages.LinenScaleSheet);
        await diagram.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Suppress wording", Exact = true }).ClickAsync();
        await Expect(diagram.Page.GetByRole(AriaRole.Status, new PageGetByRoleOptions { Name = "Weighing guide", Exact = true })).ToHaveTextAsync("Use the scale diagram");
    }

    [Test]
    [FailsFor(Promises.M21_F32.M21_X1625_0)]
    public async Task signed_returns_carry_the_zero_or_missing_count_through_the_native_form()
    {
        var empty = await NewWorld();
        await empty.Page.GotoAsync(CarePages.LinenStocktake);
        await empty.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Record empty cart", Exact = true }).ClickAsync();
        await empty.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Sign stocktake return", Exact = true }).ClickAsync();
        await Expect(empty.Page.GetByRole(AriaRole.Status, new PageGetByRoleOptions { Name = "Signed return", Exact = true })).ToHaveTextAsync("Signed empty cart");

        var pending = await NewWorld();
        await pending.Page.GotoAsync(CarePages.LinenStocktake);
        await pending.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Mark count outstanding", Exact = true }).ClickAsync();
        await pending.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Sign stocktake return", Exact = true }).ClickAsync();
        await Expect(pending.Page.GetByRole(AriaRole.Status, new PageGetByRoleOptions { Name = "Signed return", Exact = true })).ToHaveTextAsync("Signed tally awaiting count");
    }

    [Test]
    [FailsFor(Promises.M21_F32.M21_X1626_0)]
    public async Task a_standard_return_opens_at_the_recorded_fractional_amount_or_blank()
    {
        var counted = await NewWorld();
        await counted.Page.GotoAsync(CarePages.LinenRecordedWeight);
        await Expect(counted.Page.GetByRole(AriaRole.Spinbutton)).ToHaveValueAsync("12.50");

        var newReturn = await NewWorld();
        await newReturn.Page.GotoAsync(CarePages.LinenUnrecordedWeight);
        await Expect(newReturn.Page.GetByRole(AriaRole.Spinbutton)).ToHaveValueAsync("");
    }
}
