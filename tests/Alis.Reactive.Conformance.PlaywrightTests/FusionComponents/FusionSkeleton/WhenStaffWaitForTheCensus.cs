using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.FusionComponents;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenStaffWaitForTheCensus(string host) : FusionFixture(host)
{
    [Test]
    [FailsFor(Promises.M21_F66.M21_X70014_0)]
    public async Task the_placeholder_holds_the_views_label_and_a_step_reads_it_at_its_id()
    {
        var world = await NewWorld();
        await world.Page.GotoAsync(CarePages.CensusLoading);
        await Expect(world.Page.Locator("#census-status")).ToHaveTextAsync("-");
        await world.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Read status", Exact = true }).ClickAsync();

        await Expect(world.Page.Locator("#census-status")).ToHaveTextAsync("Loading the census");
    }
}
