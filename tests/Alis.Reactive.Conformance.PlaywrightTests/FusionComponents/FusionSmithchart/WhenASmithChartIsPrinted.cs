using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.FusionComponents;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenASmithChartIsPrinted(string host) : FusionFixture(host)
{
    [Test]
    [FailsFor(Promises.M21_F71003.M21_X71003_0)]
    public async Task the_note_under_the_chart_reads_what_its_before_print_listen_sets()
    {
        var ward = await NewWorld();
        await ward.Page.GotoAsync(CarePages.NurseCallAerial);
        await Expect(ward.Page.Locator("#nurse-call-aerial").GetByText("Nurse call aerial check", new LocatorGetByTextOptions { Exact = true })).ToBeVisibleAsync();
        await Expect(ward.Page.Locator("#nurse-call-aerial-note")).ToHaveTextAsync("-");

        await ward.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Print the check" }).ClickAsync();

        await Expect(ward.Page.Locator("#nurse-call-aerial-note")).ToHaveTextAsync("Check printed");
    }
}
