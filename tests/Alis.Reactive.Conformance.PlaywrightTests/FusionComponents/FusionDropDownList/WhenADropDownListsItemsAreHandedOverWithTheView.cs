using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.FusionComponents;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenADropDownListsItemsAreHandedOverWithTheView(string host) : FusionFixture(host)
{
    [Test]
    [FailsFor(Promises.M21_F20.M21_X507_0)]
    public async Task the_list_shows_each_wards_text_by_the_name_its_member_carries()
    {
        var placement = await NewWorld();
        await placement.Page.GotoAsync(CarePages.WardPlacement);
        await placement.Page.GetByRole(AriaRole.Combobox).Filter(new LocatorFilterOptions { Has = placement.Page.GetByLabel("Ward", new PageGetByLabelOptions { Exact = true }) }).ClickAsync();

        await Expect(placement.Page.GetByRole(AriaRole.Listbox).GetByRole(AriaRole.Option)).ToHaveTextAsync(new[] { "Maple", "Cedar" });

        var chosen = await NewWorld();
        await chosen.Page.GotoAsync(CarePages.WardPlacement);
        var ward = chosen.Page.GetByLabel("Ward", new PageGetByLabelOptions { Exact = true });
        await chosen.Page.GetByRole(AriaRole.Combobox).Filter(new LocatorFilterOptions { Has = ward }).PressAsync("c");

        await Expect(ward).ToHaveValueAsync("Cedar");

        await chosen.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Save", Exact = true }).ClickAsync();

        await Expect(chosen.Page.Locator("#saved")).ToHaveTextAsync("Ward: C2");
    }
}
