using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.ValuesAndSources;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenAPagesPathNamesALetterWhoseCapitalIsTwoCharacters(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M2_F2.M2_X62005_0)]
    public async Task the_template_matches_the_letter_s_simple_capital_and_the_letter_alike()
    {
        var capital = await NewWorld();
        await capital.Page.GotoAsync(CarePages.TheEastWardOfTheAlphaWingInItsCapital);
        await Expect(capital.Page.Locator("#ward")).ToHaveTextAsync("East");

        var small = await NewWorld();
        await small.Page.GotoAsync(CarePages.TheEastWardOfTheAlphaWing);
        await Expect(small.Page.Locator("#ward")).ToHaveTextAsync("East");
    }
}
