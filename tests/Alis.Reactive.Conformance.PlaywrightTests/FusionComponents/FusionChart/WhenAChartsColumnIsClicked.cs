using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.FusionComponents;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenAChartsColumnIsClicked(string host) : FusionFixture(host)
{
    [Test]
    [FailsFor(Promises.M21_F71001.M21_X74003_0)]
    public async Task the_page_hears_the_click_on_the_noon_column()
    {
        var ward = await NewWorld();
        await ward.Page.GotoAsync(CarePages.IntakeColumns);
        await Expect(ward.Page.Locator("#intake-columns").GetByText("Fluid intake by hour", new LocatorGetByTextOptions { Exact = true })).ToBeVisibleAsync();
        await Expect(ward.Page.Locator("#intake-columns-point")).ToHaveTextAsync("No column");

        await ward.Page.Locator("#intake-columns").GetByRole(AriaRole.Img, new LocatorGetByRoleOptions { Name = "12:400, Taken", Exact = true }).ClickAsync();

        await Expect(ward.Page.Locator("#intake-columns-point")).ToHaveTextAsync("400");
    }
}
