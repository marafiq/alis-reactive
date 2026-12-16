using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.PartialsAndSlots;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenASlotsContentBringsTwoPlansThatRenderOneId(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M9_F2.M9_X63001_0)]
    public async Task the_slot_is_not_loaded_and_one_error_names_both_plans()
    {
        var paired = await NewWorld();
        await paired.Page.GotoAsync(CarePages.LiveAdmission);
        await paired.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Open the paired card", Exact = true }).ClickAsync();
        await Expect(paired.Page.Locator("#paired-card-status")).ToHaveTextAsync("Answered");
        await Expect(paired.Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions { Name = "Paired admission card", Exact = true })).ToBeHiddenAsync();
        Assert.That(paired.ConsoleErrors, Is.EqualTo(new[] { "Input 'Alis_Reactive_Conformance_App_Care_PairedAdmission__Bed' is held by plan 'Alis.Reactive.Conformance.App.Care.PairedAdmission' in slot 'paired-slot' and by plan 'Alis.Reactive.Conformance.App.Care.PairedAdmission' in slot 'paired-slot', which arrive together; neither plan started." }));

        var lone = await NewWorld();
        await lone.Page.GotoAsync(CarePages.LiveAdmission);
        await lone.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Open the lone card", Exact = true }).ClickAsync();
        await lone.Page.GetByRole(AriaRole.Textbox, new PageGetByRoleOptions { Name = "Child bed", Exact = true }).FillAsync("Bed 4");
        await lone.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Read the child bed", Exact = true }).ClickAsync();
        await Expect(lone.Page.Locator("#child-bed-read")).ToHaveTextAsync("Bed 4");
        Assert.That(lone.ConsoleErrors, Is.Empty);
    }
}
