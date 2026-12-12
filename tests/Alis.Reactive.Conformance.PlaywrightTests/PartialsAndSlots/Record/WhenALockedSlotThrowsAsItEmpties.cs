using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.PartialsAndSlots;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenALockedSlotThrowsAsItEmpties(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M9_F2.M9_X63005_0)]
    public async Task the_one_error_names_the_slot_and_keeps_the_radios_error()
    {
        var locked = await NewWorld();
        await locked.Page.GotoAsync(CarePages.RadioDeskWithALockedSlot);
        await locked.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Open the desk card", Exact = true }).ClickAsync();
        await Expect(locked.Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions { Name = "Night desk", Exact = true })).ToBeVisibleAsync();
        await locked.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Recall the desk card", Exact = true }).ClickAsync();
        await locked.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Call the ward", Exact = true }).ClickAsync();
        await Expect(locked.Page.Locator("#desk-call")).ToHaveTextAsync("Called");
        await Expect(locked.Page.Locator("#desk-status")).ToHaveTextAsync("Open");
        await Expect(locked.Page.Locator("#card-heard")).ToHaveTextAsync("");
        await Expect(locked.Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions { Name = "Night desk", Exact = true })).ToBeVisibleAsync();
        Assert.That(locked.ConsoleErrors, Is.EqualTo(new[] { "The slot 'desk-slot' threw while its content was placed: The desk is locked.; Releasing the slot 'desk-slot' threw, and every owner was released past it: the slot 'desk-slot' threw while removing its listeners (The card radio is stuck, so its listener of 'call' stays.)" }));

        var reloaded = await NewWorld();
        await reloaded.Page.GotoAsync(CarePages.RadioDeskWithALockedSlot);
        await reloaded.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Open the desk card", Exact = true }).ClickAsync();
        await Expect(reloaded.Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions { Name = "Night desk", Exact = true })).ToBeVisibleAsync();
        await reloaded.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Open the desk card", Exact = true }).ClickAsync();
        await reloaded.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Call the ward", Exact = true }).ClickAsync();
        await Expect(reloaded.Page.Locator("#card-heard")).ToHaveTextAsync("The desk card heard the call");
        Assert.That(reloaded.ConsoleErrors, Is.EqualTo(new[] { "Releasing the slot 'desk-slot' threw, and every owner was released past it: the slot 'desk-slot' threw while removing its listeners (The card radio is stuck, so its listener of 'call' stays.)" }));
    }
}
