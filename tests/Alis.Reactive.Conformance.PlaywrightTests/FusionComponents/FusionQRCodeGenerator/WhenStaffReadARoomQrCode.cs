using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.FusionComponents;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenStaffReadARoomQrCode(string host) : FusionFixture(host)
{
    [Test]
    [FailsFor(Promises.M21_F63.M21_X70011_0)]
    public async Task the_qr_code_holds_the_views_text_and_a_step_reads_it_at_its_id()
    {
        var world = await NewWorld();
        await world.Page.GotoAsync(CarePages.RoomQrCode);
        await Expect(world.Page.Locator("#room-qr")).ToHaveTextAsync("-");
        await world.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Read code", Exact = true }).ClickAsync();

        await Expect(world.Page.Locator("#room-qr")).ToHaveTextAsync("Room 12, Rose wing");
    }
}
