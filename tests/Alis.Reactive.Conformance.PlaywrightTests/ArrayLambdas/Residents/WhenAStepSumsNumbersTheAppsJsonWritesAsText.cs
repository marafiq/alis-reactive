using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.ArrayLambdas;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.NumbersAsText))]
[Category(Hosts.NumbersAsTextName)]
public sealed class WhenAStepSumsNumbersTheAppsJsonWritesAsText(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M4_F1.M4_X13_0)]
    public async Task each_sum_adds_the_numbers_the_app_writes_as_text_and_a_decimal_total_past_its_range_at_a_term_stops_the_pipeline()
    {
        var withinAnInt = await NewWorld();
        await withinAnInt.Page.GotoAsync(CarePages.BillingWithUnitsWithinAnInt);
        await withinAnInt.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Sum", Exact = true }).ClickAsync();
        await Expect(withinAnInt.Page.Locator("#charge-total")).ToHaveTextAsync("0.3");
        await Expect(withinAnInt.Page.Locator("#rate-total")).ToHaveTextAsync("0.30000000000000004");
        await Expect(withinAnInt.Page.Locator("#refund-total")).ToHaveTextAsync("0");
        await Expect(withinAnInt.Page.Locator("#unit-total")).ToHaveTextAsync("2147483600");
        await Expect(withinAnInt.Page.Locator("#billing-status")).ToHaveTextAsync("Summed");

        var pastADecimal = await NewWorld();
        await pastADecimal.Page.GotoAsync(CarePages.BillingWithRefundsPastADecimal);
        await pastADecimal.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Sum", Exact = true }).ClickAsync();
        await Expect(pastADecimal.Page.Locator("#rate-total")).ToHaveTextAsync("0.30000000000000004");
        await Expect(pastADecimal.Page.Locator("#refund-total")).ToHaveTextAsync("-");
        await Expect(pastADecimal.Page.Locator("#billing-status")).ToHaveTextAsync("Waiting");
    }
}
