using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.FusionComponents;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenANurseAsksToRewordANote(string host) : FusionFixture(host)
{
    [Test]
    [FailsFor(Promises.M21_F73004.M21_X73004_0)]
    public async Task the_note_shows_the_prompt_the_nurse_asked()
    {
        var note = await NewWorld();
        await note.Page.GotoAsync(CarePages.NoteRewording);
        await Expect(note.Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions { Name = "Note rewording", Exact = true })).ToBeVisibleAsync();
        var asked = note.Page.GetByRole(AriaRole.Status, new PageGetByRoleOptions { Name = "Last prompt", Exact = true });
        await Expect(asked).ToHaveTextAsync("Nothing asked");

        await note.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Reword the note", Exact = true }).ClickAsync();
        await note.Page.GetByRole(AriaRole.Textbox).PressSequentiallyAsync("Make it formal");
        await note.Page.Keyboard.PressAsync("Enter");

        await Expect(asked).ToHaveTextAsync("Make it formal");
    }
}
