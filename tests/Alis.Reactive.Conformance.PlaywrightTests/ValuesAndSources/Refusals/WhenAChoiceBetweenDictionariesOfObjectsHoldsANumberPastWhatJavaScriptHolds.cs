using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.ValuesAndSources;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenAChoiceBetweenDictionariesOfObjectsHoldsANumberPastWhatJavaScriptHolds(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M2_F1.M2_X62001_0)]
    public async Task the_page_is_refused_where_the_view_renders_naming_the_entry_past_the_whole_numbers()
    {
        var refused = await NewWorld();
        await refused.Page.GotoAsync(RefusalPages.InvoiceLinesCorrectedPastWholeNumbers);
        await Expect(refused.Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions
        {
            Name = "InvalidOperationException: A value the view writes beside one read from the page holds a JavaScript number, and 9007199254740993 is "
                + "a whole number past 9007199254740991, which JavaScript reads as another value; write a finite number of at most 15 significant digits.",
            Exact = true,
        })).ToBeVisibleAsync();

        var rendered = await NewWorld();
        await rendered.Page.GotoAsync(RefusalPages.InvoiceLinesCorrectedWithinWholeNumbers);
        await rendered.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Send the invoice", Exact = true }).ClickAsync();
        await Expect(rendered.Page.Locator("#sent-cents")).ToHaveTextAsync("9007199254740991");
    }
}
