using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.FusionComponents;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenAFamilyContactsEmailIsCorrected(string host) : FusionFixture(host)
{
    [Test]
    [FailsFor(Promises.M21_F23.M21_X205_0)]
    public async Task an_email_the_server_accepts_saves_and_one_it_refuses_shows_its_message_and_sends_nothing()
    {
        var family = await NewWorld();
        await family.Page.GotoAsync(CarePages.ContactEmails);
        var grid = family.Page.GetByRole(AriaRole.Grid);
        var editor = grid.GetByRole(AriaRole.Textbox, new LocatorGetByRoleOptions { Name = "textbox", Exact = true });
        var save = family.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Save contacts", Exact = true });
        var status = family.Page.GetByRole(AriaRole.Status, new PageGetByRoleOptions { Name = "Contact status", Exact = true });
        await Expect(status).ToHaveTextAsync("No contacts saved");

        await grid.GetByRole(AriaRole.Gridcell, new LocatorGetByRoleOptions { Name = "rose@hill.org", Exact = true }).DblClickAsync();
        await editor.FillAsync("rose@ward");
        await editor.PressAsync("Enter");
        await save.ClickAsync();

        await Expect(status).ToHaveTextAsync("Saved Rose Hill · rose@ward");
        Assert.That(family.SentTo(CareEndpoints.ContactEmails), Is.EqualTo(1));

        await grid.GetByRole(AriaRole.Gridcell, new LocatorGetByRoleOptions { Name = "rose@ward", Exact = true }).DblClickAsync();
        await editor.FillAsync("rose");
        await editor.PressAsync("Enter");
        await save.ClickAsync();

        await Expect(family.Page.GetByText("'Email' is not a valid email address.", new PageGetByTextOptions { Exact = true })).ToBeVisibleAsync();
        await Expect(status).ToHaveTextAsync("Saved Rose Hill · rose@ward");
        Assert.That(family.SentTo(CareEndpoints.ContactEmails), Is.EqualTo(1));
    }
}
