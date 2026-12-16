using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.FusionComponents;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenAResidentDirectoryIsServedOnePageAtATime(string host) : FusionFixture(host)
{
    [Test]
    [FailsFor(Promises.M21_F23.M21_X41000_0)]
    public async Task the_pager_reaches_the_last_resident_and_returns_to_the_previous_rooms()
    {
        var world = await NewWorld();
        await world.Page.GotoAsync(CarePages.RemoteResidentDirectory);
        var cells = world.Page.GetByRole(AriaRole.Gridcell);
        var second = world.Page.GetByRole(AriaRole.Link, new PageGetByRoleOptions { Name = "Page 2 of 3 Pages", Exact = true });

        await Expect(cells).ToHaveTextAsync(new[] { "Nora Bell", "101", "Zoe Park", "102" });
        await second.ClickAsync();
        await Expect(cells).ToHaveTextAsync(new[] { "Mina Patel", "103", "Helen Brooks", "104" });
        await world.Page.GetByRole(AriaRole.Link, new PageGetByRoleOptions { Name = "Page 3 of 3 Pages", Exact = true }).ClickAsync();
        await Expect(cells).ToHaveTextAsync(new[] { "Ada Chen", "105" });
        await second.ClickAsync();
        await Expect(cells).ToHaveTextAsync(new[] { "Mina Patel", "103", "Helen Brooks", "104" });
    }

    [Test]
    [FailsFor(Promises.M21_F23.M21_X212_0)]
    public async Task the_resident_header_sorts_the_whole_directory_in_both_directions()
    {
        var world = await NewWorld();
        await world.Page.GotoAsync(CarePages.RemoteResidentDirectory);
        var cells = world.Page.GetByRole(AriaRole.Gridcell);
        var resident = world.Page.GetByRole(AriaRole.Columnheader, new PageGetByRoleOptions { Name = "Resident", Exact = true });

        await Expect(cells).ToHaveTextAsync(new[] { "Nora Bell", "101", "Zoe Park", "102" });
        await resident.ClickAsync();
        await Expect(cells).ToHaveTextAsync(new[] { "Ada Chen", "105", "Helen Brooks", "104" });
        await world.Page.GetByRole(AriaRole.Link, new PageGetByRoleOptions { Name = "Page 2 of 3 Pages", Exact = true }).ClickAsync();
        await Expect(cells).ToHaveTextAsync(new[] { "Mina Patel", "103", "Nora Bell", "101" });
        await world.Page.GetByRole(AriaRole.Link, new PageGetByRoleOptions { Name = "Page 1 of 3 Pages", Exact = true }).ClickAsync();
        await Expect(cells).ToHaveTextAsync(new[] { "Ada Chen", "105", "Helen Brooks", "104" });
        await resident.ClickAsync();
        await Expect(cells).ToHaveTextAsync(new[] { "Zoe Park", "102", "Nora Bell", "101" });
    }
}
