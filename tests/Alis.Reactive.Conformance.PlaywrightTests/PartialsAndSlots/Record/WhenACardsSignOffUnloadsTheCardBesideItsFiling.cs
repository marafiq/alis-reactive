using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.PartialsAndSlots;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenACardsSignOffUnloadsTheCardBesideItsFiling(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M9_F2.X12_19_0)]
    public async Task the_saves_finally_runs_before_the_release_and_the_card_empties()
    {
        var unloaded = await NewWorld();
        await unloaded.Page.GotoAsync(CarePages.SignOffCard);
        await unloaded.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Open the card", Exact = true }).ClickAsync();
        await Expect(unloaded.Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions { Name = "Sign-off card", Exact = true })).ToBeVisibleAsync();
        await unloaded.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Save", Exact = true }).ClickAsync();
        await Expect(unloaded.Page.Locator("#status")).ToHaveTextAsync("1");
        await Expect(unloaded.Page.Locator("#sign-off-card-slot")).ToBeEmptyAsync();

        var kept = await NewWorld();
        await kept.Page.GotoAsync(CarePages.SignOffCard);
        await kept.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Open the card", Exact = true }).ClickAsync();
        await Expect(kept.Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions { Name = "Sign-off card", Exact = true })).ToBeVisibleAsync();
        await kept.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Save and keep", Exact = true }).ClickAsync();
        await Expect(kept.Page.Locator("#status")).ToHaveTextAsync("1");
        await Expect(kept.Page.Locator("#sign-off-note")).ToHaveTextAsync("Saved");
        await Expect(kept.Page.Locator("#sign-off-signed")).ToHaveTextAsync("Signed off");
    }
}
