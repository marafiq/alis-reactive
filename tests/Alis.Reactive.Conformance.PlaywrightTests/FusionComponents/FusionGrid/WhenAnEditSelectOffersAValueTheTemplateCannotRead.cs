using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.FusionComponents;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenAnEditSelectOffersAValueTheTemplateCannotRead(string host) : FusionFixture(host)
{
    [Test]
    [FailsFor(Promises.M21_F23.M21_X213_0)]
    public async Task the_page_is_refused_where_it_renders_naming_the_value()
    {
        var refused = await NewWorld();
        await refused.Page.GotoAsync(RefusalPages.ResidentStatusesWithAnApostrophe);
        await Expect(refused.Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions
        {
            Name = "InvalidOperationException: 'r => r.Status' is edited by a select that offers the value \"Gone to St Mary's\", which Syncfusion's template engine cannot read back as written; "
                + "give each option a value of plain text: ASCII letters, digits, single spaces, underscores, hyphens and dots.",
            Exact = true,
        })).ToBeVisibleAsync();

        var plain = await NewWorld();
        await plain.Page.GotoAsync(RefusalPages.ResidentStatusesInPlainText);
        await plain.Page.GetByRole(AriaRole.Gridcell, new PageGetByRoleOptions { Name = "Gone to St Marys", Exact = true }).DblClickAsync();
        await Expect(plain.Page.GetByRole(AriaRole.Grid).GetByRole(AriaRole.Combobox)).ToHaveValueAsync("Gone to St Marys");
    }
}
