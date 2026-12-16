using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.FusionComponents;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenAGridSearchesAColumnByItsMember(string host) : FusionFixture(host)
{
    [Test]
    [FailsFor(Promises.M21_F23.M21_X52005_0)]
    public async Task the_grid_shows_the_rows_whose_room_holds_the_key()
    {
        var wing = await NewWorld();
        await wing.Page.GotoAsync(CarePages.RoomBedsOfAWing);

        await Expect(wing.Page.GetByRole(AriaRole.Gridcell)).ToHaveTextAsync(new[] { "East 1", "East", "East 2", "East" });
    }
}
