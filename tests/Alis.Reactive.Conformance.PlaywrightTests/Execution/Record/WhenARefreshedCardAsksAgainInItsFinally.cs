using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.Execution;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenARefreshedCardAsksAgainInItsFinally(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M17_F1.M17_X45003_0)]
    public async Task only_the_round_its_finally_raised_begins()
    {
        var again = await NewWorld();
        await again.Page.GotoAsync(CarePages.BedCardThatAsksAgain);
        await again.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Open the bed card", Exact = true }).ClickAsync();
        await Expect(again.Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions { Name = "Bed 4", Exact = true })).ToBeVisibleAsync();
        var desk = await again.Arm(CompositionGate.Answer, CareEndpoints.BedCardDesk);
        await again.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Refresh the card", Exact = true }).ClickAsync();
        var held = await desk.Held();
        await again.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Refresh the card again", Exact = true }).ClickAsync();
        await Expect(again.Page.Locator("#card-log")).ToHaveTextAsync("refresh 1 finally 1 refresh 3 answered 3 finally 3");
        Assert.That(again.SentTo(CareEndpoints.BedCardDesk), Is.EqualTo(2));
        await held.Release();

        var once = await NewWorld();
        await once.Page.GotoAsync(CarePages.BedCardThatAsksAgain);
        await once.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Open the bed card", Exact = true }).ClickAsync();
        await Expect(once.Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions { Name = "Bed 4", Exact = true })).ToBeVisibleAsync();
        var answer = await once.Arm(CompositionGate.Answer, CareEndpoints.BedCardDesk);
        await once.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Refresh the card", Exact = true }).ClickAsync();
        await (await answer.Held()).Release();
        await Expect(once.Page.Locator("#card-log")).ToHaveTextAsync("refresh 1 answered 1 finally 1 refresh 3 answered 3 finally 3");
    }
}
