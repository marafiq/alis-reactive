using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.FusionComponents;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenStaffReadAWristbandCode(string host) : FusionFixture(host)
{
    [Test]
    [FailsFor(Promises.M21_F64.M21_X70012_0)]
    public async Task the_wristband_code_holds_the_views_text_and_a_step_reads_it_at_its_id()
    {
        var world = await NewWorld();
        await world.Page.GotoAsync(CarePages.WristbandCode);
        await Expect(world.Page.Locator("#wristband-read")).ToHaveTextAsync("-");
        await world.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Read code", Exact = true }).ClickAsync();

        await Expect(world.Page.Locator("#wristband-read")).ToHaveTextAsync("R12-0042");
    }
}
