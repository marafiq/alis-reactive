using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.FusionTemplates;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenAConditionOrdersAMemberThatHoldsNull(string host) : FusionFixture(host)
{
    [Test]
    [FailsFor(Promises.M22_F2.M22_X16_0)]
    public async Task a_resident_with_no_fall_recorded_shows_no_recent_fall()
    {
        var board = await NewWorld();
        await board.Page.GotoAsync(CarePages.FallReviews);

        await Expect(board.Page.GetByRole(AriaRole.Grid).GetByRole(AriaRole.Gridcell)).ToHaveTextAsync(new[] { "Ann", "Recent fall", "Bo", "No recent fall", "Cy", "No recent fall" });

        var eachRecorded = await NewWorld();
        await eachRecorded.Page.GotoAsync(CarePages.FallReviewsEachRecorded);

        await Expect(eachRecorded.Page.GetByRole(AriaRole.Grid).GetByRole(AriaRole.Gridcell)).ToHaveTextAsync(new[] { "Ann", "Recent fall", "Bo", "No recent fall", "Cy", "Recent fall" });
    }
}
