using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.RequestsAndResponses;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenAPartsConditionGuardsAnAsyncMethod(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M6_F1.M6_X48006_0)]
    public async Task the_page_is_refused_where_the_view_renders()
    {
        var wing = await NewWorld();
        await wing.Page.GotoAsync(RefusalPages.RoundSignOffCountedLater);
        await Expect(wing.Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions
        {
            Name = "InvalidOperationException: An async method is called under a condition on a request's parts, which are read when the request is sent and await nothing there; "
                + "call the method under a When around the request, and set the part from its result.",
            Exact = true,
        })).ToBeVisibleAsync();
    }
}
