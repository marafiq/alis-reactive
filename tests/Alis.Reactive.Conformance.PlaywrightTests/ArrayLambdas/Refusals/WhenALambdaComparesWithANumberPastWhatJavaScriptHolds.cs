using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.ArrayLambdas;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenALambdaComparesWithANumberPastWhatJavaScriptHolds(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M4_F1.M4_X14_0)]
    public async Task the_page_is_refused_where_the_view_renders_naming_the_compared_number()
    {
        var refused = await NewWorld();
        await refused.Page.GotoAsync(RefusalPages.AccountLedgerClosedPastWholeNumbers);
        await Expect(refused.Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions
        {
            Name = "InvalidOperationException: A value the view writes beside one read from the page holds a JavaScript number, and 9007199254740993 is "
                + "a whole number past 9007199254740991, which JavaScript reads as another value; write a finite number of at most 15 significant digits.",
            Exact = true,
        })).ToBeVisibleAsync();

        var rendered = await NewWorld();
        await rendered.Page.GotoAsync(RefusalPages.AccountLedgerClosedWithinWholeNumbers);
        await Expect(rendered.Page.Locator("#closed-entries")).ToHaveTextAsync("2");
    }
}
