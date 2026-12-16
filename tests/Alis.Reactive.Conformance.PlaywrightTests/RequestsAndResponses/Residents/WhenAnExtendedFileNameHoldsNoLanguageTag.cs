using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.RequestsAndResponses;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenAnExtendedFileNameHoldsNoLanguageTag(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M6_F2.M6_X58007_0)]
    public async Task the_request_stops_and_saves_nothing()
    {
        var untagged = await NewWorld();
        await untagged.Page.GotoAsync(CarePages.NotesExport);
        await untagged.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Export under an untagged language", Exact = true }).ClickAsync();
        await Expect(untagged.Page.Locator("#export-ended")).ToHaveTextAsync("Export ended");
        await Expect(untagged.Page.Locator("#exported")).ToHaveTextAsync("-");
        Assert.That(untagged.ConsoleErrors, Has.Count.EqualTo(1));
        Assert.That(untagged.SentTo(CareEndpoints.NotesUnderAnUntaggedLanguage), Is.EqualTo(1));

        var named = await NewWorld();
        await named.Page.GotoAsync(CarePages.NotesExport);
        var notes = await named.Page.RunAndWaitForDownloadAsync(() => named.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Export the notes", Exact = true }).ClickAsync());
        Assert.That(notes.SuggestedFilename, Is.EqualTo("June-notes.txt"));
        await Expect(named.Page.Locator("#exported")).ToHaveTextAsync("Exported");
    }
}
