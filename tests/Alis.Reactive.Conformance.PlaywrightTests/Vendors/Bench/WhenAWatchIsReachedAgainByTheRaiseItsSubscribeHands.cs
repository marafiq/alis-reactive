using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.Vendors;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenAWatchIsReachedAgainByTheRaiseItsSubscribeHands(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M12_F1.M12_X57003_0)]
    public async Task the_store_is_listened_to_once()
    {
        var watched = await NewWorld();
        await watched.Page.GotoAsync(BenchPages.PluginsBedWatch);
        await watched.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Watch the beds", Exact = true }).ClickAsync();
        await Expect(watched.Page.Locator("#watch-log")).ToHaveTextAsync("7");
        await watched.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Watch the beds", Exact = true }).ClickAsync();
        await Expect(watched.Page.Locator("#watch-log")).ToHaveTextAsync("7");
        await watched.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Free bed 4", Exact = true }).ClickAsync();
        await Expect(watched.Page.Locator("#watch-log")).ToHaveTextAsync("74");
        Assert.That(watched.ConsoleErrors, Is.Empty);
    }
}
