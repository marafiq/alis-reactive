using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.ArrayLambdas;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenALambdaComparesTheStatusesASelectReads(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M4_F1.M4_X11_0)]
    public async Task the_statuses_the_app_writes_by_name_are_counted_against_due_as_the_app_writes_it()
    {
        var enumNames = await NewWorld();
        await enumNames.Page.GotoAsync(CarePages.RoundDoseCounts);
        await Expect(enumNames.Page.Locator("#due-status-count")).ToHaveTextAsync("2");

        var enumsAsNumbers = await NewWorldUnder(Hosts.EnumsAsNumbersName);
        await enumsAsNumbers.Page.GotoAsync(CarePages.RoundDoseCounts);
        await Expect(enumsAsNumbers.Page.Locator("#due-status-count")).ToHaveTextAsync("2");
    }
}
