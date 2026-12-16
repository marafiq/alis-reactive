using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.FusionComponents;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenANurseReadsTheHandoverNoteButton(string host) : FusionFixture(host)
{
    [Test]
    [FailsFor(Promises.M21_F53.M21_X70001_0)]
    public async Task the_note_button_shows_the_views_action_and_a_step_reads_it_at_its_id()
    {
        var world = await NewWorld();
        await world.Page.GotoAsync(CarePages.HandoverNoteButton);
        await Expect(world.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Add note" })).ToBeVisibleAsync();
        await Expect(world.Page.Locator("#note-action")).ToHaveTextAsync("-");
        await world.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Read action", Exact = true }).ClickAsync();

        await Expect(world.Page.Locator("#note-action")).ToHaveTextAsync("Add note");
    }
}
