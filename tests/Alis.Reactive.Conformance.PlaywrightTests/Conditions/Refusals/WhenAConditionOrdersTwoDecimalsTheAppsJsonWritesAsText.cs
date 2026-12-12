using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.Conditions;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.NumbersAsText))]
[Category(Hosts.NumbersAsTextName)]
public sealed class WhenAConditionOrdersTwoDecimalsTheAppsJsonWritesAsText(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M3_F1.M3_X10_0)]
    public async Task each_page_is_refused_where_the_view_renders_and_told_to_compare_the_decimals_by_equality_or_order_on_the_server()
    {
        var round = await NewWorld();
        await round.Page.GotoAsync(RefusalPages.GivenAboveTheChart);
        await Expect(round.Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions
        {
            Name = "InvalidOperationException: A condition orders a value the app's JSON writes as text, which does not order as the value does in .NET; "
                + "compare it with Eq or NotEq, or order on the server.",
            Exact = true,
        })).ToBeVisibleAsync();

        await round.Page.GotoAsync(RefusalPages.GivenLinesAboveTheChart);
        await Expect(round.Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions
        {
            Name = "InvalidOperationException: 'line.Given > line.Charted' orders a value the app's JSON writes as text, which does not order as the value does in .NET; "
                + "compare it with == or !=, or order on the server.",
            Exact = true,
        })).ToBeVisibleAsync();

        await round.Page.GotoAsync(CarePages.GivenAsCharted);
        await round.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Check the round", Exact = true }).ClickAsync();
        await Expect(round.Page.Locator("#morning")).ToHaveTextAsync("as charted");
    }
}
