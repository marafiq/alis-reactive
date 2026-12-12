using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.ValuesAndSources;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenAMethodReturnsATaskWhereAValueWasDeclared(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M2_F1.M2_X50004_0)]
    public async Task the_call_stops_the_pipeline_and_the_console_names_the_method()
    {
        var tasked = await NewWorld();
        await tasked.Seed(Seed.TheComponentsVersion(ComponentVersion.Tasked));
        await tasked.Page.GotoAsync(BenchPages.AbsencePromise);
        await tasked.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Show", Exact = true }).ClickAsync();
        await Expect(tasked.Page.Locator("#shown")).ToHaveTextAsync("");
        await Expect(tasked.Page.Locator("#done")).ToHaveTextAsync("");
        Assert.That(tasked.ConsoleErrors, Is.EqualTo(new[] { "The method 'total' returned a promise where its declaration reads a value; a method that returns one is declared with MethodAsync." }));

        var current = await NewWorld();
        await current.Page.GotoAsync(BenchPages.AbsencePromise);
        await current.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Show", Exact = true }).ClickAsync();
        await Expect(current.Page.Locator("#shown")).ToHaveTextAsync("3");
        await Expect(current.Page.Locator("#done")).ToHaveTextAsync("after");
    }
}
