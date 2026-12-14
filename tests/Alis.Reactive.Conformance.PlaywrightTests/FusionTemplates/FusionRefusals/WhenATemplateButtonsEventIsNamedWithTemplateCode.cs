using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.FusionTemplates;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenATemplateButtonsEventIsNamedWithTemplateCode(string host) : FusionFixture(host)
{
    [Test]
    [FailsFor(Promises.M22_F3.M22_X14_0)]
    public async Task the_page_is_refused_where_the_event_is_declared_naming_it()
    {
        var refused = await NewWorld();
        await refused.Page.GotoAsync(RefusalPages.ReviewBoardByTemplatedEvent);
        await Expect(refused.Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions
        {
            Name = "InvalidOperationException: The event name 'review:${resident}' holds a $ or a \\, which a template that raises it reads as code; "
                + "name it with neither.",
            Exact = true,
        })).ToBeVisibleAsync();

        var rendered = await NewWorld();
        await rendered.Page.GotoAsync(RefusalPages.ReviewBoardByPlainEvent);
        await rendered.Page.GetByRole(AriaRole.Grid).GetByRole(AriaRole.Row).Filter(new LocatorFilterOptions { Has = rendered.Page.GetByRole(AriaRole.Gridcell, new PageGetByRoleOptions { Name = "Bo", Exact = true }) })
            .GetByRole(AriaRole.Button, new LocatorGetByRoleOptions { Name = "Review", Exact = true }).ClickAsync();

        await Expect(rendered.Page.Locator("#reviewing")).ToHaveTextAsync("R-102");
    }
}
