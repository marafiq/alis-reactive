using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.FusionComponents;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenABoardIsHandedADataSourceThatIsNoList(string host) : FusionFixture(host)
{
    [Test]
    [FailsFor(Promises.M21_F2.M21_X43013_0)]
    public async Task the_page_is_refused_where_the_view_renders_naming_the_helper_and_the_list_of_cards()
    {
        var refused = await NewWorld();
        await refused.Page.GotoAsync(RefusalPages.FedRoundByDataManager);
        await Expect(refused.Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions
        {
            Name = "InvalidOperationException: Html.FusionKanban's DataSource is no list of cards, as a DataManager is not; hand DataSource the list of cards the board shows.",
            Exact = true,
        })).ToBeVisibleAsync();

        var rendered = await NewWorld();
        await rendered.Page.GotoAsync(RefusalPages.FedRoundByList);
        await Expect(rendered.Page.GetByRole(AriaRole.Listbox, new PageGetByRoleOptions { Name = "Due", Exact = true }).GetByRole(AriaRole.Option, new LocatorGetByRoleOptions { Name = "Aspirin", Exact = true })).ToBeVisibleAsync();
    }
}
