using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.Validation;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenADictionarysValueHoldsText(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M8_F3.M8_X49006_0)]
    public async Task net10s_binder_message_shows_beside_the_dose_and_nothing_is_sent()
    {
        var mistyped = await NewWorld();
        await mistyped.Page.GotoAsync(CarePages.DoseTimes);
        await mistyped.Page.GetByRole(AriaRole.Textbox, new PageGetByRoleOptions { Name = "Nurse", Exact = true }).FillAsync("Ada");
        await mistyped.Page.GetByRole(AriaRole.Group, new PageGetByRoleOptions { Name = "Morning dose", Exact = true })
            .GetByRole(AriaRole.Textbox, new LocatorGetByRoleOptions { Name = "Amount", Exact = true }).FillAsync("12a");
        await mistyped.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Save", Exact = true }).ClickAsync();
        await Expect(mistyped.Page.GetByRole(AriaRole.Group, new PageGetByRoleOptions { Name = "Morning dose", Exact = true })
            .GetByText("The value '12a' is not valid for Value.", new LocatorGetByTextOptions { Exact = true })).ToBeVisibleAsync();
        await Expect(mistyped.Page.Locator("#saved")).ToBeEmptyAsync();
        Assert.That(mistyped.SentTo(CareEndpoints.DoseTimesSaved), Is.EqualTo(0));

        var given = await NewWorld();
        await given.Page.GotoAsync(CarePages.DoseTimes);
        await given.Page.GetByRole(AriaRole.Textbox, new PageGetByRoleOptions { Name = "Nurse", Exact = true }).FillAsync("Ada");
        await given.Page.GetByRole(AriaRole.Group, new PageGetByRoleOptions { Name = "Morning dose", Exact = true })
            .GetByRole(AriaRole.Textbox, new LocatorGetByRoleOptions { Name = "Amount", Exact = true }).FillAsync("5");
        await given.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Save", Exact = true }).ClickAsync();
        await Expect(given.Page.Locator("#saved")).ToHaveTextAsync("Ada: am 5, pm 0");
        await Expect(given.Page.GetByRole(AriaRole.Listitem)).ToHaveCountAsync(0);
    }
}
