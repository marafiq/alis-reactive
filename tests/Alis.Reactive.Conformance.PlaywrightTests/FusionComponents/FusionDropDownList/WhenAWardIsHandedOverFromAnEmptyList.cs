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
        var handover = review.Page.GetByRole(AriaRole.Combobox).Filter(new LocatorFilterOptions { Has = review.Page.GetByLabel("Ward handover", new PageGetByLabelOptions { Exact = true }) });
        await handover.PressAsync("Home");
        await Expect(review.Page.Locator("#handover-to")).ToHaveTextAsync("Maple");
        await handover.PressAsync("End");
        await Expect(review.Page.Locator("#handover-to")).ToHaveTextAsync("Cedar");
        await Expect(review.Page.Locator("#handover-from")).ToHaveTextAsync("Maple");
    }
}
