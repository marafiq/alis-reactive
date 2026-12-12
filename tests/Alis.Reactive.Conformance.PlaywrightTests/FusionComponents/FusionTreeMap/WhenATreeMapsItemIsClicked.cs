using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.FusionComponents;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenATreeMapsItemIsClicked(string host) : FusionFixture(host)
{
    [Test]
    [FailsFor(Promises.M21_F71008.M21_X71008_0)]
    public async Task the_note_under_the_tree_map_reads_what_its_item_click_listen_sets()
    {
        var ward = await NewWorld();
        await ward.Page.GotoAsync(CarePages.BedsByWard);
        await Expect(ward.Page.Locator("#beds-by-ward").GetByText("North", new LocatorGetByTextOptions { Exact = true })).ToBeVisibleAsync();
        await Expect(ward.Page.Locator("#beds-by-ward-note")).ToHaveTextAsync("-");

        await ward.Page.Locator("#beds-by-ward_Level_Index_0_Item_Index_0_RectPath").ClickAsync(new LocatorClickOptions { Force = true });

        await Expect(ward.Page.Locator("#beds-by-ward-note")).ToHaveTextAsync("Ward read");
    }
}
