using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.PartialsAndSlots;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenACoordinatorEditsTheMedicationOrders(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M9_F2.M9_X190_0)]
    public async Task adding_a_prescription_preserves_the_existing_row_and_saves_the_new_identity()
    {
        var world = await NewWorld();
        await world.Page.GotoAsync(CarePages.MoveIn);
        await world.Page.GetByRole(AriaRole.Textbox, new PageGetByRoleOptions { Name = "Proposed drug code", Exact = true }).FillAsync("AZI");
        await world.Page.GetByRole(AriaRole.Textbox, new PageGetByRoleOptions { Name = "Proposed dose", Exact = true }).FillAsync("250");
        await world.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Add medication", Exact = true }).ClickAsync();
        await Expect(world.Page.Locator("#medication-status")).ToHaveTextAsync("Medications saved: MEDICATIONS8");
        await Expect(world.Page.GetByRole(AriaRole.List, new PageGetByRoleOptions { Name = "Medication orders on file", Exact = true }).GetByRole(AriaRole.Listitem)).ToHaveTextAsync(new[] { "M1: Aspirin 75.00 mg (Morning).", "M2: Azithromycin 250.00 mg (Morning)." });
        await world.Page.GotoAsync(CarePages.MoveIn);
        await Expect(world.Page.GetByRole(AriaRole.List, new PageGetByRoleOptions { Name = "Medication orders on file", Exact = true }).GetByRole(AriaRole.Listitem)).ToHaveTextAsync(new[] { "M1: Aspirin 75.00 mg (Morning).", "M2: Azithromycin 250.00 mg (Morning)." });
        await Expect(world.Page.Locator("#saved-version")).ToHaveTextAsync("8");
        await Expect(world.Page.Locator("#round-doses-on-file")).ToHaveTextAsync("Minimum 0.50 mg. Rounds: 0.50, 1.00, unassigned.");
    }

    [Test]
    [FailsFor(Promises.M9_F2.M9_X193_0)]
    public async Task an_unreachable_medication_save_leaves_the_chart_as_it_was()
    {
        var world = await NewWorld();
        await world.Page.GotoAsync(CarePages.MoveIn);
        await world.Seed(MoveInChanges.TheEndpointDropsItsConnection(CareEndpoints.MoveInMedications));
        await world.Page.GetByRole(AriaRole.Textbox, new PageGetByRoleOptions { Name = "Proposed drug code", Exact = true }).FillAsync("AZI");
        await world.Page.GetByRole(AriaRole.Textbox, new PageGetByRoleOptions { Name = "Proposed dose", Exact = true }).FillAsync("250");
        await world.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Add medication", Exact = true }).ClickAsync();
        await Expect(world.Page.Locator("#medication-status")).ToHaveTextAsync("Medication save unavailable.");
        await Expect(world.Page.GetByRole(AriaRole.List, new PageGetByRoleOptions { Name = "Medication orders on file", Exact = true }).GetByRole(AriaRole.Listitem)).ToHaveTextAsync(new[] { "M1: Aspirin 75.00 mg (Morning)." });
        await world.Page.GotoAsync(CarePages.MoveIn);
        await Expect(world.Page.GetByRole(AriaRole.List, new PageGetByRoleOptions { Name = "Medication orders on file", Exact = true }).GetByRole(AriaRole.Listitem)).ToHaveTextAsync(new[] { "M1: Aspirin 75.00 mg (Morning)." });
        await Expect(world.Page.Locator("#saved-version")).ToHaveTextAsync("7");
    }
}
