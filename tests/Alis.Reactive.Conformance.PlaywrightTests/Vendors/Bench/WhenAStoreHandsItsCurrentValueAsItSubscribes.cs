using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.Vendors;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenAStoreHandsItsCurrentValueAsItSubscribes(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M12_F1.M12_X50003_0)]
    public async Task the_handler_runs_on_the_value_the_subscribe_handed_and_on_each_later_raise()
    {
        var desk = await NewWorld();
        await desk.Page.GotoAsync(BenchPages.PluginsFreedBeds);
        await Expect(desk.Page.Locator("#bed-freed")).ToHaveTextAsync("7");
        await desk.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Free bed 4", Exact = true }).ClickAsync();
        await Expect(desk.Page.Locator("#bed-freed")).ToHaveTextAsync("4");

        var log = await NewWorld();
        await log.Page.GotoAsync(BenchPages.PluginsShiftLog);
        await log.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Free bed 4", Exact = true }).ClickAsync();
        await Expect(log.Page.Locator("#bed-freed")).ToHaveTextAsync("4");
    }
}
