using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.InputsAndIds;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenASkinTemperatureIsTypedWithAFraction(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M7_F3.M7_X51001_0)]
    public async Task the_fraction_is_sent_and_a_text_no_half_holds_shows_the_binders_message_before_sending()
    {
        var round = await NewWorld();
        await round.Page.GotoAsync(CarePages.WarmthCheck);
        await round.Page.GetByRole(AriaRole.Textbox, new PageGetByRoleOptions { Name = "Skin temperature", Exact = true }).FillAsync("36.5x");
        await round.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Save", Exact = true }).ClickAsync();
        await Expect(round.Page.GetByRole(AriaRole.Group, new PageGetByRoleOptions { Name = "Skin temperature", Exact = true })
            .GetByText("The value '36.5x' is not valid for Temperature.", new LocatorGetByTextOptions { Exact = true })).ToBeVisibleAsync();
        await Expect(round.Page.Locator("#saved")).ToBeEmptyAsync();
        Assert.That(round.SentTo(CareEndpoints.WarmthChecks), Is.EqualTo(0));
        await round.Page.GetByRole(AriaRole.Textbox, new PageGetByRoleOptions { Name = "Skin temperature", Exact = true }).FillAsync("36.5");
        await round.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Save", Exact = true }).ClickAsync();
        await Expect(round.Page.Locator("#saved")).ToHaveTextAsync("Ada Brooks 36.5");
    }
}
