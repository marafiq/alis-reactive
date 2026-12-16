using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.FusionComponents;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenStaffRenameAResidentOnTheWardSheet(string host) : FusionFixture(host)
{
    [Test]
    [FailsFor(Promises.M21_F75004.M21_X75004_0)]
    public async Task the_page_shows_the_value_staff_saved_in_the_cell()
    {
        var ward = await NewWorld();
        await ward.Page.GotoAsync(CarePages.WardSheet);
        await Expect(ward.Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions { Name = "Ward sheet", Exact = true })).ToBeVisibleAsync();
        var saved = ward.Page.GetByRole(AriaRole.Status, new PageGetByRoleOptions { Name = "Saved cell", Exact = true });
        await Expect(saved).ToHaveTextAsync("None");
        var sheet = ward.Page.Locator("#ward-sheet");

        await sheet.GetByText("Ruth", new LocatorGetByTextOptions { Exact = true }).DblClickAsync();
        await sheet.GetByRole(AriaRole.Textbox).FillAsync("Rose");
        await ward.Page.Keyboard.PressAsync("Enter");

        await Expect(saved).ToHaveTextAsync("Rose");
    }
}
