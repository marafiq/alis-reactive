using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.ValuesAndSources;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenAFallbackJoinsAValueTheAppsJsonWritesWithOneReadFromThePage(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M2_F1.M2_X6_0)]
    public async Task the_status_picked_stands_in_for_no_chart_and_a_charted_status_wins_over_it()
    {
        var noChart = await NewWorld();
        await noChart.Page.GotoAsync(RefusalPages.BedsideDoseOfNoChartTheAppWrites);
        await noChart.Page.GetByRole(AriaRole.Combobox, new PageGetByRoleOptions { Name = "Status", Exact = true }).SelectOptionAsync("Given");
        await noChart.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Check the dose", Exact = true }).ClickAsync();
        await Expect(noChart.Page.Locator("#dose")).ToHaveTextAsync("given");

        var missed = await NewWorld();
        await missed.Page.GotoAsync(RefusalPages.BedsideDoseOfAMissedDoseTheAppWrites);
        await missed.Page.GetByRole(AriaRole.Combobox, new PageGetByRoleOptions { Name = "Status", Exact = true }).SelectOptionAsync("Given");
        await missed.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Check the dose", Exact = true }).ClickAsync();
        await Expect(missed.Page.Locator("#dose")).ToHaveTextAsync("not given");
    }
}
