using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.FusionComponents;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenANurseOpensAMedicationReminder(string host) : FusionFixture(host)
{
    [Test]
    [FailsFor(Promises.M21_F59.M21_X70007_0)]
    public async Task clicking_the_reminder_marks_it_opened()
    {
        var world = await NewWorld();
        await world.Page.GotoAsync(CarePages.MedicationReminder);
        await Expect(world.Page.Locator("#reminder-state")).ToHaveTextAsync("Not opened");
        await world.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Remind me", Exact = true }).ClickAsync();
        await world.Page.GetByText("Room 12 at 14:00", new PageGetByTextOptions { Exact = true }).ClickAsync();

        await Expect(world.Page.Locator("#reminder-state")).ToHaveTextAsync("Reminder opened");
    }
}
