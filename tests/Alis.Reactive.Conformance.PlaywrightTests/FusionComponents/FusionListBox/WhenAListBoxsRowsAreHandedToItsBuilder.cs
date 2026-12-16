using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.FusionComponents;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenAListBoxsRowsAreHandedToItsBuilder(string host) : FusionFixture(host)
{
    [Test]
    [FailsFor(Promises.M21_F2.M21_X52006_0)]
    public async Task a_typed_read_of_the_boxs_rows_finds_a_companions_table()
    {
        var dev = await NewWorld();
        await dev.Page.GotoAsync(CarePages.DiningTables);
        await dev.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Find Dev's table", Exact = true }).ClickAsync();

        await Expect(dev.Page.Locator("#found-table")).ToHaveTextAsync("Table 4");

        var carey = await NewWorld();
        await carey.Page.GotoAsync(CarePages.DiningTables);
        await carey.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Find Carey's table", Exact = true }).ClickAsync();

        await Expect(carey.Page.Locator("#found-table")).ToHaveTextAsync("Table 2");
    }
}
