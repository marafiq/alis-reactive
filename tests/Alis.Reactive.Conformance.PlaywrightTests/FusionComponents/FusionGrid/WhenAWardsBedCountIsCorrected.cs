using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.FusionComponents;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenAWardsBedCountIsCorrected(string host) : FusionFixture(host)
{
    [Test]
    [FailsFor(Promises.M21_F23.M21_X211_0)]
    public async Task zero_beds_shows_the_validators_message_and_sends_nothing_and_one_bed_saves()
    {
        var board = await NewWorld();
        await board.Page.GotoAsync(CarePages.WardBedCounts);
        var grid = board.Page.GetByRole(AriaRole.Grid);
        var beds = grid.GetByRole(AriaRole.Spinbutton);
        var save = board.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Save bed counts", Exact = true });
        var status = board.Page.GetByRole(AriaRole.Status, new PageGetByRoleOptions { Name = "Bed count status", Exact = true });

        await grid.GetByRole(AriaRole.Gridcell, new LocatorGetByRoleOptions { Name = "2", Exact = true }).DblClickAsync();
        await beds.PressAsync("ControlOrMeta+a");
        await beds.PressAsync("0");
        await beds.PressAsync("Enter");
        await save.ClickAsync();

        await Expect(board.Page.GetByText("'Beds' must be greater than '0'.", new PageGetByTextOptions { Exact = true })).ToBeVisibleAsync();
        await Expect(status).ToHaveTextAsync("No bed counts saved");
        Assert.That(board.SentTo(CareEndpoints.WardBedCounts), Is.EqualTo(0));

        await grid.GetByRole(AriaRole.Gridcell, new LocatorGetByRoleOptions { Name = "0", Exact = true }).DblClickAsync();
        await beds.PressAsync("ControlOrMeta+a");
        await beds.PressAsync("1");
        await beds.PressAsync("Enter");
        await save.ClickAsync();

        await Expect(status).ToHaveTextAsync("Saved East wing · 1 bed");
        Assert.That(board.SentTo(CareEndpoints.WardBedCounts), Is.EqualTo(1));
    }
}
