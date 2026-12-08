using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.ArrayLambdas;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.NumbersAsText))]
[Category(Hosts.NumbersAsTextName)]
public sealed class WhenADecimalSumPassesTheDigitsADecimalHolds(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M4_F1.M4_X47005_0)]
    public async Task the_running_total_drops_the_places_a_decimal_cannot_hold_as_dotnet_adds()
    {
        var pastTheDigits = await NewWorld();
        await pastTheDigits.Page.GotoAsync(CarePages.BillingWithRefundsPastADecimalsDigits);
        await pastTheDigits.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Sum", Exact = true }).ClickAsync();
        await Expect(pastTheDigits.Page.Locator("#billing-status")).ToHaveTextAsync("Summed");
        await Expect(pastTheDigits.Page.Locator("#charge-total")).ToHaveTextAsync("0.3");
        await Expect(pastTheDigits.Page.Locator("#rate-total")).ToHaveTextAsync("0.30000000000000004");
        await Expect(pastTheDigits.Page.Locator("#refund-total")).ToHaveTextAsync("0");
        await Expect(pastTheDigits.Page.Locator("#unit-total")).ToHaveTextAsync("2147483600");

        var withinTheDigits = await NewWorld();
        await withinTheDigits.Page.GotoAsync(CarePages.BillingWithRefundsWithinADecimalsDigits);
        await withinTheDigits.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Sum", Exact = true }).ClickAsync();
        await Expect(withinTheDigits.Page.Locator("#billing-status")).ToHaveTextAsync("Summed");
        await Expect(withinTheDigits.Page.Locator("#refund-total")).ToHaveTextAsync("0.1");
    }
}
