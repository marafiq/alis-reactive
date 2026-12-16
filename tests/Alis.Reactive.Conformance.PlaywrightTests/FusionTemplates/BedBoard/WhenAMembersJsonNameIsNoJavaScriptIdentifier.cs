using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.FusionTemplates;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenAMembersJsonNameIsNoJavaScriptIdentifier(string host) : FusionFixture(host)
{
    [Test]
    [FailsFor(Promises.M22_F1.M22_X15_0)]
    public async Task the_care_cell_reads_the_member_under_its_json_name()
    {
        var board = await NewWorld();
        await board.Page.GotoAsync(CarePages.CareLevelBoard);
        await Expect(board.Page.Locator("#levels-status")).ToHaveTextAsync("Loaded");

        await Expect(board.Page.GetByRole(AriaRole.Grid).GetByRole(AriaRole.Gridcell)).ToHaveTextAsync(new[] { "Ann", "residential", "Bo", "nursing" });

        var namedInCamelCase = await NewWorld();
        await namedInCamelCase.Page.GotoAsync(CarePages.CareLevelBoardNamedInCamelCase);
        await Expect(namedInCamelCase.Page.Locator("#levels-status")).ToHaveTextAsync("Loaded");

        await Expect(namedInCamelCase.Page.GetByRole(AriaRole.Grid).GetByRole(AriaRole.Gridcell)).ToHaveTextAsync(new[] { "Ann", "residential", "Bo", "" });
    }
}
