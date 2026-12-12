using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.TriggersAndPipelines;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenMarkupRaisesAMemberThatHoldsANullableEnum(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M1_F2.M1_X4_2)]
    public async Task the_member_compares_as_its_enum_as_dispatch_of_the_same_payload_does()
    {
        var desk = await NewWorld();
        await desk.Page.GotoAsync(CarePages.MobilityDesk);
        await desk.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Transfer by hoist", Exact = true }).ClickAsync();
        await Expect(desk.Page.Locator("#porter")).ToHaveTextAsync("Bring the hoist");
        await desk.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Walk with the frame", Exact = true }).ClickAsync();
        await Expect(desk.Page.Locator("#porter")).ToHaveTextAsync("No hoist needed");
        await desk.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Ask for the hoist again", Exact = true }).ClickAsync();
        await Expect(desk.Page.Locator("#porter")).ToHaveTextAsync("Bring the hoist");
    }
}
