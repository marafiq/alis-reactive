using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.FusionComponents;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenAFluidTargetStartsUnderTheViewsCulture(string host) : FusionFixture(host)
{
    [Test]
    [FailsFor(Promises.M21_F48.M21_X43002_0)]
    public async Task the_area_shows_the_cultures_number_text_and_a_save_keeps_the_target_the_model_holds()
    {
        var german = await NewWorld();
        await german.Page.GotoAsync(CarePages.ProfileFiguresInGerman);
        await Expect(german.Page.GetByRole(AriaRole.Group, new PageGetByRoleOptions { Name = "Daily fluid target", Exact = true }).GetByRole(AriaRole.Textbox)).ToHaveValueAsync("1750,5");
        await german.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Save", Exact = true }).ClickAsync();
        await Expect(german.Page.Locator("#saved-fluid-target")).ToHaveTextAsync("1750.5");

        var english = await NewWorld();
        await english.Page.GotoAsync(CarePages.ProfileFigures);
        await Expect(english.Page.GetByRole(AriaRole.Group, new PageGetByRoleOptions { Name = "Daily fluid target", Exact = true }).GetByRole(AriaRole.Textbox)).ToHaveValueAsync("1750.5");
        await english.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Save", Exact = true }).ClickAsync();
        await Expect(english.Page.Locator("#saved-fluid-target")).ToHaveTextAsync("1750.5");
    }
}
