using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.PartialsAndSlots;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenASlotsContentRendersTheIdOfThePagesInput(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M9_F2.M9_X46001_0)]
    public async Task the_slot_is_not_loaded_and_the_forms_read_finds_the_ward_the_person_typed()
    {
        var refused = await NewWorld();
        await refused.Page.GotoAsync(CarePages.LiveAdmission);
        await refused.Page.GetByRole(AriaRole.Textbox, new PageGetByRoleOptions { Name = "Ward", Exact = true }).FillAsync("North");
        await refused.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Open the refused card", Exact = true }).ClickAsync();
        await Expect(refused.Page.Locator("#second-form-status")).ToHaveTextAsync("Answered");
        await refused.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Read the ward", Exact = true }).ClickAsync();
        await Expect(refused.Page.Locator("#ward-read")).ToHaveTextAsync("North");
        await Expect(refused.Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions { Name = "Second admission form", Exact = true })).ToBeHiddenAsync();
        Assert.That(refused.ConsoleErrors, Is.EqualTo(new[] { "Input 'Alis_Reactive_Conformance_App_Care_LiveAdmission__Ward' is already held by plan 'Alis.Reactive.Conformance.App.Care.LiveAdmission' on the page; plan 'Alis.Reactive.Conformance.App.Care.LiveAdmission' in slot 'refused-slot' did not start." }));

        var alone = await NewWorld();
        await alone.Page.GotoAsync(CarePages.LiveAdmission);
        await alone.Page.GetByRole(AriaRole.Textbox, new PageGetByRoleOptions { Name = "Ward", Exact = true }).FillAsync("North");
        await alone.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Read the ward", Exact = true }).ClickAsync();
        await Expect(alone.Page.Locator("#ward-read")).ToHaveTextAsync("North");
        Assert.That(alone.ConsoleErrors, Is.Empty);
    }
}
