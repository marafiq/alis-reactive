using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.PathsAndWire;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenAComponentTakesAnObjectBuiltFromLiterals(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M15_F1.M15_X1_0)]
    public async Task the_literal_day_arrives_as_a_date_and_the_literal_texts_as_texts()
    {
        var planner = await NewWorld();
        await planner.Page.GotoAsync(CarePages.VisitPlanner);
        await planner.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Take the built record", Exact = true }).ClickAsync();
        await Expect(planner.Page.Locator("#care-panel").GetByRole(AriaRole.List, new LocatorGetByRoleOptions { Name = "Log", Exact = true }).GetByRole(AriaRole.Listitem))
            .ToHaveTextAsync(new[] { "Date 2026-11-09 09:00" });
        await Expect(planner.Page.Locator("#care-panel").GetByRole(AriaRole.Status, new LocatorGetByRoleOptions { Name = "Records", Exact = true })).ToHaveTextAsync("Ruth Hart in C1");
    }
}
