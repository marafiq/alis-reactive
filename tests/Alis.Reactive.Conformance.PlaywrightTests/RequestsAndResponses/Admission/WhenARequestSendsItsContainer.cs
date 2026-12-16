using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.RequestsAndResponses;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenARequestSendsItsContainer(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M6_F2.X10_32_0)]
    public async Task the_containers_element_is_busy_beside_what_its_route_writes()
    {
        var saved = await NewWorld();
        await saved.Page.GotoAsync(CarePages.CircleSentAsAForm);
        await saved.Page.GetByRole(AriaRole.Region, new PageGetByRoleOptions { Name = "First member", Exact = true })
            .GetByRole(AriaRole.Textbox, new LocatorGetByRoleOptions { Name = "Name", Exact = true }).FillAsync("Ada");
        await saved.Page.GetByRole(AriaRole.Region, new PageGetByRoleOptions { Name = "Second member", Exact = true })
            .GetByRole(AriaRole.Textbox, new LocatorGetByRoleOptions { Name = "Name", Exact = true }).FillAsync("Ben");
        var armed = await saved.Arm(CompositionGate.Answer, CareEndpoints.CircleForms);
        await saved.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Save", Exact = true }).ClickAsync();
        var held = await armed.Held();
        await Expect(saved.Page.GetByRole(AriaRole.Status, new PageGetByRoleOptions { Name = "Busy", Exact = true })).ToHaveTextAsync("Busy: bound, circle, first-sent, second-sent");
        await Expect(saved.Page.Locator("#circle")).ToHaveAttributeAsync("aria-busy", "true");
        await held.Release();
        await Expect(saved.Page.Locator("#bound")).ToHaveTextAsync("member 0 Ada and member 1 Ben");
        await Expect(saved.Page.GetByRole(AriaRole.Status, new PageGetByRoleOptions { Name = "Busy", Exact = true })).ToHaveTextAsync("Busy: none");
        await Expect(saved.Page.Locator("#circle")).Not.ToHaveAttributeAsync("aria-busy", "true");

        var busyOnItsAnswer = await NewWorld();
        await busyOnItsAnswer.Page.GotoAsync(CarePages.CircleSentAsAForm);
        await busyOnItsAnswer.Page.GetByRole(AriaRole.Region, new PageGetByRoleOptions { Name = "First member", Exact = true })
            .GetByRole(AriaRole.Textbox, new LocatorGetByRoleOptions { Name = "Name", Exact = true }).FillAsync("Ada");
        await busyOnItsAnswer.Page.GetByRole(AriaRole.Region, new PageGetByRoleOptions { Name = "Second member", Exact = true })
            .GetByRole(AriaRole.Textbox, new LocatorGetByRoleOptions { Name = "Name", Exact = true }).FillAsync("Ben");
        var armedOnItsAnswer = await busyOnItsAnswer.Arm(CompositionGate.Answer, CareEndpoints.CircleForms);
        await busyOnItsAnswer.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Save, busy on its answer", Exact = true }).ClickAsync();
        var heldOnItsAnswer = await armedOnItsAnswer.Held();
        await Expect(busyOnItsAnswer.Page.GetByRole(AriaRole.Status, new PageGetByRoleOptions { Name = "Busy", Exact = true })).ToHaveTextAsync("Busy: bound");
        await Expect(busyOnItsAnswer.Page.Locator("#circle")).Not.ToHaveAttributeAsync("aria-busy", "true");
        await heldOnItsAnswer.Release();
        await Expect(busyOnItsAnswer.Page.Locator("#bound")).ToHaveTextAsync("member 0 Ada and member 1 Ben");
    }
}
