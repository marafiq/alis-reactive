using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.Conditions;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.NumbersAsText))]
[Category(Hosts.NumbersAsTextName)]
public sealed class WhenAReplysHalfTheAppsJsonWritesAsTextIsComparedWithThePagesUrl(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M3_F1.M3_X62003_0)]
    public async Task the_reply_s_half_equals_the_url_s_as_dotnet_compares_the_two_numbers()
    {
        var matching = await NewWorld();
        await matching.Page.GotoAsync(CarePages.SkinReadingCheckAtThirtySixPointFive);
        await matching.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Check the reading", Exact = true }).ClickAsync();
        await Expect(matching.Page.Locator("#compared")).ToHaveTextAsync("Matches the page");

        var differing = await NewWorld();
        await differing.Page.GotoAsync(CarePages.SkinReadingCheckAtThirtySeven);
        await differing.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Check the reading", Exact = true }).ClickAsync();
        await Expect(differing.Page.Locator("#compared")).ToHaveTextAsync("Differs from the page");
    }
}
