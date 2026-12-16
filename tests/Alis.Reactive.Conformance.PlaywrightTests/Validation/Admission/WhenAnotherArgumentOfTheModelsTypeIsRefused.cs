using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.Validation;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenAnotherArgumentOfTheModelsTypeIsRefused(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M8_F4.M8_X66004_0)]
    public async Task the_check_passes_the_note_and_the_action_reads_its_own_refusal_of_the_filter()
    {
        var abc = await NewWorld();
        await abc.Page.GotoAsync(CarePages.FilteredNotes);
        await abc.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Save the note filtered by abc", Exact = true }).ClickAsync();
        await Expect(abc.Page.Locator("#noted")).ToHaveTextAsync("Bed by the window, filtered by a count it refused");

        var three = await NewWorld();
        await three.Page.GotoAsync(CarePages.FilteredNotes);
        await three.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Save the note filtered by 3", Exact = true }).ClickAsync();
        await Expect(three.Page.Locator("#noted")).ToHaveTextAsync("Bed by the window, filtered by 3");
    }
}
