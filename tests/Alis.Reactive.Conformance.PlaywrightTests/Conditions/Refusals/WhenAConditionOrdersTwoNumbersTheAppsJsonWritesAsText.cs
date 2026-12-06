using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.Conditions;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.NumbersAsText))]
[Category(Hosts.NumbersAsTextName)]
public sealed class WhenAConditionOrdersTwoNumbersTheAppsJsonWritesAsText(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M3_F1.M3_X7_0)]
    public async Task the_beds_are_ordered_against_the_beds_taken_as_numbers_in_a_condition_and_in_a_lists_lambda()
    {
        var occupancy = await NewWorld();
        await occupancy.Page.GotoAsync(RefusalPages.BedOccupancy);
        await occupancy.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Count the beds", Exact = true }).ClickAsync();
        await Expect(occupancy.Page.Locator("#ward")).ToHaveTextAsync("spare beds");
        await Expect(occupancy.Page.Locator("#booking")).ToHaveTextAsync("within the beds");
        await Expect(occupancy.Page.Locator("#rooms")).ToHaveTextAsync("2");
    }
}
