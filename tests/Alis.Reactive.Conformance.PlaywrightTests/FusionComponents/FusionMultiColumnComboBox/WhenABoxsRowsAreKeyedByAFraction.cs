using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.FusionComponents;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenABoxsRowsAreKeyedByAFraction(string host) : FusionFixture(host)
{
    [Test]
    [FailsFor(Promises.M21_F31.M21_X43003_0)]
    public async Task the_page_is_refused_where_the_view_renders_naming_the_member_and_its_cure()
    {
        var refused = await NewWorld();
        await refused.Page.GotoAsync(RefusalPages.CareBandsByWeeklyFee);
        await Expect(refused.Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions
        {
            Name = "InvalidOperationException: FusionMultiColumnComboBoxHtml.FusionMultiColumnComboBox binds 'WeeklyFee', a member of decimal, "
                + "and the box matches a row by JavaScript's text of its value while the plan reads that text under the view's culture; "
                + "key the rows by a whole number or a text.",
            Exact = true,
        })).ToBeVisibleAsync();

        var rendered = await NewWorld();
        await rendered.Page.GotoAsync(RefusalPages.CareBandsByNumber);
        await Expect(rendered.Page.GetByRole(AriaRole.Group, new PageGetByRoleOptions { Name = "Care band", Exact = true }).GetByRole(AriaRole.Combobox)).ToHaveValueAsync("Nursing");
    }
}
