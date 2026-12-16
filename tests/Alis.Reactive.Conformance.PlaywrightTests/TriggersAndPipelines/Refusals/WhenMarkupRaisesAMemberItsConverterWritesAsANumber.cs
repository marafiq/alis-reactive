using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.TriggersAndPipelines;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenMarkupRaisesAMemberItsConverterWritesAsANumber(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M1_F2.M1_X56001_0)]
    public async Task the_page_is_refused_where_the_view_renders_naming_the_member_and_dispatch()
    {
        var refused = await NewWorld();
        await refused.Page.GotoAsync(RefusalPages.BedAssignmentOfAnImportedBed);
        await Expect(refused.Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions
        {
            Name = "InvalidOperationException: 'ImportedBedAssignment.Bed' is written as 12 by its own JSON converter, and markup carries each member of the payload it raises as the text of one "
                + "attribute, which a handler takes back as a number or a bool only for an sbyte, byte, short, ushort, int, uint, long, ulong, float, double, decimal, bool or enum member "
                + "with no JSON converter of its own. Raise the payload from a pipeline, with p.Dispatch.",
            Exact = true,
        })).ToBeVisibleAsync();

        var rendered = await NewWorld();
        await rendered.Page.GotoAsync(RefusalPages.BedAssignmentOfABed);
        await rendered.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Assign bed 12" }).ClickAsync();
        await Expect(rendered.Page.Locator("#assigned-bed")).ToHaveTextAsync("Bed 12 is assigned");
    }
}
