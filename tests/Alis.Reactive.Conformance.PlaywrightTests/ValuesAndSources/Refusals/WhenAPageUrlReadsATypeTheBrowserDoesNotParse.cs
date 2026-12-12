using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.ValuesAndSources;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenAPageUrlReadsATypeTheBrowserDoesNotParse(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M2_F2.M2_X51004_0)]
    public async Task each_read_is_refused_where_the_view_renders_and_a_read_of_text_renders()
    {
        var initial = await NewWorld();
        await initial.Page.GotoAsync(RefusalPages.VisitAddressByInitial);
        await Expect(initial.Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions
        {
            Name = "InvalidOperationException: 'page => page.Initial' reads Initial, a char the page's URL holds as text, which the browser does not parse as .NET parses a char: read a member that holds text, or read it on the server.",
            Exact = true,
        })).ToBeVisibleAsync();

        var visit = await NewWorld();
        await visit.Page.GotoAsync(RefusalPages.VisitAddressByVisit);
        await Expect(visit.Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions
        {
            Name = "InvalidOperationException: 'page => page.Visit' reads Visit, a Guid the page's URL holds as text, which the browser does not parse as .NET parses a Guid: read a member that holds text, or read it on the server.",
            Exact = true,
        })).ToBeVisibleAsync();

        var day = await NewWorld();
        await day.Page.GotoAsync(RefusalPages.VisitAddressByDay);
        await Expect(day.Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions
        {
            Name = "InvalidOperationException: 'page => page.Day' reads Day, a DateOnly the page's URL holds as text, which the browser does not parse as .NET parses a DateOnly: read a member that holds text, or read it on the server.",
            Exact = true,
        })).ToBeVisibleAsync();

        var stays = await NewWorld();
        await stays.Page.GotoAsync(RefusalPages.VisitAddressByStay);
        await Expect(stays.Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions
        {
            Name = "InvalidOperationException: 'page => page.Stays' reads Stays, a TimeSpan the page's URL holds as text, which the browser does not parse as .NET parses a TimeSpan: read a member that holds text, or read it on the server.",
            Exact = true,
        })).ToBeVisibleAsync();

        var ward = await NewWorld();
        await ward.Page.GotoAsync(RefusalPages.VisitAddressByWardAtEast);
        await Expect(ward.Page.Locator("#read")).ToHaveTextAsync("East");
    }
}
