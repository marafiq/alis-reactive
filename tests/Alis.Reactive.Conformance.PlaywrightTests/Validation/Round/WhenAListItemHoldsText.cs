using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.Validation;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenAListItemHoldsText(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M8_F3.M8_X49007_0)]
    public async Task net10s_binder_message_shows_beside_the_item_and_nothing_is_sent()
    {
        var mistyped = await NewWorld();
        await mistyped.Page.GotoAsync(CarePages.LeastDoseRound);
        await mistyped.Page.GetByRole(AriaRole.Group, new PageGetByRoleOptions { Name = "First dose", Exact = true })
            .GetByRole(AriaRole.Textbox, new LocatorGetByRoleOptions { Name = "Amount", Exact = true }).FillAsync("12a");
        await mistyped.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Save", Exact = true }).ClickAsync();
        await Expect(mistyped.Page.GetByRole(AriaRole.Group, new PageGetByRoleOptions { Name = "First dose", Exact = true })
            .GetByText("The value '12a' is not valid.", new LocatorGetByTextOptions { Exact = true })).ToBeVisibleAsync();
        await Expect(mistyped.Page.Locator("#saved")).ToBeEmptyAsync();
        Assert.That(mistyped.SentTo(CareEndpoints.LeastDoseRounds), Is.EqualTo(0));

        var given = await NewWorld();
        await given.Page.GotoAsync(CarePages.LeastDoseRound);
        await given.Page.GetByRole(AriaRole.Group, new PageGetByRoleOptions { Name = "First dose", Exact = true })
            .GetByRole(AriaRole.Textbox, new LocatorGetByRoleOptions { Name = "Amount", Exact = true }).FillAsync("5");
        await given.Page.GetByRole(AriaRole.Group, new PageGetByRoleOptions { Name = "Second dose", Exact = true })
            .GetByRole(AriaRole.Textbox, new LocatorGetByRoleOptions { Name = "Amount", Exact = true }).FillAsync("6");
        await given.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Save", Exact = true }).ClickAsync();
        await Expect(given.Page.Locator("#saved")).ToHaveTextAsync("5, 6");
        await Expect(given.Page.GetByRole(AriaRole.Listitem)).ToHaveCountAsync(0);
    }
}
