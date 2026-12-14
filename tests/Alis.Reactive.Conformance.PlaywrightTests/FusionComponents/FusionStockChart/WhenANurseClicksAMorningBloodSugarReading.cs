using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.FusionComponents;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenANurseClicksAMorningBloodSugarReading(string host) : FusionFixture(host)
{
    [Test]
    [FailsFor(Promises.M21_F75008.M21_X75008_0)]
    public async Task the_page_shows_the_reading_the_nurse_clicked()
    {
        var ward = await NewWorld();
        await ward.Page.GotoAsync(CarePages.BloodSugar);
        await Expect(ward.Page.Locator("#blood-sugar").GetByText("Blood sugar over the week", new LocatorGetByTextOptions { Exact = true })).ToBeVisibleAsync();
        await Expect(ward.Page.GetByRole(AriaRole.Status, new PageGetByRoleOptions { Name = "Reading", Exact = true })).ToHaveTextAsync("No reading");

        await ward.Page.Locator("#blood-sugar").GetByRole(AriaRole.Img, new LocatorGetByRoleOptions { Name = "Tue Jan 06 2026 00:00:00 GMT-0800 (Pacific Standard Time): 135, Morning", Exact = true }).ClickAsync();

        await Expect(ward.Page.GetByRole(AriaRole.Status, new PageGetByRoleOptions { Name = "Reading", Exact = true })).ToHaveTextAsync("135");
    }
}
