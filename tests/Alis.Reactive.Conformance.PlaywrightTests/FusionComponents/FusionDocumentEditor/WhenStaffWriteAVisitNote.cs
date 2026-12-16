using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.FusionComponents;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenStaffWriteAVisitNote(string host) : FusionFixture(host)
{
    [Test]
    [FailsFor(Promises.M21_F75006.M21_X75006_0)]
    public async Task the_page_shows_the_note_was_edited()
    {
        var care = await NewWorld();
        await care.Page.GotoAsync(CarePages.VisitNote);
        await Expect(care.Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions { Name = "Visit note", Exact = true })).ToBeVisibleAsync();
        var state = care.Page.GetByRole(AriaRole.Status, new PageGetByRoleOptions { Name = "Note state", Exact = true });
        await Expect(state).ToHaveTextAsync("Unchanged");

        await care.Page.Locator("#visit-note").ClickAsync(new LocatorClickOptions { Position = new Position { X = 300, Y = 120 } });
        await care.Page.Keyboard.PressAsync("R");

        await Expect(state).ToHaveTextAsync("Edited");
    }
}
