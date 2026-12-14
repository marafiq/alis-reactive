using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.FusionComponents;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenTransportBookingsAreSelected(string host) : FusionFixture(host)
{
    [Test]
    [FailsFor(Promises.M21_F23.M21_X311_0)]
    public async Task the_header_selects_and_clears_the_whole_local_roster_across_pages()
    {
        var desk = await NewWorld();
        await desk.Page.GotoAsync(CarePages.GridBulkActions);
        await HeaderCheckBox(desk.Page).ClickAsync();
        await desk.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Review passengers", Exact = true }).ClickAsync();
        await Expect(desk.Page.Locator("#passengers")).ToHaveTextAsync("Ada Brooks, Ben Ortiz, Cora Reed, Della Park");
        await HeaderCheckBox(desk.Page).ClickAsync();
        await desk.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Review passengers", Exact = true }).ClickAsync();
        await Expect(desk.Page.Locator("#passengers")).ToHaveTextAsync("No bookings selected.");
    }

    [Test]
    [FailsFor(Promises.M21_F23.M21_X313_0)]
    public async Task a_filtered_header_adds_every_matching_booking_and_keeps_an_earlier_choice()
    {
        var mixed = await NewWorld();
        await mixed.Page.GotoAsync(CarePages.GridBulkActions);
        await mixed.Page.GetByRole(AriaRole.Row).Filter(new LocatorFilterOptions { HasText = "Ben Ortiz" })
            .GetByRole(AriaRole.Gridcell).Filter(new LocatorFilterOptions { Has = mixed.Page.GetByLabel("Select row", new PageGetByLabelOptions { Exact = true }) }).ClickAsync();
        await mixed.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Clinic trips", Exact = true }).ClickAsync();
        await Expect(mixed.Page.GetByRole(AriaRole.Gridcell, new PageGetByRoleOptions { Name = "Cora Reed", Exact = true })).ToBeVisibleAsync();
        await HeaderCheckBox(mixed.Page).ClickAsync();
        await mixed.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Review passengers", Exact = true }).ClickAsync();
        await Expect(mixed.Page.Locator("#passengers")).ToHaveTextAsync("Ada Brooks, Ben Ortiz, Cora Reed, Della Park");

        var clinic = await NewWorld();
        await clinic.Page.GotoAsync(CarePages.GridBulkActions);
        await clinic.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Clinic trips", Exact = true }).ClickAsync();
        await Expect(clinic.Page.GetByRole(AriaRole.Gridcell, new PageGetByRoleOptions { Name = "Cora Reed", Exact = true })).ToBeVisibleAsync();
        await HeaderCheckBox(clinic.Page).ClickAsync();
        await clinic.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Review passengers", Exact = true }).ClickAsync();
        await Expect(clinic.Page.Locator("#passengers")).ToHaveTextAsync("Ada Brooks, Cora Reed, Della Park");
    }

    private static ILocator HeaderCheckBox(IPage page) => page.GetByRole(AriaRole.Columnheader)
        .Filter(new LocatorFilterOptions { Has = page.GetByLabel("Select all checkbox", new PageGetByLabelOptions { Exact = true }) });
}
