using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.FusionComponents;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenStaffReviewAssistedIntake(string host) : FusionFixture(host)
{
    [Test]
    [FailsFor(Promises.M21_F42.M21_X42000_0)]
    public async Task a_copied_referral_waits_until_staff_reopen_assisted_entry()
    {
        var intake = await NewWorldWithClipboard();
        await intake.Page.GotoAsync(CarePages.SmartPasteReferral);
        await CopyReferral(intake.Page);
        var paste = intake.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Smart Paste", Exact = true });
        var name = intake.Page.GetByLabel("Given name", new PageGetByLabelOptions { Exact = true });
        var access = intake.Page.GetByRole(AriaRole.Status, new PageGetByRoleOptions { Name = "Intake access", Exact = true });

        await intake.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Pause assisted entry", Exact = true }).ClickAsync();
        await intake.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Apply copied referral", Exact = true }).ClickAsync();
        await Expect(access).ToHaveTextAsync("Assisted entry is paused. Verify the name before reopening intake.");
        await Expect(paste).ToHaveAttributeAsync("disabled", "");
        await Expect(name).ToHaveValueAsync("");
        Assert.That(intake.SentTo(CarePages.SmartPasteAssist), Is.EqualTo(0));

        await intake.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Reopen assisted entry", Exact = true }).ClickAsync();
        await Expect(paste).ToBeFocusedAsync();
        await intake.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Apply copied referral", Exact = true }).ClickAsync();
        await Expect(name).ToHaveValueAsync("Rose");
        Assert.That(intake.SentTo(CarePages.SmartPasteAssist), Is.EqualTo(1));

        var answer = await intake.Arm(CompositionGate.Answer, CarePages.SmartPasteAssist);
        await paste.ClickAsync();
        var pending = await answer.Held();
        await intake.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Pause assisted entry", Exact = true }).ClickAsync();
        await pending.Release();
        await Expect(access).ToHaveTextAsync("A referral is being applied. Wait for the result before pausing.");
        await Expect(intake.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Pause assisted entry", Exact = true })).ToBeVisibleAsync();
        Assert.That(intake.SentTo(CarePages.SmartPasteAssist), Is.EqualTo(2));
    }

    [Test]
    [FailsFor(Promises.M21_F42.M21_X42001_0)]
    public async Task bedside_and_desk_staff_get_their_own_referral_controls()
    {
        var intake = await NewWorld();
        await intake.Page.GotoAsync(CarePages.SmartPasteReferral);
        var paste = intake.Page.Locator("#intake-paste");
        var bedsideGuide = intake.Page.GetByText("انسخ نص الإحالة ثم الصقه في استمارة القبول.", new PageGetByTextOptions { Exact = true });
        var deskGuide = intake.Page.GetByText("Copy the referral note, then paste it into the intake form.", new PageGetByTextOptions { Exact = true });

        await intake.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Arabic bedside layout", Exact = true }).ClickAsync();
        await Expect(paste).ToHaveTextAsync("لصق الإحالة");
        await Expect(intake.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "حافظة لصق الإحالة", Exact = true })).ToBeFocusedAsync();
        await Expect(bedsideGuide).ToBeVisibleAsync();
        await Expect(paste).ToHaveClassAsync("referral-paste e-control e-btn e-lib e-primary bedside-paste e-rtl e-top-icon-btn");

        await intake.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "English desk layout", Exact = true }).ClickAsync();
        await Expect(paste).ToHaveTextAsync("Paste referral");
        await Expect(intake.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Document Paste referral", Exact = true })).ToBeFocusedAsync();
        await Expect(deskGuide).ToBeVisibleAsync();
        await Expect(paste).ToHaveClassAsync("referral-paste e-control e-btn e-lib e-primary desk-paste");
    }

    [Test]
    [FailsFor(Promises.M21_F42.M21_X42002_0)]
    public async Task staff_can_acknowledge_a_marked_paste_without_losing_the_given_name()
    {
        var intake = await NewWorldWithClipboard();
        await intake.Page.GotoAsync(CarePages.SmartPasteReferral);
        await CopyReferral(intake.Page);
        var name = intake.Page.GetByLabel("Given name", new PageGetByLabelOptions { Exact = true });
        var review = intake.Page.GetByText("Check the pasted name against the signed referral.", new PageGetByTextOptions { Exact = true });

        await intake.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Use review markers", Exact = true }).ClickAsync();
        await intake.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Smart Paste", Exact = true }).ClickAsync();
        await Expect(name).ToHaveValueAsync("Rose");
        await Expect(review).ToBeVisibleAsync();

        await intake.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Acknowledge reviewed name", Exact = true }).ClickAsync();
        await Expect(review).ToBeHiddenAsync();
        await Expect(name).ToHaveValueAsync("Rose");
        await Expect(intake.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Smart Paste", Exact = true })).ToBeFocusedAsync();

        await name.ClearAsync();
        await intake.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Smart Paste", Exact = true }).ClickAsync();
        await Expect(name).ToHaveValueAsync("Rose");
        await Expect(review).ToBeVisibleAsync();
        Assert.That(intake.SentTo(CarePages.SmartPasteAssist), Is.EqualTo(2));
    }

    private static async Task CopyReferral(IPage page)
    {
        var note = page.GetByLabel("Referral note", new PageGetByLabelOptions { Exact = true });
        await note.PressAsync("ControlOrMeta+a");
        await note.PressAsync("ControlOrMeta+c");
    }
}
