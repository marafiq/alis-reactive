using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.FusionComponents;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenStaffPrepareTheHandoverLayout(string host) : FusionFixture(host)
{
    [Test]
    [FailsFor(Promises.M21_F23.M21_X18301_0)]
    public async Task the_location_column_moves_and_uses_its_new_heading()
    {
        var desk = await NewWorld();
        await desk.Page.GotoAsync(CarePages.GridReportLayout);
        var headers = desk.Page.GetByRole(AriaRole.Columnheader);
        await Expect(headers).ToHaveTextAsync(new[] { "Resident", "Room", "Visit", "Transport note" }, new() { UseInnerText = true });

        await desk.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Put location first", Exact = true }).ClickAsync();
        await Expect(headers).ToHaveTextAsync(new[] { "Location", "Resident", "Visit", "Transport note" }, new() { UseInnerText = true });

        await desk.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Put resident first", Exact = true }).ClickAsync();
        await Expect(headers).ToHaveTextAsync(new[] { "Resident", "Location", "Visit", "Transport note" }, new() { UseInnerText = true });
    }

    [Test]
    [FailsFor(Promises.M21_F23.M21_X18302_0)]
    public async Task the_shared_handover_keeps_the_hidden_column_in_its_layout_inventory()
    {
        var desk = await NewWorld();
        await desk.Page.GotoAsync(CarePages.GridReportLayout);
        var summary = desk.Page.GetByRole(AriaRole.Status, new PageGetByRoleOptions { Name = "Layout details", Exact = true });
        var headers = desk.Page.GetByRole(AriaRole.Columnheader);

        await desk.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Shared handover", Exact = true }).ClickAsync();
        await Expect(headers).ToHaveTextAsync(new[] { "Resident", "Room", "Visit" }, new() { UseInnerText = true });
        await Expect(summary).ToHaveTextAsync("Showing 3 of 4 fields. Hidden: Transport note.");

        await desk.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Staff handover", Exact = true }).ClickAsync();
        await Expect(headers).ToHaveTextAsync(new[] { "Resident", "Room", "Visit", "Transport note" }, new() { UseInnerText = true });
        await Expect(summary).ToHaveTextAsync("Showing 4 of 4 fields. Hidden: none.");
    }

    [Test]
    [FailsFor(Promises.M21_F23.M21_X18303_0)]
    public async Task the_report_uses_the_fields_visible_when_staff_prepare_it()
    {
        var desk = await NewWorld();
        await desk.Page.GotoAsync(CarePages.GridReportLayout);
        var prepare = desk.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Prepare handover report", Exact = true });
        var receipt = desk.Page.GetByRole(AriaRole.Status, new PageGetByRoleOptions { Name = "Handover report", Exact = true });

        var staff = await desk.Page.RunAndWaitForRequestAsync(() => prepare.ClickAsync(), "**/report-layout/fields");
        Assert.That(staff.PostData, Is.EqualTo("{\"fields\":[\"resident\",\"room\",\"visit\",\"transportNote\"]}"));
        await Expect(receipt).ToHaveTextAsync("Handover fields: Resident, Room, Visit, Transport note.");

        await desk.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Shared handover", Exact = true }).ClickAsync();
        var shared = await desk.Page.RunAndWaitForRequestAsync(() => prepare.ClickAsync(), "**/report-layout/fields");
        Assert.That(shared.PostData, Is.EqualTo("{\"fields\":[\"resident\",\"room\",\"visit\"]}"));
        await Expect(receipt).ToHaveTextAsync("Handover fields: Resident, Room, Visit.");
    }
}
