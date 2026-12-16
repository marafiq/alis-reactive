using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.TriggersAndPipelines;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenAMarkupRaisedPayloadIsSentWhole(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M1_F2.M1_X48008_0)]
    public async Task its_members_are_sent_as_dispatch_sends_them()
    {
        var markup = await NewWorld();
        await markup.Page.GotoAsync(CarePages.PartyDesk);
        var rung = await markup.Page.RunAndWaitForRequestAsync(() => markup.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Ring for three", Exact = true }).ClickAsync(), "**/party-desk/logged");
        Assert.That(rung.PostData, Is.EqualTo("{\"party\":{\"size\":3,\"escorted\":true}}"));
        await Expect(markup.Page.Locator("#party-logged")).ToHaveTextAsync("Party of 3, escorted");

        var desk = await NewWorld();
        await desk.Page.GotoAsync(CarePages.PartyDesk);
        var dispatched = await desk.Page.RunAndWaitForRequestAsync(() => desk.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Ring from the desk", Exact = true }).ClickAsync(), "**/party-desk/logged");
        Assert.That(dispatched.PostData, Is.EqualTo("{\"party\":{\"size\":3,\"escorted\":true}}"));
        await Expect(desk.Page.Locator("#party-logged")).ToHaveTextAsync("Party of 3, escorted");
    }
}
