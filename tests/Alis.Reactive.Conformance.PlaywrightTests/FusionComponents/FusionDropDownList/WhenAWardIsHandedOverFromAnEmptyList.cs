using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.FusionComponents;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenAWardIsHandedOverFromAnEmptyList(string host) : FusionFixture(host)
{
    [Test]
    [FailsFor(Promises.M21_F20.M21_X53001_0)]
    public async Task the_first_choice_shows_its_ward_and_the_next_shows_the_ward_it_left()
    {
        var review = await NewWorld();
        await review.Page.GotoAsync(CarePages.WardPlacementReview);
        await review.Page.GetByRole(AriaRole.Group, new PageGetByRoleOptions { Name = "Ward handover", Exact = true }).GetByRole(AriaRole.Combobox).First.PressAsync("Home");
        await Expect(review.Page.Locator("#handover-to")).ToHaveTextAsync("Maple");
        await review.Page.GetByRole(AriaRole.Group, new PageGetByRoleOptions { Name = "Ward handover", Exact = true }).GetByRole(AriaRole.Combobox).First.PressAsync("End");
        await Expect(review.Page.Locator("#handover-to")).ToHaveTextAsync("Cedar");
        await Expect(review.Page.Locator("#handover-from")).ToHaveTextAsync("Maple");
    }
}
