using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.FusionAppLevelObjects;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.FusionShell))]
[Category(Hosts.FusionShellName)]
public sealed class WhenStaffConfirmAResidentsDischarge(string host) : FusionFixture(host)
{
    [Test]
    [FailsFor(Promises.M23_F2.M23_X2_0)]
    public async Task the_question_shows_the_persons_words_as_plain_text()
    {
        var world = await NewWorld();
        await world.Page.GotoAsync(CarePages.FusionDischarge);
        await world.Page.GetByLabel("Question").FillAsync("<b>Discharge Ada?</b>");
        await world.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Discharge", Exact = true }).ClickAsync();
        var asking = world.Page.GetByRole(AriaRole.Dialog, new PageGetByRoleOptions { Name = "Confirm", Exact = true });
        await Expect(asking.Locator("#alisConfirmDialog_dialog-content")).ToHaveTextAsync("<b>Discharge Ada?</b>");
        await asking.GetByRole(AriaRole.Button, new LocatorGetByRoleOptions { Name = "OK", Exact = true }).ClickAsync();
        await Expect(world.Page.Locator("#discharge-decision")).ToHaveTextAsync("Discharged");

        var plain = await NewWorld();
        await plain.Page.GotoAsync(CarePages.FusionDischarge);
        await plain.Page.GetByLabel("Question").FillAsync("Discharge Bo?");
        await plain.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Discharge", Exact = true }).ClickAsync();
        var asked = plain.Page.GetByRole(AriaRole.Dialog, new PageGetByRoleOptions { Name = "Confirm", Exact = true });
        await Expect(asked.Locator("#alisConfirmDialog_dialog-content")).ToHaveTextAsync("Discharge Bo?");
        await asked.GetByRole(AriaRole.Button, new LocatorGetByRoleOptions { Name = "OK", Exact = true }).ClickAsync();
        await Expect(plain.Page.Locator("#discharge-decision")).ToHaveTextAsync("Discharged");
    }
}
