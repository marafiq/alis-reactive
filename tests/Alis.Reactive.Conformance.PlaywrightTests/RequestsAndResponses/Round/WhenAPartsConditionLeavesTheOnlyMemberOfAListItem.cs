using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.RequestsAndResponses;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenAPartsConditionLeavesTheOnlyMemberOfAListItem(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M6_F1.M6_X48002_0)]
    public async Task the_item_keeps_its_place_without_the_member()
    {
        var onTime = await NewWorld();
        await onTime.Page.GotoAsync(CarePages.DoseNote);
        var sent = await onTime.Page.RunAndWaitForRequestAsync(() => onTime.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Send the note", Exact = true }).ClickAsync(), "**/dose-note/bound");
        Assert.That(sent.PostData, Is.EqualTo("{\"doses\":[{}]}"));
        await Expect(onTime.Page.Locator("#bound")).ToHaveTextAsync("Bound 1 unnoted");

        var late = await NewWorld();
        await late.Page.GotoAsync(CarePages.DoseNote);
        await late.Page.GetByRole(AriaRole.Checkbox, new PageGetByRoleOptions { Name = "Late", Exact = true }).CheckAsync();
        var lateSent = await late.Page.RunAndWaitForRequestAsync(() => late.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Send the note", Exact = true }).ClickAsync(), "**/dose-note/bound");
        Assert.That(lateSent.PostData, Is.EqualTo("{\"doses\":[{\"note\":\"Late\"}]}"));
        await Expect(late.Page.Locator("#bound")).ToHaveTextAsync("Bound 1 Late");
    }
}
