using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.FusionComponents;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenAStandingIsEditedWithASelect(string host) : FusionFixture(host)
{
    [Test]
    [FailsFor(Promises.M21_F23.M21_X77001_0)]
    public async Task the_cells_select_opens_at_the_standing_the_row_holds()
    {
        var onLeave = await NewWorld();
        await onLeave.Page.GotoAsync(CarePages.StandingCorrections);
        await onLeave.Page.GetByRole(AriaRole.Gridcell, new PageGetByRoleOptions { Name = "on-leave", Exact = true }).DblClickAsync();

        await Expect(onLeave.Page.GetByRole(AriaRole.Grid).GetByRole(AriaRole.Combobox)).ToHaveValueAsync("on-leave");

        var discharged = await NewWorld();
        await discharged.Page.GotoAsync(CarePages.StandingCorrections);
        await discharged.Page.GetByRole(AriaRole.Gridcell, new PageGetByRoleOptions { Name = "Discharged", Exact = true }).DblClickAsync();

        await Expect(discharged.Page.GetByRole(AriaRole.Grid).GetByRole(AriaRole.Combobox)).ToHaveValueAsync("Discharged");
    }

    [Test]
    [FailsFor(Promises.M21_F23.M21_X77001_1)]
    public async Task the_dialogs_select_opens_at_the_standing_the_row_holds()
    {
        var onLeave = await NewWorld();
        await onLeave.Page.GotoAsync(CarePages.StandingCorrectionDialog);
        await onLeave.Page.GetByRole(AriaRole.Gridcell, new PageGetByRoleOptions { Name = "on-leave", Exact = true }).ClickAsync();
        await onLeave.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Edit", Exact = true }).ClickAsync();

        await Expect(onLeave.Page.GetByRole(AriaRole.Dialog).GetByRole(AriaRole.Combobox, new LocatorGetByRoleOptions { Name = "Standing", Exact = true })).ToHaveValueAsync("on-leave");

        var discharged = await NewWorld();
        await discharged.Page.GotoAsync(CarePages.StandingCorrectionDialog);
        await discharged.Page.GetByRole(AriaRole.Gridcell, new PageGetByRoleOptions { Name = "Discharged", Exact = true }).ClickAsync();
        await discharged.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Edit", Exact = true }).ClickAsync();

        await Expect(discharged.Page.GetByRole(AriaRole.Dialog).GetByRole(AriaRole.Combobox, new LocatorGetByRoleOptions { Name = "Standing", Exact = true })).ToHaveValueAsync("Discharged");
    }

    [Test]
    [FailsFor(Promises.M21_F23.M21_X77002_0)]
    public async Task a_select_over_a_member_the_json_writes_as_a_number_is_refused_where_the_page_renders()
    {
        var refused = await NewWorld();
        await refused.Page.GotoAsync(RefusalPages.WardBedsEditedByASelect);
        await Expect(refused.Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions
        {
            Name = "InvalidOperationException: 'w => w.Beds' is edited by a select that offers a value the plan writes as 1, which is no text, so no row's value is equal to it; "
                + "edit a member the plan writes as text, as it writes an enum whose type or member carries a JsonStringEnumConverter by its JsonConverter attribute.",
            Exact = true,
        })).ToBeVisibleAsync();

        var written = await NewWorld();
        await written.Page.GotoAsync(CarePages.StandingCorrections);
        await written.Page.GetByRole(AriaRole.Gridcell, new PageGetByRoleOptions { Name = "Discharged", Exact = true }).DblClickAsync();
        await Expect(written.Page.GetByRole(AriaRole.Grid).GetByRole(AriaRole.Combobox)).ToHaveValueAsync("Discharged");
    }
}
