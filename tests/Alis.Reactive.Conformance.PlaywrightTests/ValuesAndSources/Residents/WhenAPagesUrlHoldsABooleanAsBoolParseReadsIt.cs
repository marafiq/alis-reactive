using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.ValuesAndSources;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenAPagesUrlHoldsABooleanAsBoolParseReadsIt(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M2_F2.M2_X59001_0)]
    public async Task false_spelled_with_a_long_s_reads_the_start_and_false_ended_by_a_nul_reads_false()
    {
        var longS = await NewWorld();
        await longS.Page.GotoAsync(CarePages.WardVisitingAskedAsFalseWithALongS);
        await Expect(longS.Page.Locator("#visiting")).ToHaveTextAsync("Visiting is open");

        var nul = await NewWorld();
        await nul.Page.GotoAsync(CarePages.WardVisitingAskedAsFalseEndedByANul);
        await Expect(nul.Page.Locator("#visiting")).ToHaveTextAsync("Visiting is closed");

        var capitals = await NewWorld();
        await capitals.Page.GotoAsync(CarePages.WardVisitingAskedAsFalseInCapitals);
        await Expect(capitals.Page.Locator("#visiting")).ToHaveTextAsync("Visiting is closed");
    }
}
