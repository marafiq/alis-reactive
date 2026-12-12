using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.FusionComponents;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenARangeNavigatorsThumbIsDragged(string host) : FusionFixture(host)
{
    [Test]
    [FailsFor(Promises.M21_F71002.M21_X71002_0)]
    public async Task the_note_under_the_navigator_reads_what_its_changed_listen_sets()
    {
        var ward = await NewWorld();
        await ward.Page.GotoAsync(CarePages.WeightRange);
        await Expect(ward.Page.Locator("#weight-range_RightSlider_ThumpSymbol")).ToBeVisibleAsync();
        await Expect(ward.Page.Locator("#weight-range-note")).ToHaveTextAsync("-");

        await ward.Page.Locator("#weight-range_RightSlider_ThumpSymbol").DragToAsync(ward.Page.Locator("#weight-range"), new LocatorDragToOptions { TargetPosition = new TargetPosition { X = 300, Y = 20 }, Force = true });

        await Expect(ward.Page.Locator("#weight-range-note")).ToHaveTextAsync("Range chosen");
    }
}
