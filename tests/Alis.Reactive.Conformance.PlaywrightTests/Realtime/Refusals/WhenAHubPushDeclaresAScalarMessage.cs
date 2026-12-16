using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.Realtime;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenAHubPushDeclaresAScalarMessage(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M10_F1.M10_X58008_0)]
    public async Task the_page_is_refused_where_the_view_renders()
    {
        var refused = await NewWorld();
        await refused.Page.GotoAsync(RefusalPages.NightNotes);
        await Expect(refused.Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions
        {
            Name = "InvalidOperationException: The push 'note' declares its message as NightNote, which the hub's JSON writes as a scalar, and a page's handler reads the one object a push holds; declare the message as a class whose members the hub writes, as Push<StatusChange>() does.",
            Exact = true,
        })).ToBeVisibleAsync();
    }
}
