using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.Elements;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenAStepWritesOverNotesTheServerRendered(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M5_F1.X12_12_5)]
    public async Task the_step_stops_and_the_notes_stay_after_the_only_card_that_named_them_is_handed_back()
    {
        var served = await NewWorld();
        await served.Page.GotoAsync(CarePages.HandbackDesk);
        await served.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Hand back the card", Exact = true }).ClickAsync();
        await Expect(served.Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions { Name = "Night card", Exact = true })).ToBeHiddenAsync();
        await served.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Replace the notes", Exact = true }).ClickAsync();
        await Expect(served.Page.Locator("#handback-status")).ToHaveTextAsync("Replacing the notes");
        await Expect(served.Page.GetByRole(AriaRole.Region, new PageGetByRoleOptions { Name = "Notes", Exact = true })).ToHaveTextAsync("Ada slept through the night.");
        Assert.That(served.ConsoleErrors, Is.EqualTo(new[] { "The step sets the content of an element that is or holds the slot 'handback-notes', which a live plan names or whose content has a live owner, so what the slot loaded would keep running under content it no longer shows. Write the content into an element beside the slot." }));

        var empty = await NewWorld();
        await empty.Page.GotoAsync(CarePages.HandbackDeskWithNoNotes);
        await empty.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Hand back the card", Exact = true }).ClickAsync();
        await Expect(empty.Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions { Name = "Night card", Exact = true })).ToBeHiddenAsync();
        await empty.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Replace the notes", Exact = true }).ClickAsync();
        await Expect(empty.Page.GetByRole(AriaRole.Region, new PageGetByRoleOptions { Name = "Notes", Exact = true })).ToHaveTextAsync("No notes tonight");
        await Expect(empty.Page.Locator("#handback-status")).ToHaveTextAsync("Notes replaced");
        Assert.That(empty.ConsoleErrors, Is.Empty);
    }
}
