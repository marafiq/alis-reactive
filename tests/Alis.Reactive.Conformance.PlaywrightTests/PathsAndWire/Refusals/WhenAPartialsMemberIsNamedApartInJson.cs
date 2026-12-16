using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.PathsAndWire;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenAPartialsMemberIsNamedApartInJson(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M15_F1.X2_6_0)]
    public async Task the_view_is_refused_where_it_renders_and_a_name_apart_by_case_alone_binds()
    {
        var refused = await NewWorld();
        await refused.Page.GotoAsync(RefusalPages.Index);
        await refused.Page.GetByRole(AriaRole.Link, new PageGetByRoleOptions { Name = "Open the kin intake", Exact = true }).ClickAsync();
        await Expect(refused.Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions
        {
            Name = "InvalidOperationException: 'm => m.Kin' renders a partial whose inputs a JSON body names under 'kin', "
                + "the C# name Kin as the app's naming policy writes it, and the endpoint binds Kin by its JSON name 'nextOfKin'; "
                + "give Kin a JSON name that differs from 'kin' by case alone, or bind its members in this view.",
            Exact = true,
        })).ToBeVisibleAsync();

        var saved = await NewWorld();
        await saved.Page.GotoAsync(RefusalPages.Index);
        await saved.Page.GetByRole(AriaRole.Link, new PageGetByRoleOptions { Name = "Open the deputy intake", Exact = true }).ClickAsync();
        await saved.Page.GetByRole(AriaRole.Textbox, new PageGetByRoleOptions { Name = "Name", Exact = true }).FillAsync("Ada");
        await saved.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Save", Exact = true }).ClickAsync();
        await Expect(saved.Page.Locator("#saved")).ToHaveTextAsync("Ada");
    }
}
