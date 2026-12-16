using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.ValuesAndSources;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net48))]
[Category(Hosts.Net48Name)]
public sealed class WhenAnMvc5SupplyOrderIsOpenedAtFractionsItsConvertersRead(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M2_F2.M2_X67004_0)]
    public async Task each_fraction_reads_the_number_mvc5s_converter_reads_past_its_spaces_and_prefixes()
    {
        var spaced = await NewWorld();
        await spaced.Page.GotoAsync(CarePages.SupplyOrderBetweenNoBreakSpaces);
        await Expect(spaced.Page.Locator("#kilograms")).ToHaveTextAsync("1.5");
        await Expect(spaced.Page.Locator("#charge")).ToHaveTextAsync("1.25");

        var prefixed = await NewWorld();
        await prefixed.Page.GotoAsync(CarePages.SupplyOrderAfterZeroCapitalXAndAnAmpersandH);
        await Expect(prefixed.Page.Locator("#kilograms")).ToHaveTextAsync("1001.5");
        await Expect(prefixed.Page.Locator("#charge")).ToHaveTextAsync("-1000.5");

        var small = await NewWorld();
        await small.Page.GotoAsync(CarePages.SupplyOrderAfterZeroX);
        await Expect(small.Page.Locator("#kilograms")).ToHaveTextAsync("2.5");
        await Expect(small.Page.Locator("#charge")).ToHaveTextAsync("10");
    }
}
