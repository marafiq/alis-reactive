using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.Tracing;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Tracing))]
[Category(Hosts.TracingName)]
public sealed class WhenATracedSlotLoadsAndUnloads(string host) : ConformanceFixture(host)
{
    private const string Render = "alis.render";
    private const string Run = Render + " > alis.run";
    private const string Send = Run + " > alis.send";

    [Test]
    [FailsFor(Promises.M26_F2.X20_10_0)]
    public async Task the_load_and_the_unload_are_each_a_span_of_the_run_that_calls_them()
    {
        var traced = await NewWorld();
        await traced.Page.GotoAsync(CarePages.RoundCard);
        await traced.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Open the card", Exact = true }).ClickAsync();
        await Expect(traced.Page.GetByRole(AriaRole.Region, new PageGetByRoleOptions { Name = "Card", Exact = true })).ToHaveTextAsync("Ruth, room 4");
        await traced.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Close the card", Exact = true }).ClickAsync();
        await Expect(traced.Page.Locator("#card-status")).ToHaveTextAsync("Closed");
        await traced.Page.GotoAsync(WorldPages.Collector);
        await Expect(traced.Page.GetByRole(AriaRole.Listitem)).ToHaveTextAsync(
        [
            Render,
            Render + " > alis.boot completed",
            Run + " completed",
            Send + " completed",
            Send + " > GET " + CareEndpoints.RoundCardHtml + " completed 200",
            Run + " > alis.slot.load completed",
            Run + " completed",
            Run + " > alis.slot.unload completed",
        ]);

        var untraced = await NewWorld();
        await untraced.Seed(Seed.TheRenderIsNotRecorded());
        await untraced.Page.GotoAsync(CarePages.RoundCard);
        await untraced.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Open the card", Exact = true }).ClickAsync();
        await Expect(untraced.Page.GetByRole(AriaRole.Region, new PageGetByRoleOptions { Name = "Card", Exact = true })).ToHaveTextAsync("Ruth, room 4");
        await untraced.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Close the card", Exact = true }).ClickAsync();
        await Expect(untraced.Page.Locator("#card-status")).ToHaveTextAsync("Closed");
        await untraced.Page.GotoAsync(WorldPages.Collector);
        await Expect(untraced.Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions { Name = "Collector", Exact = true })).ToBeVisibleAsync();
        await Expect(untraced.Page.GetByRole(AriaRole.Listitem)).ToHaveCountAsync(0);
    }
}
