using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.PartialsAndSlots;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenAPageHandlerUnloadsTheCardWhoseEventStartedIt(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M9_F2.M9_X271_0)]
    public async Task its_next_step_runs_once_the_card_is_released_and_a_throw_that_release_met_stops_it()
    {
        var stuck = await NewWorld();
        await stuck.Page.GotoAsync(CarePages.HandbackDeskWithAStuckRadio);
        await stuck.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Hand back the card", Exact = true }).ClickAsync();
        await Expect(stuck.Page.GetByRole(AriaRole.Region, new PageGetByRoleOptions { Name = "Card", Exact = true })).ToBeEmptyAsync();
        await Expect(stuck.Page.Locator("#handback-left")).ToHaveTextAsync("-");
        Assert.That(stuck.ConsoleErrors, Is.EqualTo(new[] { "Releasing the slot 'handback-card' threw, and every owner was released past it: the slot 'handback-card' threw while removing its listeners (The card radio is stuck, so its listener of 'call' stays.)" }));

        var clean = await NewWorld();
        await clean.Page.GotoAsync(CarePages.HandbackDesk);
        await clean.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Hand back the card", Exact = true }).ClickAsync();
        await Expect(clean.Page.Locator("#handback-left")).ToHaveTextAsync("0");
        Assert.That(clean.ConsoleErrors, Is.Empty);
    }
}
