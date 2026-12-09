using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.ValuesAndSources;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenAPagesUrlHoldsAWholeNumberInHexadecimal(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M2_F2.M2_X67001_0)]
    public async Task each_prefix_the_converter_takes_reads_the_number_wrapped_at_the_members_width()
    {
        var hash = await NewWorld();
        await hash.Page.GotoAsync(CarePages.WardBedsAskedAsSixteenAfterAHash);
        await Expect(hash.Page.Locator("#beds")).ToHaveTextAsync("16");

        var zeroX = await NewWorld();
        await zeroX.Page.GotoAsync(CarePages.WardBedsAskedAsSixteenAfterZeroX);
        await Expect(zeroX.Page.Locator("#beds")).ToHaveTextAsync("16");

        var zeroCapitalX = await NewWorld();
        await zeroCapitalX.Page.GotoAsync(CarePages.WardBedsAskedAsSixteenAfterZeroCapitalX);
        await Expect(zeroCapitalX.Page.Locator("#beds")).ToHaveTextAsync("16");

        var ampersandH = await NewWorld();
        await ampersandH.Page.GotoAsync(CarePages.WardBedsAskedAsSixteenAfterAnAmpersandH);
        await Expect(ampersandH.Page.Locator("#beds")).ToHaveTextAsync("16");

        var ampersandCapitalH = await NewWorld();
        await ampersandCapitalH.Page.GotoAsync(CarePages.WardBedsAskedAsSixteenAfterAnAmpersandCapitalH);
        await Expect(ampersandCapitalH.Page.Locator("#beds")).ToHaveTextAsync("16");

        var eightFs = await NewWorld();
        await eightFs.Page.GotoAsync(CarePages.WardBedsAndLineAskedAsEightFsAfterAHash);
        await Expect(eightFs.Page.Locator("#beds")).ToHaveTextAsync("-1");
        await Expect(eightFs.Page.Locator("#line")).ToHaveTextAsync("4294967295");

        var signed = await NewWorld();
        await signed.Page.GotoAsync(CarePages.WardBedsAskedAsMinusSixteenAfterAHash);
        await Expect(signed.Page.Locator("#beds")).ToHaveTextAsync("2");
    }
}
