using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.FusionComponents;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenStaffOpenARibbonTab(string host) : FusionFixture(host)
{
    [Test]
    [FailsFor(Promises.M21_F73002.M21_X73002_0)]
    public async Task the_ribbon_names_the_tab_staff_opened()
    {
        var ribbon = await NewWorld();
        await ribbon.Page.GotoAsync(CarePages.CareRecordRibbon);
        await Expect(ribbon.Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions { Name = "Care record ribbon", Exact = true })).ToBeVisibleAsync();
        var opened = ribbon.Page.GetByRole(AriaRole.Status, new PageGetByRoleOptions { Name = "Opened tab", Exact = true });
        await Expect(opened).ToHaveTextAsync("None");

        await ribbon.Page.GetByRole(AriaRole.Tab, new PageGetByRoleOptions { Name = "Insert", Exact = true }).ClickAsync();
        await Expect(opened).ToHaveTextAsync("1");

        await ribbon.Page.GetByRole(AriaRole.Tab, new PageGetByRoleOptions { Name = "Home", Exact = true }).ClickAsync();
        await Expect(opened).ToHaveTextAsync("0");
    }
}
