using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.FusionTemplates;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenATemplatesAttributeIsNamedWithASpace(string host) : FusionFixture(host)
{
    [Test]
    [FailsFor(Promises.M22_F1.M22_X13_0)]
    public async Task the_page_is_refused_where_the_view_renders_naming_the_attribute()
    {
        var refused = await NewWorld();
        await refused.Page.GotoAsync(RefusalPages.WardNotesBySpacedName);
        await Expect(refused.Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions
        {
            Name = "InvalidOperationException: Attr names 'data-ward note', and an attribute's name holds only ASCII letters, digits, -, _, . and :, "
                + "so the browser reads one attribute and Syncfusion's template engine no code.",
            Exact = true,
        })).ToBeVisibleAsync();

        var rendered = await NewWorld();
        await rendered.Page.GotoAsync(RefusalPages.WardNotesByHyphenedName);
        await Expect(rendered.Page.GetByRole(AriaRole.Grid).GetByRole(AriaRole.Gridcell)).ToHaveTextAsync(new[] { "Ann", "North", "Bo", "South" });
    }
}
