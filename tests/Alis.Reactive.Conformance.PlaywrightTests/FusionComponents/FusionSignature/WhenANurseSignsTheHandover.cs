using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.FusionComponents;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenANurseSignsTheHandover(string host) : FusionFixture(host)
{
    [Test]
    [FailsFor(Promises.M21_F57.M21_X70005_0)]
    public async Task drawing_a_signature_marks_the_handover_signed()
    {
        var world = await NewWorld();
        await world.Page.GotoAsync(CarePages.HandoverSignOff);
        await Expect(world.Page.Locator("#sign-off")).ToHaveTextAsync("Not signed");
        var pad = world.Page.Locator("#handover-signature");
        await pad.DragToAsync(pad, new LocatorDragToOptions { SourcePosition = new SourcePosition { X = 20, Y = 20 }, TargetPosition = new TargetPosition { X = 160, Y = 80 } });

        await Expect(world.Page.Locator("#sign-off")).ToHaveTextAsync("Signed");
    }
}
