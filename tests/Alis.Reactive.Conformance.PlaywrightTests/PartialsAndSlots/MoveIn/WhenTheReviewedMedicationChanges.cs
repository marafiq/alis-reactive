using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.PartialsAndSlots;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenTheReviewedMedicationChanges(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M9_F2.M9_X203_0)]
    public async Task a_lost_held_review_leaves_the_replacement_prescription_unmarked()
    {
        var world = await NewWorld();
        await world.Page.GotoAsync(CarePages.MoveIn);
        await world.Page.GetByRole(AriaRole.Textbox, new PageGetByRoleOptions { Name = "Proposed drug code", Exact = true }).FillAsync("AZI");
        await world.Page.GetByRole(AriaRole.Textbox, new PageGetByRoleOptions { Name = "Proposed dose", Exact = true }).FillAsync("250");
        await world.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Add medication", Exact = true }).ClickAsync();
        await Expect(world.Page.Locator("#medication-status")).ToHaveTextAsync("Medications saved: MEDICATIONS8");
        await Expect(world.Page.GetByRole(AriaRole.List, new PageGetByRoleOptions { Name = "Medication orders on file", Exact = true }).GetByRole(AriaRole.Listitem)).ToHaveTextAsync(new[] { "M1: Aspirin 75.00 mg (Morning).", "M2: Azithromycin 250.00 mg (Morning)." });
        await world.Page.GetByRole(AriaRole.Group, new PageGetByRoleOptions { Name = "Medication M1", Exact = true }).GetByRole(AriaRole.Textbox, new LocatorGetByRoleOptions { Name = "Drug code", Exact = true }).FillAsync("AMOX");
        var review = await world.Arm(OwnershipGate.SendsSlotInput, CareEndpoints.MoveInPharmacy);
        await world.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Check medications", Exact = true }).ClickAsync();
        var held = await review.Held();
        await Expect(world.Page.Locator("#pharmacy-progress")).ToHaveTextAsync("Checking medications");
        await world.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Remove M1", Exact = true }).ClickAsync();
        await Expect(world.Page.Locator("#medication-status")).ToHaveTextAsync("Medication removed: MEDICATIONS9");
        await Expect(world.Page.GetByRole(AriaRole.List, new PageGetByRoleOptions { Name = "Medication orders on file", Exact = true }).GetByRole(AriaRole.Listitem)).ToHaveTextAsync(new[] { "M2: Azithromycin 250.00 mg (Morning)." });
        await world.Seed(MoveInChanges.TheEndpointDropsItsConnection(CareEndpoints.MoveInPharmacy));
        await held.Release();
        await Expect(world.Page.Locator("#pharmacy-status")).ToHaveTextAsync("Pharmacy review unavailable.");
        await Expect(world.Page.GetByRole(AriaRole.Group, new PageGetByRoleOptions { Name = "Medication M2", Exact = true }).GetByText("Amoxicillin conflicts with penicillin allergy.", new LocatorGetByTextOptions { Exact = true })).ToBeHiddenAsync();
        await world.Page.GotoAsync(CarePages.MoveIn);
        await Expect(world.Page.GetByRole(AriaRole.List, new PageGetByRoleOptions { Name = "Medication orders on file", Exact = true }).GetByRole(AriaRole.Listitem)).ToHaveTextAsync(new[] { "M2: Azithromycin 250.00 mg (Morning)." });
        await Expect(world.Page.Locator("#pharmacy-on-file")).ToHaveTextAsync("No pharmacy clearance on file.");
    }
}
