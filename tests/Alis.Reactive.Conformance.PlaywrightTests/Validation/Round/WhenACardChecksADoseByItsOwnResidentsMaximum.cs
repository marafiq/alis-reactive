using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.Validation;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenACardChecksADoseByItsOwnResidentsMaximum(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M8_F4.M8_X3_0)]
    public async Task bens_card_refuses_a_dose_over_bens_maximum_before_sending_while_ruths_page_gives_it()
    {
        var round = await NewWorld();
        await round.Page.GotoAsync(CarePages.PrescribedDoses);
        await round.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Open Ben's card", Exact = true }).ClickAsync();
        await round.Page.GetByRole(AriaRole.Group, new PageGetByRoleOptions { Name = "Ben's dose", Exact = true })
            .GetByRole(AriaRole.Textbox, new LocatorGetByRoleOptions { Name = "Amount", Exact = true }).FillAsync("8");
        await round.Page.GetByRole(AriaRole.Group, new PageGetByRoleOptions { Name = "Ben's dose", Exact = true })
            .GetByRole(AriaRole.Textbox, new LocatorGetByRoleOptions { Name = "Amount", Exact = true }).PressAsync("Tab");
        await Expect(round.Page.GetByRole(AriaRole.Group, new PageGetByRoleOptions { Name = "Ben's dose", Exact = true })
            .GetByText("Give at most the prescribed dose.", new LocatorGetByTextOptions { Exact = true })).ToBeVisibleAsync();
        await round.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Give Ben's dose", Exact = true }).ClickAsync();
        await Expect(round.Page.GetByRole(AriaRole.Region, new PageGetByRoleOptions { Name = "Ben", Exact = true })
            .GetByRole(AriaRole.Listitem)).ToHaveTextAsync(new[] { "Give at most the prescribed dose." });
        await Expect(round.Page.Locator("#bens-given")).ToBeEmptyAsync();
        Assert.That(round.SentTo(CareEndpoints.BensDoses), Is.EqualTo(0));

        await round.Page.GetByRole(AriaRole.Group, new PageGetByRoleOptions { Name = "Ruth's dose", Exact = true })
            .GetByRole(AriaRole.Textbox, new LocatorGetByRoleOptions { Name = "Amount", Exact = true }).FillAsync("8");
        await round.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Give Ruth's dose", Exact = true }).ClickAsync();
        await Expect(round.Page.Locator("#ruths-given")).ToHaveTextAsync("Ruth: 8 units");
    }
}
