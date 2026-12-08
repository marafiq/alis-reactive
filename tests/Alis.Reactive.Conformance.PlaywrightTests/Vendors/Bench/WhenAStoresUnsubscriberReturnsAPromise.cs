using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.Vendors;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenAStoresUnsubscriberReturnsAPromise(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M12_F1.M12_X57004_0)]
    public async Task the_release_names_the_unsubscriber_that_returned_a_promise()
    {
        var late = await NewWorld();
        await late.Page.GotoAsync(BenchPages.PluginsBedWatchLettingGoLate);
        await late.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Open the bed card", Exact = true }).ClickAsync();
        await Expect(late.Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions { Name = "Bed card", Exact = true })).ToBeVisibleAsync();
        await late.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Close the bed card", Exact = true }).ClickAsync();
        await Expect(late.Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions { Name = "Bed card", Exact = true })).ToHaveCountAsync(0);
        const string removal = "the slot 'bed-card' threw while removing its listeners (The unsubscriber of the method 'subscribe' returned a promise, so the listener it removes is not gone when it returns; an unsubscriber removes its listener before it returns.)";
        Assert.That(late.ConsoleErrors, Is.EqualTo(new[] { "Releasing the slot 'bed-card' threw, and every owner was released past it: " + removal + "; " + removal }));

        var kept = await NewWorld();
        await kept.Page.GotoAsync(BenchPages.PluginsBedWatch);
        await kept.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Open the bed card", Exact = true }).ClickAsync();
        await Expect(kept.Page.Locator("#card-log")).ToHaveTextAsync("7");
        await Expect(kept.Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions { Name = "Bed card", Exact = true })).ToHaveCountAsync(0);
        Assert.That(kept.ConsoleErrors, Is.Empty);
    }
}
