using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.Vendors;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenAPluginsSubscribeThrowsAfterItRegisters(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M12_F1.X12_20_0)]
    public async Task the_cards_other_handlers_start_and_the_console_names_the_handler_and_the_value_thrown()
    {
        var jammed = await NewWorld();
        await jammed.Page.GotoAsync(CarePages.RadioDeskWithAJammedRadio);
        await jammed.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Open the desk card", Exact = true }).ClickAsync();
        await Expect(jammed.Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions { Name = "Night desk", Exact = true })).ToBeVisibleAsync();
        await jammed.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Count", Exact = true }).ClickAsync();
        await Expect(jammed.Page.Locator("#desk-tally")).ToHaveTextAsync("1");
        Assert.That(jammed.ConsoleErrors, Is.EqualTo(new[] { "The handler of 'call' on the plugin 'card-radio' did not start: The card radio jammed as it tuned to 'call'." }));

        var clear = await NewWorld();
        await clear.Page.GotoAsync(CarePages.RadioDesk);
        await clear.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Open the desk card", Exact = true }).ClickAsync();
        await Expect(clear.Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions { Name = "Night desk", Exact = true })).ToBeVisibleAsync();
        await clear.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Count", Exact = true }).ClickAsync();
        await Expect(clear.Page.Locator("#desk-tally")).ToHaveTextAsync("1");
        await clear.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Call the ward", Exact = true }).ClickAsync();
        await Expect(clear.Page.Locator("#card-heard")).ToHaveTextAsync("The desk card heard the call");
        Assert.That(clear.ConsoleErrors, Is.Empty);
    }
}
