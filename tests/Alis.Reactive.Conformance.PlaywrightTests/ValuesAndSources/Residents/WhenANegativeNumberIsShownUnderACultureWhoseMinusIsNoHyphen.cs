using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.ValuesAndSources;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenANegativeNumberIsShownUnderACultureWhoseMinusIsNoHyphen(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M2_F1.M2_X44002_0)]
    public async Task the_number_shows_the_cultures_own_minus_sign_and_a_hyphen_under_english()
    {
        var swedish = await NewWorld();
        await swedish.Page.GotoAsync(CarePages.WardBedsAskedAsMinusSevenUnderSwedish);
        await Expect(swedish.Page.Locator("#beds")).ToHaveTextAsync("\u22127");

        var english = await NewWorld();
        await english.Page.GotoAsync(CarePages.WardBedsAskedAsMinusSevenUnderAmericanEnglish);
        await Expect(english.Page.Locator("#beds")).ToHaveTextAsync("-7");
    }
}
