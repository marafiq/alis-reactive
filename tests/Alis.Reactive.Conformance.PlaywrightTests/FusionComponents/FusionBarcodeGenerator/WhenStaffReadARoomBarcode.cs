using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.FusionComponents;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenStaffReadARoomBarcode(string host) : FusionFixture(host)
{
    [Test]
    [FailsFor(Promises.M21_F62.M21_X70010_0)]
    public async Task the_barcode_holds_the_views_code_and_a_step_reads_it_at_its_id()
    {
        var world = await NewWorld();
        await world.Page.GotoAsync(CarePages.RoomBarcode);
        await Expect(world.Page.Locator("#room-code")).ToHaveTextAsync("-");
        await world.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Read code", Exact = true }).ClickAsync();

        await Expect(world.Page.Locator("#room-code")).ToHaveTextAsync("ROOM12");
    }
}
