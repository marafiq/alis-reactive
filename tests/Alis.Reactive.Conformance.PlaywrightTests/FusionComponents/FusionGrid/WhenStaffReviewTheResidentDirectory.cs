using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.FusionComponents;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenStaffReviewTheResidentDirectory(string host) : FusionFixture(host)
{
    [Test]
    [FailsFor(Promises.M21_F23.M21_X221_0)]
    public async Task the_paging_summary_reads_the_next_resident_page()
    {
        var desk = await NewWorld();
        await desk.Page.GotoAsync(CarePages.GridDirectory);
        var summary = desk.Page.GetByRole(AriaRole.Status, new PageGetByRoleOptions { Name = "Directory summary", Exact = true });
        await Expect(summary).ToHaveTextAsync("First on this page: Rose Shaw");
        await Expect(desk.Page.GetByRole(AriaRole.Gridcell, new() { Name = "Rose Shaw", Exact = true })).ToBeVisibleAsync();
        await desk.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Review next four", Exact = true }).ClickAsync();
        await Expect(summary).ToHaveTextAsync("First on this page: Owen Reed");
        await Expect(desk.Page.GetByRole(AriaRole.Gridcell, new PageGetByRoleOptions { Name = "Owen Reed", Exact = true })).ToBeVisibleAsync();
    }

    [Test]
    [FailsFor(Promises.M21_F23.M21_X222_0)]
    public async Task staff_review_the_resident_with_the_most_care_hours_first()
    {
        var desk = await NewWorld();
        await desk.Page.GotoAsync(CarePages.GridDirectory);
        var summary = desk.Page.GetByRole(AriaRole.Status, new PageGetByRoleOptions { Name = "Directory summary", Exact = true });
        await Expect(summary).ToHaveTextAsync("First on this page: Rose Shaw");
        await desk.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Most care hours first", Exact = true }).ClickAsync();
        await Expect(summary).ToHaveTextAsync("First on this page: Helen Ward");
        await Expect(desk.Page.GetByRole(AriaRole.Gridcell, new PageGetByRoleOptions { Name = "Helen Ward", Exact = true })).ToBeVisibleAsync();
    }

    [Test]
    [FailsFor(Promises.M21_F23.M21_X223_0)]
    public async Task the_directory_counts_only_visible_residents_after_search_and_clear()
    {
        var desk = await NewWorld();
        await desk.Page.GotoAsync(CarePages.GridDirectory);
        var summary = desk.Page.GetByRole(AriaRole.Status, new PageGetByRoleOptions { Name = "Directory summary", Exact = true });
        await desk.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Find Cedar residents", Exact = true }).ClickAsync();
        await Expect(summary).ToHaveTextAsync("Residents on this page: 3");
        await Expect(desk.Page.GetByRole(AriaRole.Gridcell, new() { Name = "Rose Shaw", Exact = true })).ToBeVisibleAsync();
        await Expect(desk.Page.GetByRole(AriaRole.Gridcell, new PageGetByRoleOptions { Name = "Inez Brooks", Exact = true })).ToBeVisibleAsync();
        await desk.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Show all residents", Exact = true }).ClickAsync();
        await Expect(summary).ToHaveTextAsync("Residents on this page: 4");
        await Expect(desk.Page.GetByRole(AriaRole.Gridcell, new PageGetByRoleOptions { Name = "Liam Bell", Exact = true })).ToBeVisibleAsync();
    }

    [Test]
    [FailsFor(Promises.M21_F23.M21_X224_0)]
    public async Task all_wing_groups_can_be_collapsed_and_reopened_together()
    {
        var desk = await NewWorld();
        await desk.Page.GotoAsync(CarePages.GridWings);
        var cedar = desk.Page.GetByRole(AriaRole.Gridcell, new PageGetByRoleOptions { Name = "Rose Shaw", Exact = true });
        var willow = desk.Page.GetByRole(AriaRole.Gridcell, new PageGetByRoleOptions { Name = "Liam Bell", Exact = true });
        await Expect(cedar).ToBeVisibleAsync();
        await Expect(willow).ToBeVisibleAsync();
        await desk.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Group by wing", Exact = true }).ClickAsync();
        await Expect(desk.Page.GetByText("Wing: Cedar - 3 items", new() { Exact = true })).ToBeVisibleAsync();
        await desk.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Collapse all wings", Exact = true }).ClickAsync();
        await Expect(cedar).ToBeHiddenAsync();
        await Expect(willow).ToBeHiddenAsync();
        await desk.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Expand all wings", Exact = true }).ClickAsync();
        await Expect(cedar).ToBeVisibleAsync();
        await Expect(willow).ToBeVisibleAsync();
    }

    [Test]
    [FailsFor(Promises.M21_F23.M21_X41004_0)]
    public async Task the_next_shift_receives_the_page_and_order_on_screen_when_the_directory_is_handed_over()
    {
        var desk = (await NewWorld()).Page;
        await desk.GotoAsync(CarePages.GridDirectory);
        var handover = desk.GetByRole(AriaRole.Button, new() { Name = "Hand over this directory" });
        var receipt = desk.GetByRole(AriaRole.Status, new() { Name = "Directory handover" });
        var initial = await desk.RunAndWaitForRequestAsync(() => handover.ClickAsync(), "**/grid/handover");
        Assert.That(initial.PostData, Is.EqualTo("{\"page\":1,\"size\":4,\"fields\":[],\"directions\":[]}"));
        await Expect(receipt).ToHaveTextAsync("Page 1, 4 residents per page, roster order.");
        await desk.GetByRole(AriaRole.Button, new() { Name = "Most care hours first" }).ClickAsync();
        await desk.GetByRole(AriaRole.Button, new() { Name = "Review next four" }).ClickAsync();
        await Expect(desk.GetByRole(AriaRole.Gridcell, new() { Name = "Rose Shaw", Exact = true })).ToBeVisibleAsync();
        var ordered = await desk.RunAndWaitForRequestAsync(() => handover.ClickAsync(), "**/grid/handover");
        Assert.That(ordered.PostData, Is.EqualTo("{\"page\":2,\"size\":4,\"fields\":[\"hours\"],\"directions\":[\"Descending\"]}"));
        await Expect(receipt).ToHaveTextAsync("Page 2, 4 residents per page, weekly care hours descending.");
        await desk.GetByRole(AriaRole.Button, new() { Name = "Find Cedar residents" }).ClickAsync();
        await Expect(desk.GetByRole(AriaRole.Button, new() { Name = "Review next four" })).ToBeHiddenAsync();
        await desk.GotoAsync(CarePages.GridDirectory);
        await Expect(receipt).ToHaveTextAsync("Page 2, 4 residents per page, weekly care hours descending.");
    }
}
