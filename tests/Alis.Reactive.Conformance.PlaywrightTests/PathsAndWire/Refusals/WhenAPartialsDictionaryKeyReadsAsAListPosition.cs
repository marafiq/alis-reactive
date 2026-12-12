using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.PathsAndWire;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenAPartialsDictionaryKeyReadsAsAListPosition(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M15_F1.M15_X2_0)]
    public async Task the_view_is_refused_where_it_renders_and_a_key_named_by_text_binds()
    {
        var refused = await NewWorld();
        await refused.Page.GotoAsync(RefusalPages.Index);
        await refused.Page.GetByRole(AriaRole.Link, new PageGetByRoleOptions { Name = "Open the dose book keyed by number", Exact = true }).ClickAsync();
        await Expect(refused.Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions
        {
            Name = "InvalidOperationException: 'Doses[0]' renders a partial under the dictionary key '0', which its prefix holds as text "
                + "and a JSON body reads as list position 0, so the endpoint never binds the entry: "
                + "key the dictionary by a text that is not digits alone, or bind the entry's members in this view.",
            Exact = true,
        })).ToBeVisibleAsync();

        var saved = await NewWorld();
        await saved.Page.GotoAsync(RefusalPages.Index);
        await saved.Page.GetByRole(AriaRole.Link, new PageGetByRoleOptions { Name = "Open the dose book keyed by name", Exact = true }).ClickAsync();
        await saved.Page.GetByRole(AriaRole.Textbox, new PageGetByRoleOptions { Name = "Amount", Exact = true }).FillAsync("8 mg");
        await saved.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Save", Exact = true }).ClickAsync();
        await Expect(saved.Page.Locator("#saved")).ToHaveTextAsync("dose am 8 mg");
    }
}
