using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.ValuesAndSources;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenAReadPassesAnObjectWhoseThenGetterThrows(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M2_F1.M2_X65001_1)]
    public async Task the_read_goes_past_it_and_runs_no_then()
    {
        var unthenable = await NewWorld();
        await unthenable.Seed(Seed.TheComponentsVersion(ComponentVersion.Unthenable));
        await unthenable.Page.GotoAsync(BenchPages.AbsencePromise);
        await unthenable.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Name the outer", Exact = true }).ClickAsync();
        await Expect(unthenable.Page.Locator("#named")).ToHaveTextAsync("Outer");
        Assert.That(unthenable.ConsoleErrors, Is.Empty);

        var current = await NewWorld();
        await current.Page.GotoAsync(BenchPages.AbsencePromise);
        await current.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Name the outer", Exact = true }).ClickAsync();
        await Expect(current.Page.Locator("#named")).ToHaveTextAsync("Outer");
    }
}
