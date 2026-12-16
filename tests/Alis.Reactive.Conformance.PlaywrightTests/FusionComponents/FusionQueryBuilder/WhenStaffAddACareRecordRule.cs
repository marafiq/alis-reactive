using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.FusionComponents;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenStaffAddACareRecordRule(string host) : FusionFixture(host)
{
    [Test]
    [FailsFor(Promises.M21_F73001.M21_X73001_0)]
    public async Task the_filter_names_the_change_staff_made()
    {
        var filter = await NewWorld();
        await filter.Page.GotoAsync(CarePages.CareRecordFilter);
        await Expect(filter.Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions { Name = "Care record filter", Exact = true })).ToBeVisibleAsync();
        var change = filter.Page.GetByRole(AriaRole.Status, new PageGetByRoleOptions { Name = "Last change", Exact = true });
        await Expect(change).ToHaveTextAsync("No change");

        await filter.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "dropdownbutton", Exact = true }).ClickAsync();
        await filter.Page.GetByRole(AriaRole.Menuitem, new PageGetByRoleOptions { Name = "Add Condition", Exact = true }).ClickAsync();

        await Expect(change).ToHaveTextAsync("insertRule");
    }
}
