using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.Vendors;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenACallbackPropertyCallsTheFunctionItIsAssigned(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M12_F1.M12_X65002_0)]
    public async Task the_handler_runs_on_the_value_the_assignment_handed_and_on_each_later_raise()
    {
        var board = await NewWorld();
        await board.Page.GotoAsync(BenchPages.PluginsFreedBedBoard);
        await Expect(board.Page.Locator("#bed-freed")).ToHaveTextAsync("7");
        await board.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Free bed 4", Exact = true }).ClickAsync();
        await Expect(board.Page.Locator("#bed-freed")).ToHaveTextAsync("4");

        var store = await NewWorld();
        await store.Page.GotoAsync(BenchPages.PluginsFreedBeds);
        await Expect(store.Page.Locator("#bed-freed")).ToHaveTextAsync("7");
    }
}
