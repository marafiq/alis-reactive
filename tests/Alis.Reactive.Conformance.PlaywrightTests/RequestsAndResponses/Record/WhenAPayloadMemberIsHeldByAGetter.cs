using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.RequestsAndResponses;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenAPayloadMemberIsHeldByAGetter(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M6_F2.X10_36_0)]
    public async Task the_request_reads_the_member_once()
    {
        var desk = await NewWorld();
        await desk.Page.GotoAsync(CarePages.WardDesk);
        var sent = await desk.Page.RunAndWaitForRequestAsync(() => desk.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Announce tally", Exact = true }).ClickAsync(), "**" + CareEndpoints.WardTally + "**");
        Assert.That(sent.Url, Does.EndWith(CareEndpoints.WardTally + "?Count=1"));
        await Expect(desk.Page.Locator("#tally")).ToHaveTextAsync("1");
        var again = await desk.Page.RunAndWaitForRequestAsync(() => desk.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Announce tally", Exact = true }).ClickAsync(), "**" + CareEndpoints.WardTally + "**");
        Assert.That(again.Url, Does.EndWith(CareEndpoints.WardTally + "?Count=1"));
    }
}
