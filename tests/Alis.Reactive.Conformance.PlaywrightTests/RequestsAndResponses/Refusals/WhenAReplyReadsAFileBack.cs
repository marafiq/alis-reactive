using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.RequestsAndResponses;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenAReplyReadsAFileBack(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M6_F2.X10_42_0)]
    public async Task the_read_is_refused_where_the_view_renders()
    {
        var visitor = await NewWorld();
        await visitor.Page.GotoAsync(RefusalPages.VisitorPassPhotoReadBack);
        await Expect(visitor.Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions
        {
            Name = "InvalidOperationException: 'sent => sent.Photo' is a file the request sends in its form data, and a reply reads back no file: "
                + "the browser's File is not the file the endpoint binds; read what the reply needs from the file's input.",
            Exact = true,
        })).ToBeVisibleAsync();
    }
}
