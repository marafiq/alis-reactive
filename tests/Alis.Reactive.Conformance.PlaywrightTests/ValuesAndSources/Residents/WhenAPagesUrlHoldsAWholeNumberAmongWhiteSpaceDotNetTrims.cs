using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.ValuesAndSources;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenAPagesUrlHoldsAWholeNumberAmongWhiteSpaceDotNetTrims(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M2_F2.M2_X62007_0)]
    public async Task the_member_reads_the_number_the_converter_trims_and_its_start_past_a_zero_width_space()
    {
        var nulAndSpace = await NewWorld();
        await nulAndSpace.Page.GotoAsync(CarePages.WardBedsAskedAsThreeEndedByANulAndASpace);
        await Expect(nulAndSpace.Page.Locator("#beds")).ToHaveTextAsync("3");

        var noBreak = await NewWorld();
        await noBreak.Page.GotoAsync(CarePages.WardBedsAskedAsThreeBetweenNoBreakSpaces);
        await Expect(noBreak.Page.Locator("#beds")).ToHaveTextAsync("3");

        var zeroWidth = await NewWorld();
        await zeroWidth.Page.GotoAsync(CarePages.WardBedsAskedAsThreeAfterAZeroWidthSpace);
        await Expect(zeroWidth.Page.Locator("#beds")).ToHaveTextAsync("2");
    }
}
