using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.TriggersAndPipelines;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenAnAppEventIsNamedForTheFrameworksRelease(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M1_F2.M1_X11_1)]
    public async Task the_page_is_refused_where_the_view_renders_naming_the_release_as_the_frameworks_own()
    {
        var refused = await NewWorld();
        await refused.Page.GotoAsync(RefusalPages.LabBoardHearingTheRelease);
        await Expect(refused.Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions
        {
            Name = "InvalidOperationException: An app event named alis:unmount is the framework's own, raised on the document each time content is released: "
                + "its handlers would run on every release, and each dispatch of it would reach the components that destroy themselves on it; "
                + "give the event another name, as AppEvent.Declare(name: \"roundReleased\").",
            Exact = true,
        })).ToBeVisibleAsync();

        var rendered = await NewWorld();
        await rendered.Page.GotoAsync(RefusalPages.LabBoardOfResultsIn);
        await rendered.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Results are in", Exact = true }).ClickAsync();
        await Expect(rendered.Page.Locator("#lab-results")).ToHaveTextAsync("Results ready");
    }
}
