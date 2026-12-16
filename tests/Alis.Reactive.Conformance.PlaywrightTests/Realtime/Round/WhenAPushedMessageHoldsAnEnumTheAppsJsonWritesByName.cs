using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.Realtime;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenAPushedMessageHoldsAnEnumTheAppsJsonWritesByName(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M10_F1.M10_X5_0)]
    public async Task an_urgent_escalation_reads_urgent_and_a_routine_one_routine()
    {
        var round = await NewWorld();
        await round.Page.GotoAsync(CarePages.LiveEscalations);
        await round.Opened(CareEndpoints.WardEscalations);
        await round.Push(CareEndpoints.WardEscalations, "escalation", "{\"level\":\"urgent\",\"due\":\"2026-11-12T10:00:00\"}");
        await Expect(round.Page.Locator("#level")).ToHaveTextAsync("urgent");
        await round.Push(CareEndpoints.WardEscalations, "escalation", "{\"level\":\"routine\",\"due\":\"2026-11-12T10:00:00\"}");
        await Expect(round.Page.Locator("#level")).ToHaveTextAsync("routine");
    }
}
