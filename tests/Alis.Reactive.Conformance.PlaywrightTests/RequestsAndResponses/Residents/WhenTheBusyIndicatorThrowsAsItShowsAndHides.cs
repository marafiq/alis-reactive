using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.RequestsAndResponses;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenTheBusyIndicatorThrowsAsItShowsAndHides(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M6_F2.X10_43_0)]
    public async Task the_request_stops_before_it_sends_and_the_one_error_holds_both_values_thrown()
    {
        var jammed = await NewWorld();
        await jammed.Page.GotoAsync(CarePages.LoadWithAJammedBusyIndicator);
        await jammed.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Load", Exact = true }).ClickAsync();
        await Expect(jammed.Page.Locator("#load-status")).ToHaveTextAsync("Loading");
        Assert.That(jammed.ConsoleErrors, Is.EqualTo(new[] { "Holding the request's busy targets threw, and every target was released past it: show threw (The busy light's bulb is out.); hide threw (The busy light's switch is stuck.)" }));
        Assert.That(jammed.SentTo(CareEndpoints.ResidentsLoaded), Is.EqualTo(0));

        var shown = await NewWorld();
        await shown.Page.GotoAsync(CarePages.LoadWithTheBusyIndicator);
        await shown.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Load", Exact = true }).ClickAsync();
        await Expect(shown.Page.Locator("#load-status")).ToHaveTextAsync("Loaded");
        Assert.That(shown.ConsoleErrors, Is.Empty);
    }
}
