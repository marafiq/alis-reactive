using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.ArrayLambdas;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenAnOrderingComparesAMemberWithANumber(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M4_F1.M4_X66006_0)]
    public async Task the_ordering_is_refused_where_the_view_renders_and_one_of_two_members_renders()
    {
        var number = await NewWorld();
        await number.Page.GotoAsync(RefusalPages.BedOrderingAgainstANumber);
        await Expect(number.Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions
        {
            Name = "InvalidOperationException: 'bed.Beds > 2' orders no two members of the item; pass an ordering such as m => m.Beds > m.Taken.",
            Exact = true,
        })).ToBeVisibleAsync();

        var members = await NewWorld();
        await members.Page.GotoAsync(RefusalPages.BedOrderingOfTwoMembers);
        await Expect(members.Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions { Name = "Beds of the North ward", Exact = true })).ToBeVisibleAsync();
    }
}
