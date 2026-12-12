using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.Vendors;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenABedCardClosesItselfOnTheBedItsStoreHands(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M12_F1.M12_X57001_0)]
    public async Task the_card_leaves_no_listener_behind_and_starts_no_later_handler()
    {
        var closed = await NewWorld();
        await closed.Page.GotoAsync(BenchPages.PluginsBedWatch);
        await closed.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Open the bed card", Exact = true }).ClickAsync();
        await Expect(closed.Page.Locator("#card-log")).ToHaveTextAsync("7");
        await Expect(closed.Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions { Name = "Bed card", Exact = true })).ToHaveCountAsync(0);
        await Expect(closed.Page.Locator("#store-listeners")).ToHaveTextAsync("0");
        await closed.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Free bed 4", Exact = true }).ClickAsync();
        await closed.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Call the ward", Exact = true }).ClickAsync();
        await Expect(closed.Page.Locator("#card-log")).ToHaveTextAsync("7");
        await Expect(closed.Page.Locator("#card-call")).ToHaveTextAsync("");
        Assert.That(closed.ConsoleErrors, Is.Empty);

        var open = await NewWorld();
        await open.Page.GotoAsync(BenchPages.PluginsBedWatchLettingGoLate);
        await open.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Open the bed card", Exact = true }).ClickAsync();
        await Expect(open.Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions { Name = "Bed card", Exact = true })).ToBeVisibleAsync();
        await open.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Call the ward", Exact = true }).ClickAsync();
        await Expect(open.Page.Locator("#card-call")).ToHaveTextAsync("The bed card heard the call");
        await Expect(open.Page.Locator("#store-listeners")).ToHaveTextAsync("2");
        await Expect(open.Page.Locator("#card-log")).ToHaveTextAsync("");
    }
}
