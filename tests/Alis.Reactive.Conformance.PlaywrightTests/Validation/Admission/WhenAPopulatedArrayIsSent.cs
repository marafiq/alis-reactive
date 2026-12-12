using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.Validation;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenAPopulatedArrayIsSent(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M8_F3.M8_X49003_0)]
    public async Task the_check_reads_the_array_the_endpoint_binds_in_place_of_its_start()
    {
        var four = await NewWorld();
        await four.Page.GotoAsync(CarePages.DoseSchedule);
        await four.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Schedule 4 units", Exact = true }).ClickAsync();
        await Expect(four.Page.Locator("#scheduled")).ToHaveTextAsync("4");

        var none = await NewWorld();
        await none.Page.GotoAsync(CarePages.DoseSchedule);
        await none.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Schedule no dose", Exact = true }).ClickAsync();
        await Expect(none.Page.GetByRole(AriaRole.Status, new PageGetByRoleOptions { Name = "Notices", Exact = true })).ToHaveTextAsync("Notices: error: Give a dose above 0.");
        Assert.That(none.SentTo(CareEndpoints.DoseSchedules), Is.EqualTo(0));
    }
}
