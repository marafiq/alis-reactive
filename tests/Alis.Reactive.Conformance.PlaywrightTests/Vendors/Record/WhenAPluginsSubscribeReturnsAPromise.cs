using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.Vendors;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenAPluginsSubscribeReturnsAPromise(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M12_F1.M12_X50001_0)]
    public async Task the_handler_does_not_start_and_the_console_names_the_method_that_returned_a_promise()
    {
        var late = await NewWorld();
        await late.Page.GotoAsync(CarePages.RadioDeskWithALateRadio);
        await late.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Open the desk card", Exact = true }).ClickAsync();
        await Expect(late.Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions { Name = "Night desk", Exact = true })).ToBeVisibleAsync();
        await late.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Count", Exact = true }).ClickAsync();
        await Expect(late.Page.Locator("#desk-tally")).ToHaveTextAsync("1");
        Assert.That(late.ConsoleErrors, Is.EqualTo(new[] { "The handler of 'call' on the plugin 'card-radio' did not start: The method 'on' returned a promise, so the listener it adds is not in place when it returns; a method pair adds its listener before it returns." }));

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
