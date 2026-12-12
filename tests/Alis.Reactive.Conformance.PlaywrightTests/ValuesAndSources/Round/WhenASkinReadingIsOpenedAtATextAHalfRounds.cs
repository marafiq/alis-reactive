using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.ValuesAndSources;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenASkinReadingIsOpenedAtATextAHalfRounds(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M2_F2.M2_X59002_0)]
    public async Task the_temperature_reads_the_half_the_action_bound_as_dotnet_writes_it()
    {
        var hundredths = await NewWorld();
        await hundredths.Page.GotoAsync(CarePages.SkinReadingAsThirtySixPointFiftyOne);
        await Expect(hundredths.Page.Locator("#temperature")).ToHaveTextAsync("36.5");

        var midpoint = await NewWorld();
        await midpoint.Page.GotoAsync(CarePages.SkinReadingAsTwoThousandFortyNine);
        await Expect(midpoint.Page.Locator("#temperature")).ToHaveTextAsync("2048");

        var written = await NewWorld();
        await written.Page.GotoAsync(CarePages.SkinReadingAsThirtySixPointSix);
        await Expect(written.Page.Locator("#temperature")).ToHaveTextAsync("36.6");
    }
}
