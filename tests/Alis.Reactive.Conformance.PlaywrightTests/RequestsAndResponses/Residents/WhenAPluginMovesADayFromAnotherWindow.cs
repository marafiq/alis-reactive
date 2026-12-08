using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.RequestsAndResponses;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenAPluginMovesADayFromAnotherWindow(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M6_F2.M6_X58006_0)]
    public async Task the_calendar_keeps_its_own_day()
    {
        var sheet = await NewWorld();
        await sheet.Page.GotoAsync(CarePages.DaySheet);
        await sheet.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Carry the day to the sheet", Exact = true }).ClickAsync();
        await Expect(sheet.Page.Locator("#calendar-day")).ToHaveTextAsync("2026-12-07T09:00:00");
    }
}
