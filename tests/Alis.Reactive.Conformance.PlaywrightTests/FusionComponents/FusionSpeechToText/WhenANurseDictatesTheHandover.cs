using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.FusionComponents;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenANurseDictatesTheHandover(string host) : FusionFixture(host)
{
    private const string Spoken = "Mrs Patel would like tea at four";

    [Test]
    [FailsFor(Promises.M21_F75011.M21_X75011_0)]
    public async Task the_page_shows_the_dictation_listening_once_the_nurse_presses_the_button()
    {
        var nurse = await NewWorldHearing(Spoken);
        await nurse.Page.GotoAsync(CarePages.HandoverDictation);
        await Expect(nurse.Page.GetByRole(AriaRole.Status, new PageGetByRoleOptions { Name = "Dictation", Exact = true })).ToHaveTextAsync("Not started");

        await nurse.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Press to start speaking and transcribe your words", Exact = true }).ClickAsync();

        await Expect(nurse.Page.GetByRole(AriaRole.Status, new PageGetByRoleOptions { Name = "Dictation", Exact = true })).ToHaveTextAsync("Listening");
    }

    [Test]
    [FailsFor(Promises.M21_F75011.M21_X75012_0)]
    public async Task the_page_shows_the_words_the_nurse_spoke()
    {
        var nurse = await NewWorldHearing(Spoken);
        await nurse.Page.GotoAsync(CarePages.HandoverDictation);
        await Expect(nurse.Page.GetByRole(AriaRole.Status, new PageGetByRoleOptions { Name = "Handover note", Exact = true })).ToHaveTextAsync("Nothing dictated");

        await nurse.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Press to start speaking and transcribe your words", Exact = true }).ClickAsync();

        await Expect(nurse.Page.GetByRole(AriaRole.Status, new PageGetByRoleOptions { Name = "Handover note", Exact = true })).ToHaveTextAsync(Spoken);
    }

    [Test]
    [FailsFor(Promises.M21_F75011.M21_X75013_0)]
    public async Task the_page_shows_the_dictation_stopped_once_the_nurse_presses_the_button_again()
    {
        var nurse = await NewWorldHearing(Spoken);
        await nurse.Page.GotoAsync(CarePages.HandoverDictation);
        await nurse.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Press to start speaking and transcribe your words", Exact = true }).ClickAsync();
        await Expect(nurse.Page.GetByRole(AriaRole.Status, new PageGetByRoleOptions { Name = "Dictation", Exact = true })).ToHaveTextAsync("Listening");

        await nurse.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Press to stop speaking and end transcription", Exact = true }).ClickAsync();

        await Expect(nurse.Page.GetByRole(AriaRole.Status, new PageGetByRoleOptions { Name = "Dictation", Exact = true })).ToHaveTextAsync("Stopped");
    }
}
