using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.RequestsAndResponses;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenAPluginEditsTheReplyItIsGiven(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M6_F2.X10_35_0)]
    public async Task the_plugin_edits_its_copy_and_the_route_reads_the_reply_as_the_server_sent_it()
    {
        var desk = await NewWorld();
        await desk.Page.GotoAsync(CarePages.WardDesk);
        await desk.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Open note", Exact = true }).ClickAsync();
        await Expect(desk.Page.Locator("#editor-name")).ToHaveTextAsync("Ben");
        await Expect(desk.Page.Locator("#note-name")).ToHaveTextAsync("Ada");
    }
}
