using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.RequestsAndResponses;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenABusyTargetIsDrawnByTheRequestsWhileLoading(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M6_F2.X10_34_0)]
    public async Task the_request_stops_since_the_page_lacked_its_target_when_it_started()
    {
        var desk = await NewWorld();
        await desk.Page.GotoAsync(CarePages.WardDesk);
        await desk.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Load panel", Exact = true }).ClickAsync();
        await Expect(desk.Page.GetByRole(AriaRole.Region, new PageGetByRoleOptions { Name = "Panel", Exact = true })).ToHaveTextAsync("Ward panel");
        Assert.That(desk.ConsoleErrors.Single(), Is.EqualTo("The request's busy target 'ward-panel' is missing."));
        Assert.That(desk.SentTo(CareEndpoints.WardPanel), Is.EqualTo(0));
        await Expect(desk.Page.Locator("#panel-status")).ToHaveTextAsync("-");

        var drawn = await NewWorld();
        await drawn.Page.GotoAsync(CarePages.WardDesk);
        var sent = await drawn.Page.RunAndWaitForRequestAsync(() => drawn.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Load drawn panel", Exact = true }).ClickAsync(), "**" + CareEndpoints.WardPanel);
        Assert.That(sent.Method, Is.EqualTo("GET"));
        await Expect(drawn.Page.Locator("#drawn-status")).ToHaveTextAsync("Drawn panel loaded");
    }
}
