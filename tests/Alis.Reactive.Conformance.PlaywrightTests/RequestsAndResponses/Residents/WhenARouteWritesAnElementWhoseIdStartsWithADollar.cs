using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.RequestsAndResponses;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenARouteWritesAnElementWhoseIdStartsWithADollar(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M6_F2.M6_X46006_0)]
    public async Task the_element_is_busy_and_the_page_is_not()
    {
        var panels = await NewWorld();
        await panels.Page.GotoAsync(CarePages.CensusPanels);
        var armedTally = await panels.Arm(CompositionGate.Answer, CareEndpoints.CensusOfTheThirdCount);
        await panels.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Load the tally", Exact = true }).ClickAsync();
        var heldTally = await armedTally.Held();
        await Expect(panels.Page.GetByRole(AriaRole.Status, new PageGetByRoleOptions { Name = "Busy", Exact = true })).ToHaveTextAsync("Busy: $tally");
        await Expect(panels.Page.GetByLabel("Tally", new PageGetByLabelOptions { Exact = true })).ToHaveAttributeAsync("aria-busy", "true");
        await heldTally.Release();
        await Expect(panels.Page.GetByLabel("Tally", new PageGetByLabelOptions { Exact = true })).ToHaveTextAsync("3");
        await Expect(panels.Page.GetByRole(AriaRole.Status, new PageGetByRoleOptions { Name = "Busy", Exact = true })).ToHaveTextAsync("Busy: none");
        var armedThird = await panels.Arm(CompositionGate.Answer, CareEndpoints.CensusOfTheThirdCount);
        await panels.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Load third", Exact = true }).ClickAsync();
        var heldThird = await armedThird.Held();
        await Expect(panels.Page.GetByRole(AriaRole.Status, new PageGetByRoleOptions { Name = "Busy", Exact = true })).ToHaveTextAsync("Busy: the page");
        await heldThird.Release();
        await Expect(panels.Page.Locator("#third-status")).ToHaveTextAsync("Counted");
    }
}
