using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.FusionComponents;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenStaffReadTheRecordBar(string host) : FusionFixture(host)
{
    [Test]
    [FailsFor(Promises.M21_F67.M21_X70015_0)]
    public async Task the_bar_holds_the_views_colour_and_a_step_reads_it_at_its_id()
    {
        var world = await NewWorld();
        await world.Page.GotoAsync(CarePages.RecordBar);
        await Expect(world.Page.Locator("#bar-colour")).ToHaveTextAsync("-");
        await world.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Read bar colour", Exact = true }).ClickAsync();

        await Expect(world.Page.Locator("#bar-colour")).ToHaveTextAsync("Primary");
    }
}
