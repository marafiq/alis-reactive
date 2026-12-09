using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.InputsAndIds;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenALedgerCreditIsTypedPastTheWholeNumbersABrowserHolds(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M7_F3.M7_X62006_0)]
    public async Task each_128_bit_whole_number_is_checked_as_a_long_is_before_anything_is_sent()
    {
        var credit = await NewWorld();
        await credit.Page.GotoAsync(CarePages.LedgerCredit);
        await credit.Page.GetByRole(AriaRole.Textbox, new PageGetByRoleOptions { Name = "Cents", Exact = true }).FillAsync("9007199254740993");
        await credit.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Save", Exact = true }).ClickAsync();
        await Expect(credit.Page.GetByRole(AriaRole.Group, new PageGetByRoleOptions { Name = "Cents", Exact = true })
            .GetByText("The value '9007199254740993' for Cents is past ±9007199254740991, the whole numbers a browser holds exactly.", new LocatorGetByTextOptions { Exact = true }))
            .ToBeVisibleAsync();
        await Expect(credit.Page.Locator("#saved")).ToBeEmptyAsync();
        Assert.That(credit.SentTo(CareEndpoints.LedgerCredits), Is.EqualTo(0));

        await credit.Page.GetByRole(AriaRole.Textbox, new PageGetByRoleOptions { Name = "Cents", Exact = true }).FillAsync("9007199254740991");
        await credit.Page.GetByRole(AriaRole.Textbox, new PageGetByRoleOptions { Name = "Adjustment", Exact = true }).FillAsync("oops");
        await credit.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Save", Exact = true }).ClickAsync();
        await Expect(credit.Page.GetByRole(AriaRole.Group, new PageGetByRoleOptions { Name = "Adjustment", Exact = true })
            .GetByText("The value 'oops' is not valid for Adjustment.", new LocatorGetByTextOptions { Exact = true }))
            .ToBeVisibleAsync();
        Assert.That(credit.SentTo(CareEndpoints.LedgerCredits), Is.EqualTo(0));

        await credit.Page.GetByRole(AriaRole.Textbox, new PageGetByRoleOptions { Name = "Adjustment", Exact = true }).FillAsync("");
        await credit.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Save", Exact = true }).ClickAsync();
        await Expect(credit.Page.Locator("#saved")).ToHaveTextAsync("Ada Brooks 9007199254740991");
    }
}
