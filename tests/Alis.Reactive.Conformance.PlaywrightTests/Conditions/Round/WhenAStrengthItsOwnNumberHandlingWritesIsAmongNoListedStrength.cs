using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.Conditions;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenAStrengthItsOwnNumberHandlingWritesIsAmongNoListedStrength(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M3_F1.M3_X62004_0)]
    public async Task the_page_renders_and_the_strength_is_among_no_listed_strength()
    {
        var none = await NewWorld();
        await none.Page.GotoAsync(CarePages.ListedStrengthCheckAmongNoStrength);
        await none.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Check the strength", Exact = true }).ClickAsync();
        await Expect(none.Page.Locator("#strength")).ToHaveTextAsync("not among the listed strengths");

        var ten = await NewWorld();
        await ten.Page.GotoAsync(CarePages.ListedStrengthCheckAmongTen);
        await ten.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Check the strength", Exact = true }).ClickAsync();
        await Expect(ten.Page.Locator("#strength")).ToHaveTextAsync("among the listed strengths");
    }
}
