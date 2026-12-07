using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.RequestsAndResponses;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenAnExtendedFileNameHoldsARawSlash(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M6_F2.X10_41_0)]
    public async Task the_request_stops_and_saves_nothing()
    {
        var slashed = await NewWorld();
        await slashed.Page.GotoAsync(CarePages.NotesExport);
        await slashed.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Export under a slashed name", Exact = true }).ClickAsync();
        await Expect(slashed.Page.Locator("#export-ended")).ToHaveTextAsync("Export ended");
        await Expect(slashed.Page.Locator("#exported")).ToHaveTextAsync("-");
        Assert.That(slashed.ConsoleErrors, Has.Count.EqualTo(1));
        Assert.That(slashed.SentTo(CareEndpoints.NotesOutsideTheirForm), Is.EqualTo(1));

        var named = await NewWorld();
        await named.Page.GotoAsync(CarePages.NotesExport);
        var notes = await named.Page.RunAndWaitForDownloadAsync(() => named.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Export the notes", Exact = true }).ClickAsync());
        Assert.That(notes.SuggestedFilename, Is.EqualTo("June-notes.txt"));
        await Expect(named.Page.Locator("#exported")).ToHaveTextAsync("Exported");
    }
}
