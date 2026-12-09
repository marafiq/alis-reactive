using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.ValuesAndSources;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenAFramedScannerHandsTheRequestAFile(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M2_F1.M2_X65003_0)]
    public async Task the_endpoint_binds_the_file_made_in_the_frame()
    {
        var scanned = await NewWorld();
        await scanned.Page.GotoAsync(CarePages.IntakeScans);
        await scanned.Page.FrameLocator("#scanner").GetByRole(AriaRole.Button, new FrameLocatorGetByRoleOptions { Name = "Scan", Exact = true }).ClickAsync();
        await scanned.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Save", Exact = true }).ClickAsync();
        await Expect(scanned.Page.GetByRole(AriaRole.Status, new PageGetByRoleOptions { Name = "Saved", Exact = true })).ToHaveTextAsync("scan.pdf 1024");

        var empty = await NewWorld();
        await empty.Page.GotoAsync(CarePages.IntakeScans);
        await empty.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Save", Exact = true }).ClickAsync();
        await Expect(empty.Page.GetByRole(AriaRole.Status, new PageGetByRoleOptions { Name = "Saved", Exact = true })).ToHaveTextAsync("No scan");
    }
}
