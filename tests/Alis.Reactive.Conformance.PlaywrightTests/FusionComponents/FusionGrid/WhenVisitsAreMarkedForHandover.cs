using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.FusionComponents;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenVisitsAreMarkedForHandover(string host) : FusionFixture(host)
{
    [Test]
    [FailsFor(Promises.M21_F23.M21_X321_0)]
    public async Task the_handover_lists_only_the_visits_marked_in_the_schedule()
    {
        var schedule = (await NewWorld()).Page;
        await schedule.GotoAsync(CarePages.GridCellReview);
        await schedule.GetByRole(AriaRole.Button, new() { Name = "Mark Oak wing mornings" }).ClickAsync();
        await Expect(schedule.GetByRole(AriaRole.Gridcell, new() { Selected = true })).ToHaveTextAsync(["Breakfast support", "Courtyard walk", "Dressing support", "Reading visit"]);
        await schedule.GetByRole(AriaRole.Button, new() { Name = "Preview handover" }).ClickAsync();
        await Expect(schedule.GetByRole(AriaRole.Status, new() { Name = "Handover preview", Exact = true })).ToHaveTextAsync("Mara Ellis: Breakfast support, Courtyard walk. Hugo Ives: Dressing support, Reading visit.");

        await schedule.GetByRole(AriaRole.Gridcell, new() { Name = "Speech practice", Exact = true }).ClickAsync();
        await schedule.GetByRole(AriaRole.Button, new() { Name = "Preview handover" }).ClickAsync();
        await Expect(schedule.GetByRole(AriaRole.Status, new() { Name = "Handover preview", Exact = true })).ToHaveTextAsync("Nina Rao: Speech practice.");
    }

    [Test]
    [FailsFor(Promises.M21_F23.M21_X322_0)]
    public async Task clearing_the_visit_marks_keeps_the_selected_resident()
    {
        var schedule = (await NewWorld()).Page;
        await schedule.GotoAsync(CarePages.GridCellReview);
        var nina = schedule.GetByRole(AriaRole.Row).Filter(new() { Has = schedule.GetByRole(AriaRole.Gridcell, new() { Name = "Nina Rao", Exact = true }) });
        await schedule.GetByRole(AriaRole.Gridcell, new() { Name = "Nina Rao", Exact = true }).ClickAsync();
        await schedule.GetByRole(AriaRole.Button, new() { Name = "Mark Oak wing mornings" }).ClickAsync();
        await Expect(schedule.GetByRole(AriaRole.Row).Filter(new() { HasText = "Oak" }).GetByRole(AriaRole.Gridcell, new() { Selected = true })).ToHaveTextAsync(["Breakfast support", "Courtyard walk", "Dressing support", "Reading visit"]);
        await Expect(nina).ToHaveAttributeAsync("aria-selected", "true");
        await schedule.GetByRole(AriaRole.Button, new() { Name = "Clear visit marks" }).ClickAsync();
        await Expect(schedule.GetByRole(AriaRole.Row).Filter(new() { HasText = "Oak" }).GetByRole(AriaRole.Gridcell, new() { Selected = true })).ToHaveCountAsync(0);
        await schedule.GetByRole(AriaRole.Button, new() { Name = "Preview handover" }).ClickAsync();
        await Expect(schedule.GetByRole(AriaRole.Status, new() { Name = "Handover preview", Exact = true })).ToHaveTextAsync("No visits marked for handover.");
        await Expect(nina).ToHaveAttributeAsync("aria-selected", "true");
    }

    [Test]
    [FailsFor(Promises.M21_F23.M21_X323_0)]
    public async Task the_speech_practice_shortcut_marks_only_its_visit()
    {
        var schedule = (await NewWorld()).Page;
        await schedule.GotoAsync(CarePages.GridCellReview);
        var marked = schedule.GetByRole(AriaRole.Gridcell, new() { Selected = true });
        await schedule.GetByRole(AriaRole.Button, new() { Name = "Mark Oak wing mornings" }).ClickAsync();
        await Expect(marked).ToHaveTextAsync(["Breakfast support", "Courtyard walk", "Dressing support", "Reading visit"]);
        await schedule.GetByRole(AriaRole.Button, new() { Name = "Mark Pine speech practice" }).ClickAsync();
        await Expect(marked).ToHaveTextAsync(["Speech practice"]);
        await schedule.GetByRole(AriaRole.Button, new() { Name = "Preview handover" }).ClickAsync();
        await Expect(schedule.GetByRole(AriaRole.Status, new() { Name = "Handover preview", Exact = true })).ToHaveTextAsync("Nina Rao: Speech practice.");
    }

    [Test]
    [FailsFor(Promises.M21_F23.M21_X41001_0)]
    public async Task clearing_the_resident_selection_preserves_the_escort_visits_in_the_handover()
    {
        var schedule = (await NewWorld()).Page;
        await schedule.GotoAsync(CarePages.GridCellReview);
        var residents = schedule.GetByRole(AriaRole.Row, new() { Selected = true });
        var visits = schedule.GetByRole(AriaRole.Gridcell, new() { Selected = true });
        await schedule.GetByRole(AriaRole.Gridcell, new() { Name = "Hugo Ives", Exact = true }).ClickAsync();
        await Expect(residents).ToHaveCountAsync(1);
        await schedule.GetByRole(AriaRole.Button, new() { Name = "Mark escort visits" }).ClickAsync();
        await Expect(residents).ToHaveCountAsync(1);
        await schedule.GetByRole(AriaRole.Button, new() { Name = "Clear resident selection" }).ClickAsync();
        await Expect(residents).ToHaveCountAsync(0);
        await Expect(visits).ToHaveTextAsync(["Breakfast support", "Speech practice"]);
        await schedule.GetByRole(AriaRole.Button, new() { Name = "Preview handover" }).ClickAsync();
        await Expect(schedule.GetByRole(AriaRole.Status, new() { Name = "Handover preview" })).ToHaveTextAsync("Mara Ellis: Breakfast support. Nina Rao: Speech practice.");
    }

    [Test]
    [FailsFor(Promises.M21_F23.M21_X41002_0)]
    public async Task staff_can_keep_remove_and_restore_the_courtyard_walk_in_the_handover()
    {
        var schedule = (await NewWorld()).Page;
        await schedule.GotoAsync(CarePages.GridCellReview);
        var choose = schedule.GetByRole(AriaRole.Button, new() { Name = "Choose courtyard walk" });
        var toggle = schedule.GetByRole(AriaRole.Button, new() { Name = "Include or remove courtyard walk" });
        var preview = schedule.GetByRole(AriaRole.Button, new() { Name = "Preview handover" });
        var handover = schedule.GetByRole(AriaRole.Status, new() { Name = "Handover preview" });
        await choose.ClickAsync();
        await choose.ClickAsync();
        await preview.ClickAsync();
        await Expect(handover).ToHaveTextAsync("Mara Ellis: Courtyard walk.");
        await toggle.ClickAsync();
        await preview.ClickAsync();
        await Expect(handover).ToHaveTextAsync("No visits marked for handover.");
        await toggle.ClickAsync();
        await preview.ClickAsync();
        await Expect(handover).ToHaveTextAsync("Mara Ellis: Courtyard walk.");
    }
}
