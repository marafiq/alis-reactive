using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.FusionComponents;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenStaffBuildTheWardRound(string host) : FusionFixture(host)
{
    [Test]
    [FailsFor(Promises.M21_F20.M21_X1812_0)]
    public async Task the_referral_lookup_keeps_missing_zero_and_false_distinct()
    {
        var desk = await NewWorld();
        await desk.Page.GotoAsync(CarePages.WardRoundCatalogue);
        await desk.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Check standard referral", Exact = true }).ClickAsync();
        await Expect(desk.Page.Locator("#lookup-route")).ToHaveTextAsync("Lift team.");
        await Expect(desk.Page.Locator("#lookup-interval")).ToHaveTextAsync("Immediate transfer.");
        await Expect(desk.Page.Locator("#lookup-escort")).ToHaveTextAsync("Independent travel.");
        await desk.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Check alternate referral", Exact = true }).ClickAsync();
        await Expect(desk.Page.Locator("#lookup-route")).ToHaveTextAsync("Outdoor escort.");
        await Expect(desk.Page.Locator("#lookup-interval")).ToHaveTextAsync("Thirty minutes of notice.");
        await Expect(desk.Page.Locator("#lookup-escort")).ToHaveTextAsync("Reserve an escort.");
        await desk.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Check incomplete referral", Exact = true }).ClickAsync();
        await Expect(desk.Page.Locator("#lookup-route")).ToHaveTextAsync("Review the route.");
        await Expect(desk.Page.Locator("#lookup-interval")).ToHaveTextAsync("Review the notice.");
        await Expect(desk.Page.Locator("#lookup-escort")).ToHaveTextAsync("Review the escort.");
    }
}
