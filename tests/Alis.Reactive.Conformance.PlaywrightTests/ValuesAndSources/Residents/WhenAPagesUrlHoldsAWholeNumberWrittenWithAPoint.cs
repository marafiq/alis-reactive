using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.ValuesAndSources;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenAPagesUrlHoldsAWholeNumberWrittenWithAPoint(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M2_F2.M2_X44001_0)]
    public async Task the_member_reads_its_start_for_seven_and_zero_written_with_a_point_and_a_signed_number_as_held()
    {
        var seven = await NewWorld();
        await seven.Page.GotoAsync(CarePages.WardBedsAskedAsSevenWithAPoint);
        await Expect(seven.Page.Locator("#beds")).ToHaveTextAsync("2");

        var zero = await NewWorld();
        await zero.Page.GotoAsync(CarePages.WardBedsAskedAsZeroWithAPoint);
        await Expect(zero.Page.Locator("#beds")).ToHaveTextAsync("2");

        var signed = await NewWorld();
        await signed.Page.GotoAsync(CarePages.WardBedsAskedAsMinusSeven);
        await Expect(signed.Page.Locator("#beds")).ToHaveTextAsync("-7");
    }
}
