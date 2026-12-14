using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.FusionComponents;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenStaffReviewWardPlacements(string host) : FusionFixture(host)
{
    [Test]
    [FailsFor(Promises.M21_F20.M21_X1818_0)]
    public async Task the_round_finds_a_destination_by_position_name_or_referral()
    {
        var round = await NewWorld();
        await round.Page.GotoAsync(CarePages.WardPlacementReview);
        await round.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Select first stop", Exact = true }).ClickAsync();
        await round.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Review selected destination", Exact = true }).ClickAsync();
        await Expect(round.Page.Locator("#stop-label")).ToHaveTextAsync("Maple");
        await Expect(round.Page.Locator("#stop-position")).ToHaveTextAsync("First stop");
        await round.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Select last stop", Exact = true }).ClickAsync();
        await round.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Review selected destination", Exact = true }).ClickAsync();
        await Expect(round.Page.Locator("#stop-label")).ToHaveTextAsync("Cedar");
        await Expect(round.Page.Locator("#stop-position")).ToHaveTextAsync("Second stop");
        await round.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Find Maple by referral", Exact = true }).ClickAsync();
        await round.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Review selected destination", Exact = true }).ClickAsync();
        await Expect(round.Page.Locator("#stop-label")).ToHaveTextAsync("Maple");
        await Expect(round.Page.Locator("#stop-position")).ToHaveTextAsync("First stop");
        await round.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Find Cedar by name", Exact = true }).ClickAsync();
        await round.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Review selected destination", Exact = true }).ClickAsync();
        await Expect(round.Page.Locator("#stop-label")).ToHaveTextAsync("Cedar");
        await Expect(round.Page.Locator("#stop-position")).ToHaveTextAsync("Second stop");
        await round.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Leave destination open", Exact = true }).ClickAsync();
        await round.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Review selected destination", Exact = true }).ClickAsync();
        await Expect(round.Page.Locator("#stop-label")).ToHaveTextAsync("No destination.");
        await Expect(round.Page.Locator("#stop-position")).ToHaveTextAsync("No stop chosen.");
    }
}
