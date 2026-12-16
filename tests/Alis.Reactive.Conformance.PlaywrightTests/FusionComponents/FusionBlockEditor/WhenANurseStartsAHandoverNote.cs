using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.FusionComponents;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenANurseStartsAHandoverNote(string host) : FusionFixture(host)
{
    [Test]
    [FailsFor(Promises.M21_F73009.M21_X73009_0)]
    public async Task the_note_shows_the_nurse_is_writing()
    {
        var note = await NewWorld();
        await note.Page.GotoAsync(CarePages.HandoverNote);
        await Expect(note.Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions { Name = "Handover note", Exact = true })).ToBeVisibleAsync();
        var state = note.Page.GetByRole(AriaRole.Status, new PageGetByRoleOptions { Name = "Note", Exact = true });
        await Expect(state).ToHaveTextAsync("Idle");

        await note.Page.GetByText("Ruth ate breakfast.", new PageGetByTextOptions { Exact = true }).ClickAsync();
        await Expect(state).ToHaveTextAsync("Writing");
    }
}
