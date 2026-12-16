using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.Validation;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenAnInvoiceHoldsAWholeNumberPastWhatABrowserHolds(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M8_F3.M8_X1_0)]
    public async Task an_invoice_past_the_whole_numbers_a_browser_holds_shows_its_own_message_and_nothing_is_sent()
    {
        var past = await NewWorld();
        await past.Page.GotoAsync(CarePages.SupplyInvoice);
        await past.Page.GetByRole(AriaRole.Textbox, new PageGetByRoleOptions { Name = "Supplier", Exact = true }).FillAsync("Medline");
        await past.Page.GetByRole(AriaRole.Textbox, new PageGetByRoleOptions { Name = "Invoice", Exact = true }).FillAsync("9007199254740993");
        await past.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Save", Exact = true }).ClickAsync();
        await Expect(past.Page.GetByRole(AriaRole.Group, new PageGetByRoleOptions { Name = "Invoice", Exact = true })
            .GetByText("The value '9007199254740993' for Invoice is past ±9007199254740991, the whole numbers a browser holds exactly.", new LocatorGetByTextOptions { Exact = true }))
            .ToBeVisibleAsync();
        await Expect(past.Page.Locator("#saved")).ToBeEmptyAsync();
        Assert.That(past.SentTo(CareEndpoints.SupplyInvoices), Is.EqualTo(0));

        var largest = await NewWorld();
        await largest.Page.GotoAsync(CarePages.SupplyInvoice);
        await largest.Page.GetByRole(AriaRole.Textbox, new PageGetByRoleOptions { Name = "Supplier", Exact = true }).FillAsync("Medline");
        await largest.Page.GetByRole(AriaRole.Textbox, new PageGetByRoleOptions { Name = "Invoice", Exact = true }).FillAsync("9007199254740991");
        await largest.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Save", Exact = true }).ClickAsync();
        await Expect(largest.Page.Locator("#saved")).ToHaveTextAsync("Medline: 9007199254740991");
        await Expect(largest.Page.GetByRole(AriaRole.Listitem)).ToHaveCountAsync(0);
    }
}
