using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.ArrayLambdas;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.NumbersAsText))]
[Category(Hosts.NumbersAsTextName)]
public sealed class WhenAChoiceTakesALengthOrANumberTheAppWritesAsText(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M4_F1.M4_X47001_0)]
    public async Task the_choice_compares_and_orders_as_numbers_whichever_term_it_reads()
    {
        var bands = await NewWorld();
        await bands.Page.GotoAsync(CarePages.WristbandRun);
        await Expect(bands.Page.Locator("#bands-status")).ToHaveTextAsync("Counted");
        await Expect(bands.Page.Locator("#three-character-count")).ToHaveTextAsync("2");
        await Expect(bands.Page.Locator("#three-wide-count")).ToHaveTextAsync("2");
        await Expect(bands.Page.Locator("#narrowest-band")).ToHaveTextAsync("Cy");
    }
}
