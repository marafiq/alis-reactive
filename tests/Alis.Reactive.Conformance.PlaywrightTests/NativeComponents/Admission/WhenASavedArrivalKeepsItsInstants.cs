using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.NativeComponents;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10AndNet48))]
public sealed class WhenASavedArrivalKeepsItsInstants(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M24_F9.M24_X16_0)]
    public async Task saving_without_an_edit_keeps_the_arrival_instant_and_the_empty_departure()
    {
        var review = await NewWorld();
        await review.Page.GotoAsync(CarePages.SavedArrivalInGerman);
        await review.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Save", Exact = true }).ClickAsync();
        await Expect(review.Page.GetByRole(AriaRole.Status, new PageGetByRoleOptions { Name = "Arrival receipt", Exact = true }))
            .ToHaveTextAsync("Arrived 2026-11-18 08:15:08.123 UTC; departed not set");
    }
}
