using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.Validation;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenARuleReadsAMemberOfAHolderOfItsOwnType(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M8_F3.M8_X66003_0)]
    public async Task the_check_reads_the_start_the_endpoint_gives_the_holder_it_creates()
    {
        var ready = await NewWorld();
        await ready.Page.GotoAsync(CarePages.OnwardReferral);
        await ready.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Refer onward", Exact = true }).ClickAsync();
        await Expect(ready.Page.Locator("#referred")).ToHaveTextAsync("Onward ready, 1 copy");

        var draft = await NewWorld();
        await draft.Page.GotoAsync(CarePages.OnwardReferral);
        await draft.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Refer onward as a draft", Exact = true }).ClickAsync();
        await Expect(draft.Page.Locator("#referred")).ToBeEmptyAsync();
        Assert.That(draft.SentTo(CareEndpoints.OnwardReferrals), Is.EqualTo(0));
    }
}
