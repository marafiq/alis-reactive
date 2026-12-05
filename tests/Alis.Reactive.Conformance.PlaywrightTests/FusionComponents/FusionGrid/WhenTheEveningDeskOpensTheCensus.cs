using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.FusionComponents;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenTheEveningDeskOpensTheCensus(string host) : FusionFixture(host)
{
    [Test]
    [FailsFor(Promises.M21_F23.M21_X291_0)]
    public async Task the_keyboard_reaches_the_last_resident_beyond_the_opening_window()
    {
        var desk = await NewWorld();
        await desk.Page.GotoAsync(CarePages.LargeCensus);
        var ada = desk.Page.GetByRole(AriaRole.Gridcell, new PageGetByRoleOptions { Name = "Ada A. Ahmed", Exact = true });
        var zora = desk.Page.GetByRole(AriaRole.Gridcell, new PageGetByRoleOptions { Name = "Zora X. Tan", Exact = true });

        var handover = desk.Page.GetByRole(AriaRole.Status, new PageGetByRoleOptions { Name = "Evening handover", Exact = true });
        await ada.ClickAsync();
        await Expect(handover).ToHaveTextAsync("Alder House, room 100 · Meet daughter at reception.");
        await Expect(zora).ToHaveCountAsync(0);
        await ada.PressAsync("Control+End");
        await Expect(desk.Page.GetByRole(AriaRole.Gridcell).Last).ToHaveTextAsync("Zora X. Tan");
        await Expect(ada).ToHaveCountAsync(0);

        await zora.ClickAsync();
        await Expect(handover).ToHaveTextAsync("Willow House, room 499 · Deliver the evening newspaper.");
    }

    [Test]
    [FailsFor(Promises.M21_F23.M21_X292_0)]
    public async Task finding_a_resident_opens_that_residents_evening_handover()
    {
        var desk = await NewWorld();
        await desk.Page.GotoAsync(CarePages.LargeCensus);
        var search = desk.Page.GetByRole(AriaRole.Textbox, new PageGetByRoleOptions { Name = "Name or census number", Exact = true });
        var find = desk.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Find resident", Exact = true });
        var cells = desk.Page.GetByRole(AriaRole.Gridcell);
        var handover = desk.Page.GetByRole(AriaRole.Status, new PageGetByRoleOptions { Name = "Evening handover", Exact = true });

        await search.FillAsync("C-1738");
        await find.ClickAsync();
        await Expect(cells).ToHaveTextAsync(["C-1738", "Maple House", "237", "Iris R. Diaz"]);
        await desk.Page.GetByRole(AriaRole.Gridcell, new PageGetByRoleOptions { Name = "Iris R. Diaz", Exact = true }).ClickAsync();
        await Expect(handover).ToHaveTextAsync("Maple House, room 237 · Meet daughter at reception.");

        await search.FillAsync("C-0942");
        await find.ClickAsync();
        await Expect(cells).ToHaveTextAsync(["C-0942", "Cedar House", "241", "Alma J. Evans"]);
        await desk.Page.GetByRole(AriaRole.Gridcell, new PageGetByRoleOptions { Name = "Alma J. Evans", Exact = true }).ClickAsync();
        await Expect(handover).ToHaveTextAsync("Cedar House, room 241 · Deliver the evening newspaper.");
    }
}
