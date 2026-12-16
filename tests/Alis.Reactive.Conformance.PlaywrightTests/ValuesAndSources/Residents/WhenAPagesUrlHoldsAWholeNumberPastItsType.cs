using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.ValuesAndSources;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenAPagesUrlHoldsAWholeNumberPastItsType(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M2_F2.M2_X2_1)]
    public async Task the_member_reads_its_start_past_the_largest_int_and_the_largest_int_as_held()
    {
        var past = await NewWorld();
        await past.Page.GotoAsync(CarePages.WardBedsAskedPastTheLargestInt);
        await Expect(past.Page.Locator("#beds")).ToHaveTextAsync("2");

        var largest = await NewWorld();
        await largest.Page.GotoAsync(CarePages.WardBedsAskedAsTheLargestInt);
        await Expect(largest.Page.Locator("#beds")).ToHaveTextAsync("2147483647");
    }
}
