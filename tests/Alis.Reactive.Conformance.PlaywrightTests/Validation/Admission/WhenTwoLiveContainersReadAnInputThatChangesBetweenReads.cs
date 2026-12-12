using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.Validation;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenTwoLiveContainersReadAnInputThatChangesBetweenReads(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M8_F4.M8_X66005_0)]
    public async Task each_check_shows_the_binders_message_of_the_text_it_read()
    {
        var tally = await NewWorld();
        await tally.Page.GotoAsync(CarePages.DoseTally);
        var doses = tally.Page.GetByRole(AriaRole.Textbox, new PageGetByRoleOptions { Name = "Doses given", Exact = true });
        await doses.FillAsync("12a");
        await doses.PressAsync("Tab");
        await Expect(tally.Page.GetByText("The value '12a' is not valid for Count.", new PageGetByTextOptions { Exact = true })).ToBeVisibleAsync();

        await doses.FillAsync("30");
        await doses.PressAsync("Tab");
        await Expect(tally.Page.GetByText("Count fewer than 20 doses.", new PageGetByTextOptions { Exact = true })).ToBeVisibleAsync();
        await Expect(tally.Page.GetByText("The value '12a' is not valid for Count.", new PageGetByTextOptions { Exact = true })).ToBeHiddenAsync();
    }
}
