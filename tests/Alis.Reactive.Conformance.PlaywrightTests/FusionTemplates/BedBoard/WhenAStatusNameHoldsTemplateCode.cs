using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.FusionTemplates;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenAStatusNameHoldsTemplateCode(string host) : FusionFixture(host)
{
    [Test]
    [FailsFor(Promises.M22_F1.M22_X12_0)]
    public async Task each_name_shows_as_the_staff_wrote_it_and_each_residents_name_still_shows()
    {
        var board = await NewWorld();
        await board.Page.GotoAsync(CarePages.StatusNames);

        await Expect(board.Page.GetByRole(AriaRole.Grid).GetByRole(AriaRole.Gridcell)).ToHaveTextAsync(new[] { "Ann", "${1+1}", "Bo", "${alert}", "Cy", "Day  trip" });

        await board.Page.GetByRole(AriaRole.Grid).GetByText("${1+1}", new LocatorGetByTextOptions { Exact = true }).DblClickAsync();

        await Expect(board.Page.GetByRole(AriaRole.Grid).GetByRole(AriaRole.Combobox).GetByRole(AriaRole.Option)).ToHaveTextAsync(new[] { "${1+1}", "${alert}", "\\x3cb\\x3eout\\x3c/b\\x3e", "Day  trip", "Back on\nthe ward" });
    }
}
