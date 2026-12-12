using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.ArrayLambdas;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.NumbersAsText))]
[Category(Hosts.NumbersAsTextName)]
public sealed class WhenALambdaComparesATextsLengthTheAppsJsonWritesNumbersAsText(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M4_F1.M4_X12_0)]
    public async Task the_trimmed_length_is_compared_as_a_number_with_one_and_with_the_letters_each_note_counts()
    {
        var notes = await NewWorld();
        await notes.Page.GotoAsync(CarePages.CareNotesLookedThroughForALetter);
        await Expect(notes.Page.Locator("#notes-status")).ToHaveTextAsync("Looked");
        await Expect(notes.Page.Locator("#one-character-count")).ToHaveTextAsync("1");
        await Expect(notes.Page.Locator("#as-counted-count")).ToHaveTextAsync("4");
    }
}
