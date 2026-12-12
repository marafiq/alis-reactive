using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.OwnershipAndState;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenAnElementsIdIsASlotsObjectId(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M18_F1.M18_X46005_0)]
    public async Task the_slot_unloads_and_the_element_takes_its_own_text()
    {
        var clearing = await NewWorld();
        await clearing.Page.GotoAsync(CarePages.HandbackDeskWithAClearing);
        await Expect(clearing.Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions { Name = "Night card", Exact = true })).ToBeVisibleAsync();
        await clearing.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Clear the desk", Exact = true }).ClickAsync();
        await Expect(clearing.Page.GetByLabel("Desk clearing", new PageGetByLabelOptions { Exact = true })).ToHaveTextAsync("Desk cleared");
        await Expect(clearing.Page.GetByRole(AriaRole.Region, new PageGetByRoleOptions { Name = "Card", Exact = true })).ToBeEmptyAsync();
        Assert.That(clearing.ConsoleErrors, Is.Empty);

        var desk = await NewWorld();
        await desk.Page.GotoAsync(CarePages.HandbackDesk);
        await desk.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Hand back the card", Exact = true }).ClickAsync();
        await Expect(desk.Page.Locator("#handback-left")).ToHaveTextAsync("0");
        await Expect(desk.Page.GetByRole(AriaRole.Region, new PageGetByRoleOptions { Name = "Card", Exact = true })).ToBeEmptyAsync();
        Assert.That(desk.ConsoleErrors, Is.Empty);
    }
}
