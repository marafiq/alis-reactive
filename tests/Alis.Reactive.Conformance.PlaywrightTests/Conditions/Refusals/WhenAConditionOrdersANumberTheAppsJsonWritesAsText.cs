using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.Conditions;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.NumbersAsText))]
[Category(Hosts.NumbersAsTextName)]
public sealed class WhenAConditionOrdersANumberTheAppsJsonWritesAsText(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M3_F1.M3_X6_0)]
    public async Task the_page_is_refused_where_the_view_renders_and_told_to_compare_it_with_eq_or_order_on_the_server()
    {
        var stock = await NewWorld();
        await stock.Page.GotoAsync(RefusalPages.GauzeStock);
        await Expect(stock.Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions
        {
            Name = "InvalidOperationException: A condition orders a value the app's JSON writes as text, which does not order as the value does in .NET; "
                + "compare it with Eq or NotEq, or order on the server.",
            Exact = true,
        })).ToBeVisibleAsync();

        await stock.Page.GotoAsync(RefusalPages.GauzeBatches);
        await stock.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Count the batches", Exact = true }).ClickAsync();
        await Expect(stock.Page.Locator("#batches")).ToHaveTextAsync("in batches");
        await Expect(stock.Page.Locator("#counted")).ToHaveTextAsync("ten in stock");
    }
}
