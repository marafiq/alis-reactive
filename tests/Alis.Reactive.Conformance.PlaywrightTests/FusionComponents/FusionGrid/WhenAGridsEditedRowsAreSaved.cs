using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.FusionComponents;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenAGridsEditedRowsAreSaved(string host) : FusionFixture(host)
{
    [Test]
    [FailsFor(Promises.M21_F23.M21_X208_0)]
    public async Task the_changed_rows_are_posted_as_the_grid_holds_them_each_date_as_its_wire_text()
    {
        var edited = await NewWorld();
        await edited.Page.GotoAsync(CarePages.ChargeCorrections);
        await edited.Page.GetByRole(AriaRole.Gridcell, new PageGetByRoleOptions { Name = "11/11/2026", Exact = true }).DblClickAsync();
        await Expect(edited.Page.GetByRole(AriaRole.Grid).GetByRole(AriaRole.Combobox)).ToHaveValueAsync("11/11/2026");
        await edited.Page.GetByRole(AriaRole.Grid).GetByRole(AriaRole.Combobox).FillAsync("11/20/2026");
        await edited.Page.GetByRole(AriaRole.Grid).GetByRole(AriaRole.Combobox).PressAsync("Enter");
        var saved = await edited.Page.RunAndWaitForRequestAsync(() => edited.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Save corrections", Exact = true }).ClickAsync(), "**/charge-corrections/saved");
        Assert.That(saved.Method, Is.EqualTo("POST"));
        Assert.That(saved.PostData, Is.EqualTo("{\"changed\":[{\"residentId\":\"R-102\",\"name\":\"Rose\",\"dueOn\":\"2026-11-20\",\"amount\":40,\"status\":1}]}"));
        await Expect(edited.Page.Locator("#saved")).ToHaveTextAsync("Saved Rose due 2026-11-20T00:00 at 40 Paid");

        var unedited = await NewWorld();
        await unedited.Page.GotoAsync(CarePages.ChargeCorrections);
        var nothing = await unedited.Page.RunAndWaitForRequestAsync(() => unedited.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Save corrections", Exact = true }).ClickAsync(), "**/charge-corrections/saved");
        Assert.That(nothing.PostData, Is.EqualTo("{\"changed\":[]}"));
        await Expect(unedited.Page.Locator("#saved")).ToHaveTextAsync("No charges changed");
    }

    [Test]
    [FailsFor(Promises.M21_F23.M21_X261_0)]
    public async Task two_resident_date_corrections_are_sent_and_confirmed_together()
    {
        var desk = await NewWorld();
        await desk.Page.GotoAsync(CarePages.ChargeCorrections);
        var grid = desk.Page.GetByRole(AriaRole.Grid);
        var editor = grid.GetByRole(AriaRole.Combobox);

        await grid.GetByRole(AriaRole.Gridcell, new LocatorGetByRoleOptions { Name = "11/10/2026", Exact = true }).DblClickAsync();
        await editor.FillAsync("11/18/2026");
        await editor.PressAsync("Enter");
        await Expect(grid.GetByRole(AriaRole.Gridcell, new LocatorGetByRoleOptions { Name = "11/18/2026", Exact = true })).ToBeVisibleAsync();

        await Expect(editor).ToHaveValueAsync("11/11/2026");
        await editor.FillAsync("11/20/2026");
        await editor.PressAsync("Enter");
        await Expect(grid.GetByRole(AriaRole.Gridcell, new LocatorGetByRoleOptions { Name = "11/20/2026", Exact = true })).ToBeVisibleAsync();

        var confirmation = desk.Page.Locator("#saved");
        await Expect(confirmation).ToHaveTextAsync("-");
        var posted = await desk.Page.RunAndWaitForRequestAsync(() => desk.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Save corrections", Exact = true }).ClickAsync(), "**/charge-corrections/saved");
        Assert.That(posted.PostData, Is.EqualTo("{\"changed\":[{\"residentId\":\"R-101\",\"name\":\"Ada\",\"dueOn\":\"2026-11-18\",\"amount\":12.5,\"status\":0},{\"residentId\":\"R-102\",\"name\":\"Rose\",\"dueOn\":\"2026-11-20\",\"amount\":40,\"status\":1}]}"));
        await Expect(confirmation).ToHaveTextAsync("Saved Ada due 2026-11-18T00:00 at 12.5 Due; Saved Rose due 2026-11-20T00:00 at 40 Paid");
    }
}
