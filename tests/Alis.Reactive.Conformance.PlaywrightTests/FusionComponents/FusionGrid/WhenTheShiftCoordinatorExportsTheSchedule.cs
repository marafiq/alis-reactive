using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.FusionComponents;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenTheShiftCoordinatorExportsTheSchedule(string host) : FusionFixture(host)
{
    [Test]
    [FailsFor(Promises.M21_F23.M21_X241_0)]
    public async Task the_xlsx_download_is_named_and_the_board_reports_the_command_finished()
    {
        var handoff = await NewWorld();
        await handoff.Page.GotoAsync(CarePages.EveningHandoff);
        var status = handoff.Page.GetByRole(AriaRole.Status, new PageGetByRoleOptions { Name = "Export status", Exact = true });
        await Expect(status).ToHaveTextAsync("Ready");
        var file = await handoff.Page.RunAndWaitForDownloadAsync(() => handoff.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Export to Excel", Exact = true }).ClickAsync());
        Assert.That(file.SuggestedFilename, Is.EqualTo("Export.xlsx"));
        await Expect(status).ToHaveTextAsync("Export command finished");
    }

    [Test]
    [FailsFor(Promises.M21_F23.M21_X242_0)]
    public async Task the_csv_download_is_named_and_the_board_reports_the_command_finished()
    {
        var handoff = await NewWorld();
        await handoff.Page.GotoAsync(CarePages.EveningHandoff);
        var status = handoff.Page.GetByRole(AriaRole.Status, new PageGetByRoleOptions { Name = "Export status", Exact = true });
        await Expect(status).ToHaveTextAsync("Ready");
        var file = await handoff.Page.RunAndWaitForDownloadAsync(() => handoff.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Export to CSV", Exact = true }).ClickAsync());
        Assert.That(file.SuggestedFilename, Is.EqualTo("Export.csv"));
        await Expect(status).ToHaveTextAsync("Export command finished");
    }

    [Test]
    [FailsFor(Promises.M21_F23.M21_X243_0)]
    public async Task the_pdf_download_is_named_and_the_board_reports_the_command_finished()
    {
        var handoff = await NewWorld();
        await handoff.Page.GotoAsync(CarePages.EveningHandoff);
        var status = handoff.Page.GetByRole(AriaRole.Status, new PageGetByRoleOptions { Name = "Export status", Exact = true });
        await Expect(status).ToHaveTextAsync("Ready");
        var file = await handoff.Page.RunAndWaitForDownloadAsync(() => handoff.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Export to PDF", Exact = true }).ClickAsync());
        Assert.That(file.SuggestedFilename, Is.EqualTo("Export.pdf"));
        await Expect(status).ToHaveTextAsync("Export command finished");
    }
}
