using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.TriggersAndPipelines;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenTheReaderOpensAnApartmentOnADeskThatHandlesOpened(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M1_F2.M1_X4_3)]
    public async Task the_readers_bubbling_opened_runs_no_handler_and_the_button_that_raises_opened_runs_it()
    {
        var reception = await NewWorld();
        await reception.Page.GotoAsync(CarePages.ReceptionDoor);
        await reception.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Open with room", Exact = true }).ClickAsync();
        await Expect(reception.Page.Locator("#door-apartment")).ToHaveTextAsync("4B");
        await Expect(reception.Page.Locator("#visitor-book")).ToHaveTextAsync("closed");
        await reception.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Open the visitor book", Exact = true }).ClickAsync();
        await Expect(reception.Page.Locator("#visitor-book")).ToHaveTextAsync("open");
    }
}
