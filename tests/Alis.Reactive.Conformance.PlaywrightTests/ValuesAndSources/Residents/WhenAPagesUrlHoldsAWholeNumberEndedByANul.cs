using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.ValuesAndSources;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenAPagesUrlHoldsAWholeNumberEndedByANul(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M2_F2.M2_X59003_0)]
    public async Task the_member_reads_the_number_its_nuls_end_and_its_start_where_a_letter_follows_the_nul()
    {
        var nul = await NewWorld();
        await nul.Page.GotoAsync(CarePages.WardBedsAskedAsThreeEndedByANul);
        await Expect(nul.Page.Locator("#beds")).ToHaveTextAsync("3");

        var spaced = await NewWorld();
        await spaced.Page.GotoAsync(CarePages.WardBedsAskedAsThreeEndedByASpaceAndTwoNuls);
        await Expect(spaced.Page.Locator("#beds")).ToHaveTextAsync("3");

        var lettered = await NewWorld();
        await lettered.Page.GotoAsync(CarePages.WardBedsAskedAsThreeThenANulAndALetter);
        await Expect(lettered.Page.Locator("#beds")).ToHaveTextAsync("2");
    }
}
