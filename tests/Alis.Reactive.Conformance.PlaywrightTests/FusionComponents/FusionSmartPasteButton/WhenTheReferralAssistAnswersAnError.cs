using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.FusionComponents;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenTheReferralAssistAnswersAnError(string host) : FusionFixture(host)
{
    [Test]
    [FailsFor(Promises.M21_F42.M21_X42003_0)]
    public async Task the_console_names_the_button_the_endpoint_and_the_status_and_no_field_fills()
    {
        var unavailable = await NewWorldWithClipboard();
        await unavailable.Seed(Seed.TheEndpointAnswers(CarePages.SmartPasteAssist, 503));
        await unavailable.Page.GotoAsync(CarePages.SmartPasteReferral);
        var note = unavailable.Page.GetByLabel("Referral note", new PageGetByLabelOptions { Exact = true });
        var givenName = unavailable.Page.GetByLabel("Given name", new PageGetByLabelOptions { Exact = true });
        var paste = unavailable.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Smart Paste", Exact = true });
        await note.PressAsync("ControlOrMeta+a");
        await note.PressAsync("ControlOrMeta+c");
        var answer = await unavailable.Arm(CompositionGate.Answer, CarePages.SmartPasteAssist);
        await paste.ClickAsync();
        var pending = await answer.Held();
        await Expect(paste).ToHaveAttributeAsync("disabled", "");
        await pending.Release();
        await Expect(paste).Not.ToHaveAttributeAsync("disabled", "");
        await Expect(givenName).ToHaveValueAsync("");
        Assert.That(unavailable.ConsoleErrors, Is.EqualTo(new[] { "Failed to load resource: the server responded with a status of 503 (Service Unavailable)", "The smart paste button 'intake-paste' fills no field: '/intake/smart-paste' answered 503." }));

        var answered = await NewWorldWithClipboard();
        await answered.Page.GotoAsync(CarePages.SmartPasteReferral);
        var answeredNote = answered.Page.GetByLabel("Referral note", new PageGetByLabelOptions { Exact = true });
        var answeredName = answered.Page.GetByLabel("Given name", new PageGetByLabelOptions { Exact = true });
        await answeredNote.PressAsync("ControlOrMeta+a");
        await answeredNote.PressAsync("ControlOrMeta+c");
        await answered.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Smart Paste", Exact = true }).ClickAsync();
        await Expect(answeredName).ToHaveValueAsync("Rose");
        Assert.That(answered.ConsoleErrors, Is.Empty);
    }
}
