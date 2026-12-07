using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.InputsAndIds;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.DashedIds))]
[Category(Hosts.DashedIdsName)]
public sealed class WhenAnAppWritesItsIdDotsAsDashes(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M7_F2.M7_X11_0)]
    public async Task the_input_a_member_binds_is_found_by_the_frameworks_id_while_mvcs_own_ids_keep_the_dash()
    {
        var lookup = await NewWorld();
        await lookup.Page.GotoAsync(CarePages.KinLookup);
        await lookup.Page.GetByRole(AriaRole.Textbox, new PageGetByRoleOptions { Name = "Kin's name", Exact = true }).FillAsync("Ada");
        await lookup.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Read the kin's name", Exact = true }).ClickAsync();
        await Expect(lookup.Page.Locator("#kin-on-file")).ToHaveTextAsync("Ada");
        await lookup.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Read the kin's name by its member", Exact = true }).ClickAsync();
        await Expect(lookup.Page.Locator("#kin-by-member")).ToHaveTextAsync("Ada");
        await Expect(lookup.Page.Locator("#mvc-id")).ToHaveTextAsync("Kin-Name");
    }
}
