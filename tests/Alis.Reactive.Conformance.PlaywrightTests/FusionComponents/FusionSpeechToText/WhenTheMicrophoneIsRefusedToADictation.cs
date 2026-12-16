using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.FusionComponents;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenTheMicrophoneIsRefusedToADictation(string host) : FusionFixture(host)
{
    [Test]
    [FailsFor(Promises.M21_F75011.M21_X75014_0)]
    public async Task the_page_shows_why_the_dictation_did_not_start()
    {
        var nurse = await NewWorldWithTheMicrophoneRefused();
        await nurse.Page.GotoAsync(CarePages.HandoverDictation);
        await Expect(nurse.Page.GetByRole(AriaRole.Status, new PageGetByRoleOptions { Name = "Dictation problem", Exact = true })).ToHaveTextAsync("None");

        await nurse.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Press to start speaking and transcribe your words", Exact = true }).ClickAsync();

        await Expect(nurse.Page.GetByRole(AriaRole.Status, new PageGetByRoleOptions { Name = "Dictation problem", Exact = true })).ToHaveTextAsync("Microphone access denied. Allow microphone permissions.");
        await Expect(nurse.Page.GetByRole(AriaRole.Status, new PageGetByRoleOptions { Name = "Dictation", Exact = true })).ToHaveTextAsync("Not started");
    }
}
