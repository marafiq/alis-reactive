using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.FusionComponents;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenStaffReadWhichDiagramTheMapShows(string host) : FusionFixture(host)
{
    [Test]
    [FailsFor(Promises.M21_F75003.M21_X75003_0)]
    public async Task the_page_shows_the_diagram_the_map_reads()
    {
        var pathway = await NewWorld();
        await pathway.Page.GotoAsync(CarePages.CarePathway);
        await Expect(pathway.Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions { Name = "Care pathway", Exact = true })).ToBeVisibleAsync();
        var source = pathway.Page.GetByRole(AriaRole.Status, new PageGetByRoleOptions { Name = "Map shows", Exact = true });
        await Expect(source).ToHaveTextAsync("None");

        await pathway.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Read map", Exact = true }).ClickAsync();

        await Expect(source).ToHaveTextAsync("care-pathway");
    }
}
