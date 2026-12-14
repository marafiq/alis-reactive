using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.FusionComponents;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenADropDownListsItemsAreHandedToItsBuilder(string host) : FusionFixture(host)
{
    [Test]
    [FailsFor(Promises.M21_F2.M21_X52003_0)]
    public async Task the_list_shows_each_wards_text_by_the_name_its_fields_give()
    {
        var placement = await NewWorld();
        await placement.Page.GotoAsync(CarePages.WardPlacementByTheBuilder);
        await placement.Page.GetByRole(AriaRole.Combobox).Filter(new LocatorFilterOptions { Has = placement.Page.GetByLabel("Ward", new PageGetByLabelOptions { Exact = true }) }).ClickAsync();

        await Expect(placement.Page.GetByRole(AriaRole.Listbox).GetByRole(AriaRole.Option)).ToHaveTextAsync(new[] { "Maple", "Cedar" });

        var chosen = await NewWorld();
        await chosen.Page.GotoAsync(CarePages.WardPlacementByTheBuilder);
        var ward = chosen.Page.GetByLabel("Ward", new PageGetByLabelOptions { Exact = true });
        await chosen.Page.GetByRole(AriaRole.Combobox).Filter(new LocatorFilterOptions { Has = ward }).PressAsync("c");
        await chosen.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Save", Exact = true }).ClickAsync();

        await Expect(chosen.Page.Locator("#saved")).ToHaveTextAsync("Ward: C2");
    }
}
