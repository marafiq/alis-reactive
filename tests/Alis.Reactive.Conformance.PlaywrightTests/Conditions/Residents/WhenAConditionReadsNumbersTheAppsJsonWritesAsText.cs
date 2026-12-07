using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.Conditions;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.NumbersAsText))]
[Category(Hosts.NumbersAsTextName)]
public sealed class WhenAConditionReadsNumbersTheAppsJsonWritesAsText(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M3_F1.M3_X9_0)]
    public async Task a_texts_length_a_null_pain_and_a_drift_of_minus_zero_are_read_as_dotnet_reads_the_numbers()
    {
        var ward = await NewWorld();
        await ward.Page.GotoAsync(CarePages.WardNote);
        await ward.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Check the note", Exact = true }).ClickAsync();
        await Expect(ward.Page.Locator("#note")).ToHaveTextAsync("long enough");
        await Expect(ward.Page.Locator("#detail")).ToHaveTextAsync("brief");
        await Expect(ward.Page.Locator("#pain")).ToHaveTextAsync("not above the threshold");
        await Expect(ward.Page.Locator("#score")).ToHaveTextAsync("above the threshold");
        await Expect(ward.Page.Locator("#drift")).ToHaveTextAsync("steady");
        await Expect(ward.Page.Locator("#charted")).ToHaveTextAsync("a charted baseline");
    }
}
