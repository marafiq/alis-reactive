using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.Validation;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenAJsonSaveSetsAMemberOfARecord(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M8_F3.M8_X49002_0)]
    public async Task the_lead_starts_as_its_constructor_leaves_it_so_the_save_is_held()
    {
        var visitsAlone = await NewWorld();
        await visitsAlone.Page.GotoAsync(CarePages.HomeVisit);
        await visitsAlone.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Count a visit", Exact = true }).ClickAsync();
        await Expect(visitsAlone.Page.GetByRole(AriaRole.Status, new PageGetByRoleOptions { Name = "Notices", Exact = true })).ToHaveTextAsync("Notices: error: Name the lead.");
        await Expect(visitsAlone.Page.Locator("#counted")).ToBeEmptyAsync();
        Assert.That(visitsAlone.SentTo(CareEndpoints.HomeVisits), Is.EqualTo(0));

        var named = await NewWorld();
        await named.Page.GotoAsync(CarePages.HomeVisit);
        await named.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Count Ruth's visit", Exact = true }).ClickAsync();
        await Expect(named.Page.Locator("#counted")).ToHaveTextAsync("Ruth: 1");
    }
}
