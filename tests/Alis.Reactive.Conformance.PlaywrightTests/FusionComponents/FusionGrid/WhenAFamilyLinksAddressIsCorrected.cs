using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.FusionComponents;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenAFamilyLinksAddressIsCorrected(string host) : FusionFixture(host)
{
    [Test]
    [FailsFor(Promises.M21_F23.M21_X205_1)]
    public async Task an_address_the_server_accepts_saves_and_one_it_refuses_shows_its_message_and_sends_nothing()
    {
        var family = await NewWorld();
        await family.Page.GotoAsync(CarePages.ContactLinks);
        var grid = family.Page.GetByRole(AriaRole.Grid);
        var editor = grid.GetByRole(AriaRole.Textbox, new LocatorGetByRoleOptions { Name = "textbox", Exact = true });
        var save = family.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Save links", Exact = true });
        var status = family.Page.GetByRole(AriaRole.Status, new PageGetByRoleOptions { Name = "Link status", Exact = true });
        await Expect(status).ToHaveTextAsync("No links saved");

        await grid.GetByRole(AriaRole.Gridcell, new LocatorGetByRoleOptions { Name = "https://portal.care.org/residents", Exact = true }).DblClickAsync();
        await editor.FillAsync("http://intranet/residents");
        await editor.PressAsync("Enter");
        await save.ClickAsync();

        await Expect(status).ToHaveTextAsync("Saved Resident portal · http://intranet/residents");
        Assert.That(family.SentTo(CareEndpoints.ContactLinks), Is.EqualTo(1));

        await grid.GetByRole(AriaRole.Gridcell, new LocatorGetByRoleOptions { Name = "http://intranet/residents", Exact = true }).DblClickAsync();
        await editor.FillAsync("intranet/residents");
        await editor.PressAsync("Enter");
        await save.ClickAsync();

        await Expect(family.Page.GetByText("'Address' must be a valid URL.", new PageGetByTextOptions { Exact = true })).ToBeVisibleAsync();
        await Expect(status).ToHaveTextAsync("Saved Resident portal · http://intranet/residents");
        Assert.That(family.SentTo(CareEndpoints.ContactLinks), Is.EqualTo(1));
    }
}
