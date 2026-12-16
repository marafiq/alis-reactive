using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.InputsAndIds;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenASlotsContentRendersAnIdThePageHolds(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M7_F2.X14_7_0)]
    public async Task the_slots_content_is_not_loaded_and_the_console_holds_one_error()
    {
        var reception = await NewWorld();
        await reception.Page.GotoAsync(CarePages.ReceptionWithANameSection);
        await reception.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Load", Exact = true }).ClickAsync();
        await Expect(reception.Page.Locator("#section-status")).ToHaveTextAsync("Answered");
        await Expect(reception.Page.GetByRole(AriaRole.Region, new PageGetByRoleOptions { Name = "Section", Exact = true })).ToBeEmptyAsync();
        Assert.That(reception.ConsoleErrors, Is.EqualTo(new[] { "Input 'Alis_Reactive_Conformance_App_Care_Reception__Name' is already held by plan 'Alis.Reactive.Conformance.App.Care.Reception' on the page; plan 'Alis.Reactive.Conformance.App.Care.Reception' in slot 'section' did not start." }));

        var phoneSection = await NewWorld();
        await phoneSection.Page.GotoAsync(CarePages.ReceptionWithAPhoneSection);
        await phoneSection.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Load", Exact = true }).ClickAsync();
        await phoneSection.Page.Locator("#section").GetByRole(AriaRole.Textbox, new LocatorGetByRoleOptions { Name = "Phone", Exact = true }).FillAsync("0101");
        await phoneSection.Page.Locator("#section").GetByRole(AriaRole.Textbox, new LocatorGetByRoleOptions { Name = "Phone", Exact = true }).PressAsync("Tab");
        await Expect(phoneSection.Page.Locator("#section-note")).ToHaveTextAsync("0101");
    }
}
