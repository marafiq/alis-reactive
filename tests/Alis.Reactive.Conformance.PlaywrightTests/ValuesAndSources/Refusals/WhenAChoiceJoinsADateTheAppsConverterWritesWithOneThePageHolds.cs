using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.ValuesAndSources;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.DateConverter))]
[Category(Hosts.DateConverterName)]
public sealed class WhenAChoiceJoinsADateTheAppsConverterWritesWithOneThePageHolds(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M2_F1.M2_X7_0)]
    public async Task the_page_is_refused_where_the_view_renders_naming_the_choice_and_the_read()
    {
        var visit = await NewWorld();
        await visit.Page.GotoAsync(RefusalPages.VisitDay);
        await Expect(visit.Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions
        {
            Name = "InvalidOperationException: A choice joins 'visit.Rescheduled', which the app's JSON converter writes unlike JavaScript's value, "
                + "with another value read from the page; choose between it and a value the view writes, or choose on the server.",
            Exact = true,
        })).ToBeVisibleAsync();

        await visit.Page.GotoAsync(RefusalPages.VisitWard);
        await visit.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Show the visit ward", Exact = true }).ClickAsync();
        await Expect(visit.Page.Locator("#ward")).ToHaveTextAsync("North");
    }
}
