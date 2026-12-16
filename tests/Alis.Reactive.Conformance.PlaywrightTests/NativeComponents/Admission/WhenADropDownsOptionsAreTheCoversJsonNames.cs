using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.NativeComponents;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenADropDownsOptionsAreTheCoversJsonNames(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M24_F5.M24_X52002_0)]
    public async Task the_option_of_the_cover_the_member_holds_starts_selected()
    {
        var quick = await NewWorld();
        await quick.Page.GotoAsync(CarePages.QuickCover);
        await Expect(quick.Page.GetByRole(AriaRole.Combobox, new PageGetByRoleOptions { Name = "Cover", Exact = true })).ToHaveValueAsync("two-carers");

        var night = await NewWorld();
        await night.Page.GotoAsync(CarePages.NightCover);
        await Expect(night.Page.GetByRole(AriaRole.Combobox, new PageGetByRoleOptions { Name = "Cover", Exact = true })).ToHaveValueAsync("one-carer");
    }
}
