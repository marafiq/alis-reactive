using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.ArrayLambdas;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenALambdaSumsACharAsItsNumber(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M4_F1.M4_X47003_0)]
    public async Task the_page_is_refused_where_the_view_renders_naming_the_char()
    {
        var refused = await NewWorld();
        await refused.Page.GotoAsync(RefusalPages.RouteCodesSummed);
        await Expect(refused.Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions
        {
            Name = "InvalidOperationException: 'd.Route' is a char read as its number, and the browser holds a char as its text, with no number; "
                + "compare the char itself, such as d => d.Route == 'I', or move the work to the server.",
            Exact = true,
        })).ToBeVisibleAsync();

        var rendered = await NewWorld();
        await rendered.Page.GotoAsync(RefusalPages.RoutedUnitsSummed);
        await Expect(rendered.Page.Locator("#total")).ToHaveTextAsync("5");
    }
}
