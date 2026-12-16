using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.ValuesAndSources;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenASkinReadingIsOpenedBetweenNoBreakSpaces(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M2_F2.M2_X67003_0)]
    public async Task the_half_its_converter_trims_reads_its_number_and_a_double_its_binder_does_not_trim_reads_its_start()
    {
        var half = await NewWorld();
        await half.Page.GotoAsync(CarePages.SkinReadingBetweenNoBreakSpaces);
        await Expect(half.Page.Locator("#temperature")).ToHaveTextAsync("36.5");

        var order = await NewWorld();
        await order.Page.GotoAsync(CarePages.SupplyOrderBetweenNoBreakSpaces);
        await Expect(order.Page.Locator("#kilograms")).ToHaveTextAsync("2.5");
        await Expect(order.Page.Locator("#charge")).ToHaveTextAsync("10");
    }
}
