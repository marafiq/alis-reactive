using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.FusionComponents;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenStaffWriteInTheCarePlanDocument(string host) : FusionFixture(host)
{
    [Test]
    [FailsFor(Promises.M21_F75005.M21_X75005_0)]
    public async Task the_page_shows_the_plan_was_edited()
    {
        var care = await NewWorld();
        await care.Page.GotoAsync(CarePages.CarePlanDocument);
        await Expect(care.Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions { Name = "Care plan document", Exact = true })).ToBeVisibleAsync();
        var state = care.Page.GetByRole(AriaRole.Status, new PageGetByRoleOptions { Name = "Plan state", Exact = true });
        await Expect(state).ToHaveTextAsync("Unchanged");

        await care.Page.Locator("#care-plan-document").ClickAsync(new LocatorClickOptions { Position = new Position { X = 300, Y = 220 } });
        await care.Page.Keyboard.PressAsync("R");

        await Expect(state).ToHaveTextAsync("Edited");
    }
}
