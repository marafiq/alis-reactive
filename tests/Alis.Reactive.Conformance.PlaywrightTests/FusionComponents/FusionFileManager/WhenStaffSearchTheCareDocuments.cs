using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.FusionComponents;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenStaffSearchTheCareDocuments(string host) : FusionFixture(host)
{
    [Test]
    [FailsFor(Promises.M21_F73008.M21_X73008_0)]
    public async Task the_shelf_names_what_staff_searched_for()
    {
        var shelf = await NewWorld();
        await shelf.Page.GotoAsync(CarePages.CareDocumentShelf);
        await Expect(shelf.Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions { Name = "Care documents", Exact = true })).ToBeVisibleAsync();
        var searched = shelf.Page.GetByRole(AriaRole.Status, new PageGetByRoleOptions { Name = "Searched for", Exact = true });
        await Expect(searched).ToHaveTextAsync("Nothing");

        await shelf.Page.GetByRole(AriaRole.Textbox, new PageGetByRoleOptions { Name = "Search", Exact = true }).PressSequentiallyAsync("ruth");
        await Expect(searched).ToHaveTextAsync("ruth");
    }
}
