using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.Realtime;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenTheOnlyCardThatHearsAMessageCloses(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M10_F2.X12_21_0)]
    public async Task the_message_is_no_longer_heard_while_the_page_keeps_the_stream()
    {
        var closed = await NewWorld();
        await closed.Page.GotoAsync(CarePages.LiveCardBulletins);
        await closed.Opened(CareEndpoints.WardBoard);
        await closed.Opened(CareEndpoints.RoundFeed);
        await closed.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Open the bed card", Exact = true }).ClickAsync();
        await Expect(closed.Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions { Name = "Bed 4", Exact = true })).ToBeVisibleAsync();
        await closed.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Close the bed card", Exact = true }).ClickAsync();
        await Expect(closed.Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions { Name = "Bed 4", Exact = true })).ToHaveCountAsync(0);
        await closed.Push(CareEndpoints.WardBoard, "bulletin", "a bulletin");
        await closed.Push(CareEndpoints.WardBoard, "allClear", "{}");
        await Expect(closed.Page.Locator("#all-clear")).ToHaveTextAsync("clear");
        await closed.Push(CareEndpoints.RoundFeed, "statusChanged", "[{\"resident\":\"Ben\",\"status\":\"Resting\"},{\"resident\":\"Cy\",\"status\":\"Awake\"}]");
        await closed.Push(CareEndpoints.RoundFeed, "welcome", "[{\"accepted\":7}]");
        await Expect(closed.Page.Locator("#feed-accepted")).ToHaveTextAsync("7");
        Assert.That(closed.ConsoleErrors, Is.Empty);

        var open = await NewWorld();
        await open.Page.GotoAsync(CarePages.LiveCardBulletins);
        await open.Opened(CareEndpoints.WardBoard);
        await open.Opened(CareEndpoints.RoundFeed);
        await open.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Open the bed card", Exact = true }).ClickAsync();
        await Expect(open.Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions { Name = "Bed 4", Exact = true })).ToBeVisibleAsync();
        await open.Push(CareEndpoints.WardBoard, "bulletin", "a bulletin");
        await open.Push(CareEndpoints.WardBoard, "allClear", "{}");
        await Expect(open.Page.Locator("#all-clear")).ToHaveTextAsync("clear");
        await open.Push(CareEndpoints.RoundFeed, "statusChanged", "[{\"resident\":\"Ben\",\"status\":\"Resting\"},{\"resident\":\"Cy\",\"status\":\"Awake\"}]");
        await open.Push(CareEndpoints.RoundFeed, "welcome", "[{\"accepted\":7}]");
        await Expect(open.Page.Locator("#feed-accepted")).ToHaveTextAsync("7");
        Assert.That(open.ConsoleErrors, Is.EqualTo(new[] { "The stream '/care/round/live/endpoints/ward-board' sent the event 'bulletin', whose data is not JSON.", "The hub '/care/round/live/endpoints/round-feed' pushed 'statusChanged' with 2 arguments, where its handlers read one object." }));
    }
}
