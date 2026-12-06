using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.Conditions;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenAConditionComparesAStatusTheAppsJsonWritesByNameWithAPickedOne(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M3_F1.M3_X5_0)]
    public async Task the_chart_matches_and_allows_the_status_picked_as_its_own_and_neither_another()
    {
        var bedside = await NewWorld();
        await bedside.Page.GotoAsync(RefusalPages.BedsideStatusAgainstTheChart);
        await bedside.Page.GetByRole(AriaRole.Combobox, new PageGetByRoleOptions { Name = "Status", Exact = true }).SelectOptionAsync("Given");
        await bedside.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Compare with the chart", Exact = true }).ClickAsync();
        await Expect(bedside.Page.Locator("#compared")).ToHaveTextAsync("matches the chart");
        await Expect(bedside.Page.Locator("#allowed")).ToHaveTextAsync("allowed by the chart");
        await bedside.Page.GetByRole(AriaRole.Combobox, new PageGetByRoleOptions { Name = "Status", Exact = true }).SelectOptionAsync("Held");
        await bedside.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Compare with the chart", Exact = true }).ClickAsync();
        await Expect(bedside.Page.Locator("#compared")).ToHaveTextAsync("differs from the chart");
        await Expect(bedside.Page.Locator("#allowed")).ToHaveTextAsync("not allowed by the chart");
    }
}
