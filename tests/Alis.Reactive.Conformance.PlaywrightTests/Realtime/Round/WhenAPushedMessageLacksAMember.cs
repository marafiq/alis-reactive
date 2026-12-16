using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.Realtime;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenAPushedMessageLacksAMember(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M10_F1.M10_X45001_0)]
    public async Task the_member_reads_what_a_new_message_of_its_class_holds()
    {
        var notes = await NewWorld();
        await notes.Page.GotoAsync(CarePages.LiveWardNotes);
        await Expect(notes.Page.Locator("#board-call")).ToHaveTextAsync("1");
        await notes.Push(CareEndpoints.WardBoard, "welcome", "{\"accepted\":3}");
        await Expect(notes.Page.Locator("#board-call")).ToHaveTextAsync("3");
        await notes.Push(CareEndpoints.WardBoard, "welcome", "{}");
        await Expect(notes.Page.Locator("#board-call")).ToHaveTextAsync("0");
    }
}
