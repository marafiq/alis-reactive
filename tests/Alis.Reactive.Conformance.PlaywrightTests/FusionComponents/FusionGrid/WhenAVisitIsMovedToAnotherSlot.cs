using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.FusionComponents;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenAVisitIsMovedToAnotherSlot(string host) : FusionFixture(host)
{
    [Test]
    [FailsFor(Promises.M21_F23.M21_X55002_0)]
    public async Task the_page_shows_the_row_and_column_of_the_visit_chosen_before()
    {
        var swap = (await NewWorld()).Page;
        await swap.GotoAsync(CarePages.GridVisitSwap);

        await swap.GetByRole(AriaRole.Gridcell, new() { Name = "Courtyard walk", Exact = true }).ClickAsync();
        await swap.GetByRole(AriaRole.Gridcell, new() { Name = "Speech practice", Exact = true }).ClickAsync();

        await Expect(swap.GetByRole(AriaRole.Gridcell, new() { Selected = true })).ToHaveTextAsync(["Speech practice"]);
        await Expect(swap.GetByRole(AriaRole.Status, new() { Name = "Row of the visit to move", Exact = true })).ToHaveTextAsync("0");
        await Expect(swap.GetByRole(AriaRole.Status, new() { Name = "Column of the visit to move", Exact = true })).ToHaveTextAsync("2");
    }
}
