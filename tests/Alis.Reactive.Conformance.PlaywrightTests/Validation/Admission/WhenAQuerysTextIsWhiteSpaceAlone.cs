using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.Validation;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenAQuerysTextIsWhiteSpaceAlone(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M8_F4.M8_X49008_0)]
    public async Task net10_binds_it_null_so_the_rule_fails_before_the_request()
    {
        var blank = await NewWorld();
        await blank.Page.GotoAsync(CarePages.VisitorLookup);
        await blank.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Find a blank name", Exact = true }).ClickAsync();
        await Expect(blank.Page.GetByRole(AriaRole.Status, new PageGetByRoleOptions { Name = "Notices", Exact = true })).ToHaveTextAsync("Notices: error: Name the visitor.");
        await Expect(blank.Page.Locator("#found")).ToBeEmptyAsync();
        Assert.That(blank.SentTo(CareEndpoints.VisitorsFound), Is.EqualTo(0));

        var named = await NewWorld();
        await named.Page.GotoAsync(CarePages.VisitorLookup);
        await named.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Find Ruth", Exact = true }).ClickAsync();
        await Expect(named.Page.Locator("#found")).ToHaveTextAsync("Found Ruth");
    }
}
