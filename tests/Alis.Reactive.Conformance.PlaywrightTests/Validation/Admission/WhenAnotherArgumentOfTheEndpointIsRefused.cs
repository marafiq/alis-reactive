using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.Validation;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenAnotherArgumentOfTheEndpointIsRefused(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M8_F4.M8_X49005_0)]
    public async Task the_check_passes_the_note_and_the_action_reads_its_own_refusal_of_the_page()
    {
        var pageZero = await NewWorld();
        await pageZero.Page.GotoAsync(CarePages.PagedNotes);
        await pageZero.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Save the note on page 0", Exact = true }).ClickAsync();
        await Expect(pageZero.Page.Locator("#noted")).ToHaveTextAsync("Bed by the window, page 1");

        var pageTwo = await NewWorld();
        await pageTwo.Page.GotoAsync(CarePages.PagedNotes);
        await pageTwo.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Save the note on page 2", Exact = true }).ClickAsync();
        await Expect(pageTwo.Page.Locator("#noted")).ToHaveTextAsync("Bed by the window, page 2");
    }
}
