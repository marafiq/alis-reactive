using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.TriggersAndPipelines;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenAnAppEventIsDeclaredByAMemberNamedReady(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M1_F2.M1_X11_2)]
    public async Task the_page_is_refused_where_the_view_renders_naming_ready_as_the_pages_on_load()
    {
        var refused = await NewWorld();
        await refused.Page.GotoAsync(RefusalPages.LabBoardNamedReady);
        await Expect(refused.Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions
        {
            Name = "InvalidOperationException: An app event named ready is heard as the page's on load: its handlers would run when the page starts, "
                + "and no dispatch of it would reach them; give the event another name, as AppEvent.Declare(name: \"roundReady\").",
            Exact = true,
        })).ToBeVisibleAsync();

        var rendered = await NewWorld();
        await rendered.Page.GotoAsync(RefusalPages.LabBoardOfResultsIn);
        await rendered.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Results are in", Exact = true }).ClickAsync();
        await Expect(rendered.Page.Locator("#lab-results")).ToHaveTextAsync("Results ready");
    }
}
