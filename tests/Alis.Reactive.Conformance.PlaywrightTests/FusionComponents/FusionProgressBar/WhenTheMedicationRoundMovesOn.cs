using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.FusionComponents;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenTheMedicationRoundMovesOn(string host) : FusionFixture(host)
{
    [Test]
    [FailsFor(Promises.M21_F70.M21_X72001_0)]
    public async Task the_page_shows_where_the_bar_ended_its_animation()
    {
        var world = await NewWorld();
        await world.Page.GotoAsync(CarePages.MedicationRound);

        await world.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Record the next dose", Exact = true }).ClickAsync();

        await Expect(world.Page.Locator("#round-done")).ToHaveTextAsync("75");
    }
}
