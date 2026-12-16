using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.RequestsAndResponses;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenAPartsConditionFailsBeforeTheMethodItsMemberReads(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M6_F1.M6_X48001_0)]
    public async Task the_method_is_never_called_and_the_member_is_left_out()
    {
        var unticked = await NewWorld();
        await unticked.Page.GotoAsync(CarePages.RoundSignOff);
        var signed = await unticked.Page.RunAndWaitForRequestAsync(() => unticked.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Sign off", Exact = true }).ClickAsync(), "**/round-sign-off/signed");
        Assert.That(signed.PostData, Is.EqualTo("{}"));
        await Expect(unticked.Page.Locator("#signed-off")).ToHaveTextAsync("Round 0");
        await unticked.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Count a round", Exact = true }).ClickAsync();
        await Expect(unticked.Page.Locator("#rounds-counted")).ToHaveTextAsync("1");

        var ticked = await NewWorld();
        await ticked.Page.GotoAsync(CarePages.RoundSignOff);
        await ticked.Page.GetByRole(AriaRole.Checkbox, new PageGetByRoleOptions { Name = "Count the round", Exact = true }).CheckAsync();
        var counted = await ticked.Page.RunAndWaitForRequestAsync(() => ticked.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Sign off", Exact = true }).ClickAsync(), "**/round-sign-off/signed");
        Assert.That(counted.PostData, Is.EqualTo("{\"round\":1}"));
        await Expect(ticked.Page.Locator("#signed-off")).ToHaveTextAsync("Round 1");
        await ticked.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Count a round", Exact = true }).ClickAsync();
        await Expect(ticked.Page.Locator("#rounds-counted")).ToHaveTextAsync("2");
    }
}
