using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.NativeComponents;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenABookedVisitIsSavedUnedited(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M24_F9.M24_X51003_0)]
    public async Task the_day_and_the_times_start_as_written_and_bind_as_they_were_stored()
    {
        var visit = await NewWorld();
        await visit.Page.GotoAsync(CarePages.VisitSlot);
        await Expect(visit.Page.GetByRole(AriaRole.Textbox, new PageGetByRoleOptions { Name = "Visit day", Exact = true })).ToHaveValueAsync("2026-11-10");
        await Expect(visit.Page.GetByRole(AriaRole.Textbox, new PageGetByRoleOptions { Name = "Arrives", Exact = true })).ToHaveValueAsync("13:30:00");
        await Expect(visit.Page.GetByRole(AriaRole.Textbox, new PageGetByRoleOptions { Name = "Leaves", Exact = true })).ToHaveValueAsync("14:45:00");
        await visit.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Save", Exact = true }).ClickAsync();
        await Expect(visit.Page.GetByRole(AriaRole.Status, new PageGetByRoleOptions { Name = "Visit receipt", Exact = true }))
            .ToHaveTextAsync("Visit 2026-11-10 from 13:30 to 14:45, booked 2026-11-02, follow-up not set");
    }
}
