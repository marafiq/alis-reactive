using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.RequestsAndResponses;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenAPluginMovesTheDateARequestSent(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M6_F2.M6_X48003_0)]
    public async Task the_reply_still_reads_the_date_the_request_sent()
    {
        var booking = await NewWorld();
        await booking.Page.GotoAsync(CarePages.VisitBooking);
        await booking.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Book the visit", Exact = true }).ClickAsync();
        await Expect(booking.Page.Locator("#booked-for")).ToHaveTextAsync("2026-12-07T14:30:00");
    }
}
