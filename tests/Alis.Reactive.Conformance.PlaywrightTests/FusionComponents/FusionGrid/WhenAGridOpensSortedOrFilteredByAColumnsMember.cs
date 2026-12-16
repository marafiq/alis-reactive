using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.FusionComponents;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenAGridOpensSortedOrFilteredByAColumnsMember(string host) : FusionFixture(host)
{
    [Test]
    [FailsFor(Promises.M21_F23.M21_X28001_0)]
    public async Task the_grid_shows_its_rows_in_the_order_of_the_sorted_member()
    {
        var wing = await NewWorld();
        await wing.Page.GotoAsync(CarePages.RoomBedsSortedByRoom);

        await Expect(wing.Page.GetByRole(AriaRole.Gridcell)).ToHaveTextAsync(new[] { "West 1", "West", "East 2", "East", "East 1", "East" });
    }

    [Test]
    [FailsFor(Promises.M21_F23.M21_X28002_0)]
    public async Task the_grid_shows_the_rows_whose_member_passes_the_filter()
    {
        var wing = await NewWorld();
        await wing.Page.GotoAsync(CarePages.RoomBedsFilteredByRoom);

        await Expect(wing.Page.GetByRole(AriaRole.Gridcell)).ToHaveTextAsync(new[] { "East 1", "East", "East 2", "East" });
    }
}
