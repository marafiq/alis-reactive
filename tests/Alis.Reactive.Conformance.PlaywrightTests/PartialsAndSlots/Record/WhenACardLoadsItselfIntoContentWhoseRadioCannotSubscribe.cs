using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.PartialsAndSlots;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenACardLoadsItselfIntoContentWhoseRadioCannotSubscribe(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M9_F2.M9_X272_0)]
    public async Task the_new_card_starts_its_other_handlers_and_the_handler_on_the_radio_is_reported_as_not_started()
    {
        var stuck = await NewWorld();
        await stuck.Page.GotoAsync(CarePages.CheckRoundWithAStuckRadio);
        await stuck.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Open the card", Exact = true }).ClickAsync();
        await stuck.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Start the round", Exact = true }).ClickAsync();
        await Expect(stuck.Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions { Name = "Round of Ada Hart in progress", Exact = true })).ToBeVisibleAsync();
        await stuck.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Check", Exact = true }).ClickAsync();
        await Expect(stuck.Page.Locator("#round-checks")).ToHaveTextAsync("1");
        Assert.That(stuck.ConsoleErrors, Is.EqualTo(new[] { "The handler of 'call' on the plugin 'card-radio' did not start: The card radio is stuck, so it hears no 'call'." }));

        var clean = await NewWorld();
        await clean.Page.GotoAsync(CarePages.CheckRound);
        await clean.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Open the card", Exact = true }).ClickAsync();
        await clean.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Start the round", Exact = true }).ClickAsync();
        await Expect(clean.Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions { Name = "Round of Ada Hart in progress", Exact = true })).ToBeVisibleAsync();
        await clean.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Check", Exact = true }).ClickAsync();
        await clean.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Call the ward", Exact = true }).ClickAsync();
        await Expect(clean.Page.Locator("#round-checks")).ToHaveTextAsync("1");
        await Expect(clean.Page.Locator("#round-call")).ToHaveTextAsync("Called");
        Assert.That(clean.ConsoleErrors, Is.Empty);
    }
}
