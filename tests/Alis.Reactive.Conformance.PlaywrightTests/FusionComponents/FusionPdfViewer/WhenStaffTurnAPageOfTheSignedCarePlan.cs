using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.FusionComponents;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenStaffTurnAPageOfTheSignedCarePlan(string host) : FusionFixture(host)
{
    [Test]
    [FailsFor(Promises.M21_F75007.M21_X75007_0)]
    public async Task the_page_shows_the_page_staff_turned_to()
    {
        var ward = await NewWorld();
        await ward.Page.GotoAsync(CarePages.SignedCarePlan);
        await Expect(ward.Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions { Name = "Signed care plan", Exact = true })).ToBeVisibleAsync();
        var shown = ward.Page.GetByRole(AriaRole.Status, new PageGetByRoleOptions { Name = "Page shown", Exact = true });
        var viewer = ward.Page.Locator("#signed-care-plan");
        await Expect(viewer.GetByText("of 2", new LocatorGetByTextOptions { Exact = true })).ToBeVisibleAsync();
        await Expect(shown).ToHaveTextAsync("1");

        await viewer.GetByRole(AriaRole.Button, new LocatorGetByRoleOptions { Name = "Show next page" }).ClickAsync();

        await Expect(shown).ToHaveTextAsync("2");
    }
}
