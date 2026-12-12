using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.FusionComponents;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenStaffClickAWardOnTheAdmissionsFlow(string host) : FusionFixture(host)
{
    [Test]
    [FailsFor(Promises.M21_F75009.M21_X75009_0)]
    public async Task the_page_shows_the_ward_staff_clicked()
    {
        var ward = await NewWorld();
        await ward.Page.GotoAsync(CarePages.AdmissionsFlow);
        await Expect(ward.Page.Locator("#admissions-flow").GetByText("Admissions by ward", new LocatorGetByTextOptions { Exact = true })).ToBeVisibleAsync();
        await Expect(ward.Page.GetByRole(AriaRole.Status, new PageGetByRoleOptions { Name = "Ward", Exact = true })).ToHaveTextAsync("No ward");

        await ward.Page.Locator("#admissions-flow").GetByRole(AriaRole.Region, new LocatorGetByRoleOptions { Name = "Ward B", Exact = true }).ClickAsync();

        await Expect(ward.Page.GetByRole(AriaRole.Status, new PageGetByRoleOptions { Name = "Ward", Exact = true })).ToHaveTextAsync("Ward B");
    }
}
