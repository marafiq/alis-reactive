using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.FusionTemplates;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenATemplateConditionReadsAMemberNamedAsNoIdentifier(string host) : FusionFixture(host)
{
    [Test]
    [FailsFor(Promises.M22_F1.M22_X17_0)]
    public async Task the_page_is_refused_where_the_view_renders_naming_the_member_and_its_json_name()
    {
        var refused = await NewWorld();
        await refused.Page.GotoAsync(RefusalPages.CareLevelChecksByHyphenedName);
        await Expect(refused.Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions
        {
            Name = "InvalidOperationException: A template reads CareLevel in a condition Syncfusion's template engine runs on each item, and the app's JSON names its "
                + "first member \"care-level\", which is no JavaScript identifier, so the engine reads it as code; give that member a JSON name of ASCII letters, "
                + "digits and _ by its JsonPropertyName.",
            Exact = true,
        })).ToBeVisibleAsync();

        var rendered = await NewWorld();
        await rendered.Page.GotoAsync(RefusalPages.CareLevelChecksByIdentifierName);
        await Expect(rendered.Page.GetByRole(AriaRole.Grid).GetByRole(AriaRole.Gridcell)).ToHaveTextAsync(new[] { "Ann", "Nursing", "Bo", "Residential" });
    }
}
