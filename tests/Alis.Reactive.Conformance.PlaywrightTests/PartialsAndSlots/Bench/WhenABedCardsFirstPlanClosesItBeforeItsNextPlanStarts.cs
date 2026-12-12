using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.PartialsAndSlots;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenABedCardsFirstPlanClosesItBeforeItsNextPlanStarts(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M9_F2.M9_X63003_0)]
    public async Task the_call_desk_starts_no_handler_and_a_later_call_reaches_none()
    {
        var closed = await NewWorld();
        await closed.Page.GotoAsync(BenchPages.PluginsBedWatch);
        await closed.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Open the bed card with its call desk", Exact = true }).ClickAsync();
        await Expect(closed.Page.Locator("#card-log")).ToHaveTextAsync("7");
        await Expect(closed.Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions { Name = "Bed card", Exact = true })).ToHaveCountAsync(0);
        await closed.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Call the ward", Exact = true }).ClickAsync();
        await Expect(closed.Page.Locator("#card-call")).ToHaveTextAsync("");
        await Expect(closed.Page.Locator("#call-desk")).ToHaveTextAsync("");
        Assert.That(closed.ConsoleErrors, Is.Empty);

        var open = await NewWorld();
        await open.Page.GotoAsync(BenchPages.PluginsBedWatchLettingGoLate);
        await open.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Open the bed card with its call desk", Exact = true }).ClickAsync();
        await Expect(open.Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions { Name = "Bed card", Exact = true })).ToBeVisibleAsync();
        await open.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Call the ward", Exact = true }).ClickAsync();
        await Expect(open.Page.Locator("#call-desk")).ToHaveTextAsync("The call desk heard the call");
    }
}
