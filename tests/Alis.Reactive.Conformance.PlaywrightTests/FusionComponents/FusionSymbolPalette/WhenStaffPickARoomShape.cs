using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.FusionComponents;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenStaffPickARoomShape(string host) : FusionFixture(host)
{
    [Test]
    [FailsFor(Promises.M21_F75002.M21_X75002_0)]
    public async Task the_page_names_the_room_shape_staff_picked()
    {
        var rooms = await NewWorld();
        await rooms.Page.GotoAsync(CarePages.RoomShapes);
        await Expect(rooms.Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions { Name = "Room shapes", Exact = true })).ToBeVisibleAsync();
        var picked = rooms.Page.GetByRole(AriaRole.Status, new PageGetByRoleOptions { Name = "Picked room", Exact = true });
        await Expect(picked).ToHaveTextAsync("None");

        await rooms.Page.Locator("#bedroom_container").ClickAsync();

        await Expect(picked).ToHaveTextAsync("bedroom");
    }
}
