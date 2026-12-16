using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.Realtime;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenAPushedMessageHoldsADateTime(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M10_F1.M10_X6_0)]
    public async Task an_escalation_due_after_the_round_starts_reads_after_and_one_due_before_reads_before()
    {
        var round = await NewWorld();
        await round.Page.GotoAsync(CarePages.LiveEscalations);
        await round.Opened(CareEndpoints.WardEscalations);
        await round.Push(CareEndpoints.WardEscalations, "escalation", "{\"level\":\"routine\",\"due\":\"2026-11-12T10:00:00\"}");
        await Expect(round.Page.Locator("#due")).ToHaveTextAsync("after the round starts");
        await round.Push(CareEndpoints.WardEscalations, "escalation", "{\"level\":\"routine\",\"due\":\"2026-11-12T08:00:00\"}");
        await Expect(round.Page.Locator("#due")).ToHaveTextAsync("before the round starts");
    }
}
