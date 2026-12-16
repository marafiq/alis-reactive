using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.FusionComponents;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenAGridsRowsAreHandedToItsBuilder(string host) : FusionFixture(host)
{
    [Test]
    [FailsFor(Promises.M21_F2.M21_X52004_0)]
    public async Task the_column_shows_each_row_by_the_name_its_field_gives()
    {
        var rooms = await NewWorld();
        await rooms.Page.GotoAsync(CarePages.RoomBedsByTheBuilder);

        await Expect(rooms.Page.GetByRole(AriaRole.Gridcell, new PageGetByRoleOptions { Name = "East 1", Exact = true })).ToBeVisibleAsync();
        await Expect(rooms.Page.GetByRole(AriaRole.Gridcell, new PageGetByRoleOptions { Name = "East 2", Exact = true })).ToBeVisibleAsync();

        var wards = await NewWorld();
        await wards.Page.GotoAsync(CarePages.RoomBedsByTheBuilder);

        await Expect(wards.Page.GetByRole(AriaRole.Gridcell, new PageGetByRoleOptions { Name = "East", Exact = true })).ToHaveTextAsync(new[] { "East", "East" });
    }
}
