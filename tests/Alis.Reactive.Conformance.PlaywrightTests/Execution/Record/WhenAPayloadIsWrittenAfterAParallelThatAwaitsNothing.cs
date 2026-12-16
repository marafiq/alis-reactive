using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.Execution;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenAPayloadIsWrittenAfterAParallelThatAwaitsNothing(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M17_F1.X11_28_0)]
    public async Task the_write_reaches_the_panel_in_its_turn_and_is_refused_after_a_branch_that_sends_a_request()
    {
        var record = await NewWorld();
        await record.Page.GotoAsync(CarePages.ParallelAlarm);
        await record.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Raise unflagged", Exact = true }).ClickAsync();
        await Expect(record.Page.GetByRole(AriaRole.Status, new PageGetByRoleOptions { Name = "Payload", Exact = true })).ToHaveTextAsync("Payload text: Kappa");
        await record.Page.GetByRole(AriaRole.Link, new PageGetByRoleOptions { Name = "Write after a request", Exact = true }).ClickAsync();
        await Expect(record.Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions
        {
            Name = "InvalidOperationException: A write to the event's payload after an awaited step reaches no vendor: "
                + "write it before the first request, Confirm or async method.",
            Exact = true,
        })).ToBeVisibleAsync();
    }
}
