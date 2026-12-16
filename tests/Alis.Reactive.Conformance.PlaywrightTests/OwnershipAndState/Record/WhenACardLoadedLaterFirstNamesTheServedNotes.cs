using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.OwnershipAndState;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenACardLoadedLaterFirstNamesTheServedNotes(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M18_F1.M18_X46003_0)]
    public async Task the_notes_stay_held_after_the_card_leaves_and_the_step_that_writes_over_them_stops()
    {
        var served = await NewWorld();
        await served.Page.GotoAsync(CarePages.HandbackDeskWithALateCard);
        await served.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Bring the card", Exact = true }).ClickAsync();
        await Expect(served.Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions { Name = "Night card", Exact = true })).ToBeVisibleAsync();
        await served.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Hand back the card", Exact = true }).ClickAsync();
        await Expect(served.Page.Locator("#handback-left")).ToHaveTextAsync("0");
        await served.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Replace the notes", Exact = true }).ClickAsync();
        await Expect(served.Page.Locator("#handback-status")).ToHaveTextAsync("Replacing the notes");
        await Expect(served.Page.GetByRole(AriaRole.Region, new PageGetByRoleOptions { Name = "Notes", Exact = true })).ToHaveTextAsync("Ada slept through the night.");
        Assert.That(served.ConsoleErrors, Is.EqualTo(new[] { "The step sets the content of an element that is or holds the slot 'handback-notes', which a live plan names or whose content has a live owner, so what the slot loaded would keep running under content it no longer shows. Write the content into an element beside the slot." }));

        var empty = await NewWorld();
        await empty.Page.GotoAsync(CarePages.HandbackDeskWithALateCardAndNoNotes);
        await empty.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Bring the card", Exact = true }).ClickAsync();
        await Expect(empty.Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions { Name = "Night card", Exact = true })).ToBeVisibleAsync();
        await empty.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Hand back the card", Exact = true }).ClickAsync();
        await Expect(empty.Page.Locator("#handback-left")).ToHaveTextAsync("0");
        await empty.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Replace the notes", Exact = true }).ClickAsync();
        await Expect(empty.Page.GetByRole(AriaRole.Region, new PageGetByRoleOptions { Name = "Notes", Exact = true })).ToHaveTextAsync("No notes tonight");
        await Expect(empty.Page.Locator("#handback-status")).ToHaveTextAsync("Notes replaced");
        Assert.That(empty.ConsoleErrors, Is.Empty);
    }
}
