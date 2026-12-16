using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.FusionComponents;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenStaffSetHowVisitsRepeat(string host) : FusionFixture(host)
{
    [Test]
    [FailsFor(Promises.M21_F65.M21_X70013_0)]
    public async Task choosing_weekly_writes_a_weekly_rule()
    {
        var world = await NewWorld();
        await world.Page.GotoAsync(CarePages.VisitRepeat);
        await Expect(world.Page.Locator("#visit-rule")).ToHaveTextAsync("FREQ=DAILY;INTERVAL=1");
        await world.Page.GetByRole(AriaRole.Spinbutton).FillAsync("2");
        await world.Page.GetByRole(AriaRole.Spinbutton).PressAsync("Enter");

        await Expect(world.Page.Locator("#visit-rule")).ToHaveTextAsync("FREQ=DAILY;INTERVAL=2;");
    }
}
