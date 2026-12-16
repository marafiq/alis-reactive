using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.RequestsAndResponses;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenAnInputLeavesOutTheMemberASetNames(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M6_F1.X9_52_0)]
    public async Task the_input_wins_and_the_member_is_left_out_of_the_body_and_its_reply()
    {
        var unchosen = await NewWorld();
        await unchosen.Page.GotoAsync(CarePages.LevelReview);
        var json = await unchosen.Page.RunAndWaitForRequestAsync(() => unchosen.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Save as JSON", Exact = true }).ClickAsync(), "**" + CareEndpoints.LevelReviews);
        Assert.That(json.PostData, Is.EqualTo("{}"));
        await Expect(unchosen.Page.Locator("#reviewed")).ToHaveTextAsync("Reviewed at level 0");
        await unchosen.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Save as a form", Exact = true }).ClickAsync();
        await Expect(unchosen.Page.Locator("#level-sent")).ToHaveTextAsync("Sent with no level");
        await Expect(unchosen.Page.Locator("#reviewed")).ToHaveTextAsync("Reviewed at level 0");

        var chosen = await NewWorld();
        await chosen.Page.GotoAsync(CarePages.LevelReview);
        await chosen.Page.GetByRole(AriaRole.Combobox, new PageGetByRoleOptions { Name = "Level", Exact = true }).SelectOptionAsync("Independent");
        var named = await chosen.Page.RunAndWaitForRequestAsync(() => chosen.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Save as JSON", Exact = true }).ClickAsync(), "**" + CareEndpoints.LevelReviews);
        Assert.That(named.PostData, Is.EqualTo("{\"level\":\"independent\"}"));
        await Expect(chosen.Page.Locator("#reviewed")).ToHaveTextAsync("Reviewed at level 1");
        await chosen.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Save as a form", Exact = true }).ClickAsync();
        await Expect(chosen.Page.Locator("#level-sent")).ToHaveTextAsync("Sent as independent");
    }
}
