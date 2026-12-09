using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.PartialsAndSlots;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenACardsCustomElementUnloadsItsSlotAsItArrives(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M9_F2.M9_X63002_0)]
    public async Task the_card_starts_no_handler_and_a_later_call_reaches_none()
    {
        var recalled = await NewWorld();
        await recalled.Page.GotoAsync(CarePages.RadioDesk);
        await recalled.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Open the desk card recalled on arrival", Exact = true }).ClickAsync();
        await Expect(recalled.Page.Locator("#desk-status")).ToHaveTextAsync("Recalled");
        await Expect(recalled.Page.GetByRole(AriaRole.Region, new PageGetByRoleOptions { Name = "Desk card", Exact = true })).ToBeEmptyAsync();
        await recalled.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Call the ward", Exact = true }).ClickAsync();
        await Expect(recalled.Page.Locator("#desk-call")).ToHaveTextAsync("Called");
        await Expect(recalled.Page.Locator("#card-heard")).ToHaveTextAsync("");
        Assert.That(recalled.ConsoleErrors, Is.Empty);

        var open = await NewWorld();
        await open.Page.GotoAsync(CarePages.RadioDesk);
        await open.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Open the desk card", Exact = true }).ClickAsync();
        await Expect(open.Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions { Name = "Night desk", Exact = true })).ToBeVisibleAsync();
        await open.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Call the ward", Exact = true }).ClickAsync();
        await Expect(open.Page.Locator("#card-heard")).ToHaveTextAsync("The desk card heard the call");
        await Expect(open.Page.Locator("#desk-call")).ToHaveTextAsync("Called");
        Assert.That(open.ConsoleErrors, Is.Empty);
    }
}
