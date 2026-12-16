using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.NativeComponents;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10AndNet48))]
public sealed class WhenASignedNotesDatesAreSaved(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M24_F8.M24_X18_0)]
    public async Task saving_without_an_edit_keeps_the_writing_time_the_signature_and_the_empty_review_date()
    {
        var note = await NewWorld();
        await note.Page.GotoAsync(CarePages.SignedNoteInGerman);
        await note.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Save", Exact = true }).ClickAsync();
        await Expect(note.Page.GetByRole(AriaRole.Status, new PageGetByRoleOptions { Name = "Note receipt", Exact = true }))
            .ToHaveTextAsync("Written 2026-11-18 14:35:08.123; signed 2026-11-18 08:15:08.123 UTC; reviewed not set");
    }
}
