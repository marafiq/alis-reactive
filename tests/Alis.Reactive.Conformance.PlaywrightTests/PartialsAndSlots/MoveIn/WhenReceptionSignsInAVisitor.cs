using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.PartialsAndSlots;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenReceptionSignsInAVisitor(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M9_F2.M9_X252_0)]
    public async Task the_desk_refuses_a_barred_visitor_without_recording_an_acknowledgement()
    {
        var world = await NewWorld();
        await world.Page.GotoAsync(CarePages.MoveIn);
        await world.Page.GetByRole(AriaRole.Textbox, new PageGetByRoleOptions { Name = "Visitor name", Exact = true }).FillAsync("Alice Ward");
        await world.Seed(MoveInChanges.ReceptionBars("Alice Ward"));
        await world.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Save visitor", Exact = true }).ClickAsync();
        await Expect(world.Page.Locator("#reception-answer")).ToHaveTextAsync("This visitor is barred from signing in.");
        Assert.That(world.SentTo(CareEndpoints.MoveInReception), Is.EqualTo(1));
        await world.Page.GetByRole(AriaRole.Link, new PageGetByRoleOptions { Name = "Admission history", Exact = true }).ClickAsync();
        await Expect(world.Page.Locator("#admission-history")).ToHaveTextAsync("No admission history.");
    }

    [Test]
    [FailsFor(Promises.M9_F2.M9_X253_0)]
    public async Task a_lost_reception_request_leaves_the_admission_history_without_a_sign_in()
    {
        var world = await NewWorld();
        await world.Page.GotoAsync(CarePages.MoveIn);
        await world.Page.GetByRole(AriaRole.Textbox, new PageGetByRoleOptions { Name = "Visitor name", Exact = true }).FillAsync("Alice Ward");
        await world.Seed(MoveInChanges.TheEndpointDropsItsConnection(CareEndpoints.MoveInReception));
        await world.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Save visitor", Exact = true }).ClickAsync();
        await Expect(world.Page.GetByRole(AriaRole.Status, new PageGetByRoleOptions { Name = "Notices", Exact = true })).ToHaveTextAsync("Notices: error: Reception could not confirm this sign-in.");
        await Expect(world.Page.Locator("#reception-answer")).ToHaveTextAsync("Sign-in unconfirmed.");
        Assert.That(world.SentTo(CareEndpoints.MoveInReception), Is.EqualTo(1));
        await world.Page.GetByRole(AriaRole.Link, new PageGetByRoleOptions { Name = "Admission history", Exact = true }).ClickAsync();
        await Expect(world.Page.Locator("#admission-history")).ToHaveTextAsync("No admission history.");
    }
}
