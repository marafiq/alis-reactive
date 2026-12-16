using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.ArrayLambdas;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenAListOfOneIsOrderedByAKeyThatReadsNothing(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M4_F1.M4_X47004_0)]
    public async Task the_lone_key_is_read_and_stops_the_pipeline()
    {
        var assigned = await NewWorld();
        await assigned.Page.GotoAsync(CarePages.CarerHandoverAssigned);
        await Expect(assigned.Page.Locator("#handover-status")).ToHaveTextAsync("Ordered");
        await Expect(assigned.Page.Locator("#first-room")).ToHaveTextAsync("12");

        var unassigned = await NewWorld();
        await unassigned.Page.GotoAsync(CarePages.CarerHandoverUnassigned);
        await Expect(unassigned.Page.Locator("#first-room")).ToHaveTextAsync("-");
        await Expect(unassigned.Page.Locator("#handover-status")).ToHaveTextAsync("Waiting");
    }
}
