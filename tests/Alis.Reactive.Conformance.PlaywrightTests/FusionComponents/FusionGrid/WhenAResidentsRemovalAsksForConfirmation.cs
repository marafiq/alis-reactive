using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.FusionComponents;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenAResidentsRemovalAsksForConfirmation(string host) : FusionFixture(host)
{
    [Test]
    [FailsFor(Promises.M21_F23.M21_X76001_0)]
    public async Task the_page_shows_its_notice_as_the_grids_confirm_dialog_opens()
    {
        var removals = (await NewWorld()).Page;
        await removals.GotoAsync(CarePages.ResidentRemovals);
        var notice = removals.GetByRole(AriaRole.Status, new() { Name = "Removal notice", Exact = true });

        await removals.GetByRole(AriaRole.Button, new() { Name = "Delete", Exact = true }).ClickAsync();

        await Expect(removals.GetByText("No records selected for delete operation", new() { Exact = true })).ToBeVisibleAsync();
        await Expect(notice).ToHaveTextAsync("No removal asked");

        await removals.GetByRole(AriaRole.Button, new() { Name = "OK", Exact = true }).ClickAsync();
        await removals.GetByRole(AriaRole.Gridcell, new() { Name = "Ann", Exact = true }).ClickAsync();
        await removals.GetByRole(AriaRole.Button, new() { Name = "Delete", Exact = true }).ClickAsync();

        await Expect(removals.GetByText("Are you sure you want to Delete Record?", new() { Exact = true })).ToBeVisibleAsync();
        await Expect(notice).ToHaveTextAsync("Removing a resident also cancels their booked visits.");
    }
}
