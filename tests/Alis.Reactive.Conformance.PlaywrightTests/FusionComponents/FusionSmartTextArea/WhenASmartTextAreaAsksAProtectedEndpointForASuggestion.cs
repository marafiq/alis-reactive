using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.FusionComponents;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenASmartTextAreaAsksAProtectedEndpointForASuggestion(string host) : FusionFixture(host)
{
    [Test]
    [FailsFor(Promises.M21_F43.M21_X43012_0)]
    public async Task tab_writes_the_suggestion_the_protected_endpoint_answered_into_the_note()
    {
        var world = await NewWorld();
        await world.Page.GotoAsync(CarePages.SleepNote);
        var note = world.Page.GetByRole(AriaRole.Group, new PageGetByRoleOptions { Name = "Night's sleep", Exact = true }).GetByRole(AriaRole.Textbox);
        await note.PressSequentiallyAsync("Resident slept ");

        await Expect(world.Page.GetByText("through the night.", new PageGetByTextOptions { Exact = true })).ToBeVisibleAsync();
        await note.PressAsync("Tab");

        await Expect(note).ToHaveValueAsync("Resident slept through the night. ");
    }
}
