using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.NativeComponents;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10AndNet48))]
public sealed class WhenAStaysHiddenDatesAreSaved(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M24_F6.M24_X17_0)]
    public async Task saving_keeps_the_admission_date_the_last_change_and_the_empty_discharge_date()
    {
        var stay = await NewWorld();
        await stay.Page.GotoAsync(CarePages.SavedStayInGerman);
        await stay.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Save", Exact = true }).ClickAsync();
        await Expect(stay.Page.GetByRole(AriaRole.Status, new PageGetByRoleOptions { Name = "Stay receipt", Exact = true }))
            .ToHaveTextAsync("Admitted 2026-11-18 14:35:08.123; changed 2026-11-18 08:15:08.123 UTC; discharged not set");
    }
}
