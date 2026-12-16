using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.Execution;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenARefreshedCardClosesItselfInItsFinally(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M17_F1.M17_X45002_0)]
    public async Task the_refresh_raised_again_while_it_waited_begins_nothing_once_its_finally_closed_the_card()
    {
        var again = await NewWorld();
        await again.Page.GotoAsync(CarePages.BedCardThatClosesAfterItsRefresh);
        await again.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Open the bed card", Exact = true }).ClickAsync();
        await Expect(again.Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions { Name = "Bed 4", Exact = true })).ToBeVisibleAsync();
        var desk = await again.Arm(CompositionGate.Answer, CareEndpoints.BedCardDesk);
        await again.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Refresh the card", Exact = true }).ClickAsync();
        var held = await desk.Held();
        await again.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Refresh the card again", Exact = true }).ClickAsync();
        await Expect(again.Page.Locator("#card-log")).ToHaveTextAsync("refresh 1 finally 1");
        await Expect(again.Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions { Name = "Bed 4", Exact = true })).ToHaveCountAsync(0);
        Assert.That(again.SentTo(CareEndpoints.BedCardDesk), Is.EqualTo(1));
        await held.Release();

        var once = await NewWorld();
        await once.Page.GotoAsync(CarePages.BedCardThatClosesAfterItsRefresh);
        await once.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Open the bed card", Exact = true }).ClickAsync();
        await Expect(once.Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions { Name = "Bed 4", Exact = true })).ToBeVisibleAsync();
        var answer = await once.Arm(CompositionGate.Answer, CareEndpoints.BedCardDesk);
        await once.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Refresh the card", Exact = true }).ClickAsync();
        await (await answer.Held()).Release();
        await Expect(once.Page.Locator("#card-log")).ToHaveTextAsync("refresh 1 answered 1 finally 1");
    }
}
