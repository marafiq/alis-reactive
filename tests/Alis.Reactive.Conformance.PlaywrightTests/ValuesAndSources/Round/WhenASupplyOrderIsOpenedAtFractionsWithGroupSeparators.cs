using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.ValuesAndSources;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenASupplyOrderIsOpenedAtFractionsWithGroupSeparators(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M2_F2.M2_X67002_0)]
    public async Task each_fraction_reads_the_number_net10s_binder_reads_past_its_group_separators()
    {
        var grouped = await NewWorld();
        await grouped.Page.GotoAsync(CarePages.SupplyOrderWithGroupSeparators);
        await Expect(grouped.Page.Locator("#kilograms")).ToHaveTextAsync("1000");
        await Expect(grouped.Page.Locator("#charge")).ToHaveTextAsync("1000.5");

        var half = await NewWorld();
        await half.Page.GotoAsync(CarePages.SkinReadingAsAThousandWithAGroupSeparator);
        await Expect(half.Page.Locator("#temperature")).ToHaveTextAsync("1000");

        var leading = await NewWorld();
        await leading.Page.GotoAsync(CarePages.SupplyOrderWithAGroupSeparatorBeforeTheDigits);
        await Expect(leading.Page.Locator("#kilograms")).ToHaveTextAsync("2.5");
        await Expect(leading.Page.Locator("#charge")).ToHaveTextAsync("10");
    }
}
