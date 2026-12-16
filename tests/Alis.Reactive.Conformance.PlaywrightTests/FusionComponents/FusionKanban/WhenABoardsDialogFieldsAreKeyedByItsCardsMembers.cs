using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.FusionComponents;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenABoardsDialogFieldsAreKeyedByItsCardsMembers(string host) : FusionFixture(host)
{
    [Test]
    [FailsFor(Promises.M21_F26.M21_X28003_0)]
    public async Task the_dialog_opened_on_a_card_shows_each_field_with_the_value_the_card_holds()
    {
        var before = (await NewWorld()).Page;
        await before.GotoAsync(CarePages.StagedRoundCorrections);
        await before.GetByRole(AriaRole.Option, new PageGetByRoleOptions { Name = "Aspirin", Exact = true }).DblClickAsync();

        await Expect(before.GetByRole(AriaRole.Dialog).GetByRole(AriaRole.Row).Filter(new LocatorFilterOptions { Has = before.GetByRole(AriaRole.Cell, new PageGetByRoleOptions { Name = "Medicine", Exact = true }) }).GetByRole(AriaRole.Textbox)).ToHaveValueAsync("Aspirin");
        await Expect(before.GetByRole(AriaRole.Dialog).GetByRole(AriaRole.Row).Filter(new LocatorFilterOptions { Has = before.GetByRole(AriaRole.Cell, new PageGetByRoleOptions { Name = "stage", Exact = true }) }).GetByRole(AriaRole.Textbox)).ToHaveValueAsync("Due");

        var after = (await NewWorld()).Page;
        await after.GotoAsync(CarePages.StagedRoundCorrectionsAfterTheRound);
        await after.GetByRole(AriaRole.Option, new PageGetByRoleOptions { Name = "Aspirin", Exact = true }).DblClickAsync();

        await Expect(after.GetByRole(AriaRole.Dialog).GetByRole(AriaRole.Row).Filter(new LocatorFilterOptions { Has = after.GetByRole(AriaRole.Cell, new PageGetByRoleOptions { Name = "Medicine", Exact = true }) }).GetByRole(AriaRole.Textbox)).ToHaveValueAsync("Aspirin");
        await Expect(after.GetByRole(AriaRole.Dialog).GetByRole(AriaRole.Row).Filter(new LocatorFilterOptions { Has = after.GetByRole(AriaRole.Cell, new PageGetByRoleOptions { Name = "stage", Exact = true }) }).GetByRole(AriaRole.Textbox)).ToHaveValueAsync("Given");
    }
}
