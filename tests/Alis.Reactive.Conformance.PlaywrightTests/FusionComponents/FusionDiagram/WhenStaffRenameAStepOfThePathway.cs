using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.FusionComponents;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenStaffRenameAStepOfThePathway(string host) : FusionFixture(host)
{
    [Test]
    [FailsFor(Promises.M21_F75001.M21_X75001_0)]
    public async Task the_page_shows_the_name_staff_typed_on_the_step()
    {
        var pathway = await NewWorld();
        await pathway.Page.GotoAsync(CarePages.CarePathway);
        await Expect(pathway.Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions { Name = "Care pathway", Exact = true })).ToBeVisibleAsync();
        var renamed = pathway.Page.GetByRole(AriaRole.Status, new PageGetByRoleOptions { Name = "Renamed step", Exact = true });
        await Expect(renamed).ToHaveTextAsync("None");
        var diagram = pathway.Page.Locator("#care-pathway");

        await diagram.DblClickAsync(new LocatorDblClickOptions { Position = new Position { X = 150, Y = 120 } });
        await pathway.Page.GetByRole(AriaRole.Textbox, new PageGetByRoleOptions { Name = "Admission", Exact = true }).FillAsync("Initial assessment");
        await diagram.ClickAsync(new LocatorClickOptions { Position = new Position { X = 600, Y = 280 } });

        await Expect(renamed).ToHaveTextAsync("Initial assessment");
    }
}
