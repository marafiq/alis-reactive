using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.Conditions;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.NumbersAsText))]
[Category(Hosts.NumbersAsTextName)]
public sealed class WhenAConditionComparesTwoDecimalsTheAppsJsonWritesAsText(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M3_F1.M3_X8_0)]
    public async Task a_dose_given_as_1_00_where_1_0_was_charted_equals_its_chart_by_value_and_one_given_as_1_5_does_not()
    {
        var round = await NewWorld();
        await round.Page.GotoAsync(RefusalPages.GivenAsCharted);
        await round.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Check the round", Exact = true }).ClickAsync();
        await Expect(round.Page.Locator("#morning")).ToHaveTextAsync("as charted");
        await Expect(round.Page.Locator("#evening")).ToHaveTextAsync("off the chart");
        await Expect(round.Page.Locator("#as-charted")).ToHaveTextAsync("1");
        await Expect(round.Page.Locator("#of-one")).ToHaveTextAsync("1");
        await Expect(round.Page.Locator("#strength")).ToHaveTextAsync("a charted strength");
        await Expect(round.Page.Locator("#listed")).ToHaveTextAsync("listed");
    }
}
