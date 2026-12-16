using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.RequestsAndResponses;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenAQueryListIsChangedByItsWhileLoading(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M6_F2.X10_33_0)]
    public async Task the_request_sends_the_list_it_read_before_its_while_loading_and_the_next_one_sends_the_change()
    {
        var desk = await NewWorld();
        await desk.Page.GotoAsync(CarePages.WardDesk);
        var first = await desk.Page.RunAndWaitForRequestAsync(() => desk.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Send codes", Exact = true }).ClickAsync(), "**" + CareEndpoints.WardCodes + "**");
        Assert.That(first.Url, Does.EndWith(CareEndpoints.WardCodes + "?Codes=A"));
        await Expect(desk.Page.Locator("#sent-codes")).ToHaveTextAsync("A");
        var second = await desk.Page.RunAndWaitForRequestAsync(() => desk.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Send codes", Exact = true }).ClickAsync(), "**" + CareEndpoints.WardCodes + "**");
        Assert.That(second.Url, Does.EndWith(CareEndpoints.WardCodes + "?Codes=A&Codes=B"));
        await Expect(desk.Page.Locator("#sent-codes")).ToHaveTextAsync("A,B");
    }
}
