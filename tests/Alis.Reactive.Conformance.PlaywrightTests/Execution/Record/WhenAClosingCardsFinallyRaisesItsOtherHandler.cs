using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.Execution;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenAClosingCardsFinallyRaisesItsOtherHandler(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M17_F1.M17_X57002_0)]
    public async Task the_other_handler_of_the_closing_card_begins_no_run()
    {
        var closed = await NewWorld();
        await closed.Page.GotoAsync(CarePages.BedCardThatNotesItsRefresh);
        await closed.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Open the bed card", Exact = true }).ClickAsync();
        await Expect(closed.Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions { Name = "Bed 4", Exact = true })).ToBeVisibleAsync();
        var desk = await closed.Arm(CompositionGate.Answer, CareEndpoints.BedCardDesk);
        await closed.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Refresh the card", Exact = true }).ClickAsync();
        var held = await desk.Held();
        await closed.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Close the bed card", Exact = true }).ClickAsync();
        await Expect(closed.Page.Locator("#card-log")).ToHaveTextAsync("refresh 1 finally 1");
        await Expect(closed.Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions { Name = "Bed 4", Exact = true })).ToHaveCountAsync(0);
        await Expect(closed.Page.Locator("#bed-status")).ToHaveTextAsync("Open");
        await held.Release();
        await Expect(closed.Page.Locator("#bed-status")).ToHaveTextAsync("Open");

        var answered = await NewWorld();
        await answered.Page.GotoAsync(CarePages.BedCardThatNotesItsRefresh);
        await answered.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Open the bed card", Exact = true }).ClickAsync();
        await Expect(answered.Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions { Name = "Bed 4", Exact = true })).ToBeVisibleAsync();
        var answer = await answered.Arm(CompositionGate.Answer, CareEndpoints.BedCardDesk);
        await answered.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Refresh the card", Exact = true }).ClickAsync();
        await (await answer.Held()).Release();
        await Expect(answered.Page.Locator("#card-log")).ToHaveTextAsync("refresh 1 answered 1 finally 1");
        await Expect(answered.Page.Locator("#bed-status")).ToHaveTextAsync("Refreshed");
    }
}
