using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.OwnershipAndState;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenACardLoadedLaterUnloadsTheServedNotesAndTheirPlan(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M18_F1.M18_X63004_0)]
    public async Task the_notes_bell_leaves_with_the_notes_and_a_later_ring_reaches_none()
    {
        var filed = await NewWorld();
        await filed.Page.GotoAsync(CarePages.HandbackDeskWithALateCardAndListeningNotes);
        await filed.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Bring the card", Exact = true }).ClickAsync();
        await Expect(filed.Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions { Name = "Night card", Exact = true })).ToBeVisibleAsync();
        await filed.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "File the notes", Exact = true }).ClickAsync();
        await Expect(filed.Page.GetByRole(AriaRole.Region, new PageGetByRoleOptions { Name = "Notes", Exact = true })).ToBeEmptyAsync();
        await filed.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Ring the desk", Exact = true }).ClickAsync();
        await Expect(filed.Page.Locator("#handback-desk-bell")).ToHaveTextAsync("Rang");
        await Expect(filed.Page.Locator("#handback-notes-bell")).ToHaveTextAsync("-");
        Assert.That(filed.ConsoleErrors, Is.Empty);

        var kept = await NewWorld();
        await kept.Page.GotoAsync(CarePages.HandbackDeskWithALateCardAndListeningNotes);
        await kept.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Bring the card", Exact = true }).ClickAsync();
        await Expect(kept.Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions { Name = "Night card", Exact = true })).ToBeVisibleAsync();
        await kept.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Ring the desk", Exact = true }).ClickAsync();
        await Expect(kept.Page.Locator("#handback-desk-bell")).ToHaveTextAsync("Rang");
        await Expect(kept.Page.Locator("#handback-notes-bell")).ToHaveTextAsync("The notes heard the ring");
        Assert.That(kept.ConsoleErrors, Is.Empty);
    }
}
