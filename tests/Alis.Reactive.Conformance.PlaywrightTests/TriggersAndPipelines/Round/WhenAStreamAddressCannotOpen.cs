using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.TriggersAndPipelines;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenAStreamAddressCannotOpen(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M1_F1.M1_X58005_0)]
    public async Task the_page_starts_its_handlers_and_logs_the_address_once()
    {
        var lounge = await NewWorld();
        await lounge.Page.GotoAsync(CarePages.LoungeBoard);
        await Expect(lounge.Page.Locator("#lounge-board")).ToHaveTextAsync("Board ready");
        await lounge.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Show the board", Exact = true }).ClickAsync();
        await Expect(lounge.Page.Locator("#lounge-shown")).ToHaveTextAsync("Shown");
        Assert.That(lounge.ConsoleErrors, Has.Count.EqualTo(1));
        Assert.That(lounge.ConsoleErrors.Single(), Does.StartWith("The stream 'http://[' did not open: "));
    }
}
