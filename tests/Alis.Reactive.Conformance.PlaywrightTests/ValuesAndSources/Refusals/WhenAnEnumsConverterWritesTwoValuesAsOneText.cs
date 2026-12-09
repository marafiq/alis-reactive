using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.ValuesAndSources;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenAnEnumsConverterWritesTwoValuesAsOneText(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M2_F1.M2_X62002_0)]
    public async Task the_page_is_refused_where_it_renders_naming_the_two_values_by_the_text_they_decode_to()
    {
        var refused = await NewWorld();
        await refused.Page.GotoAsync(RefusalPages.ShiftBedsOfPartsWrittenAsOneText);
        await Expect(refused.Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions
        {
            Name = "InvalidOperationException: 'r => r.Part' holds Early and Dawn in one form, \"early\", under the app's options, so the browser cannot tell "
                + "which one it holds; give one of them a JsonStringEnumMemberName of its own.",
            Exact = true,
        })).ToBeVisibleAsync();

        var rendered = await NewWorld();
        await rendered.Page.GotoAsync(RefusalPages.ShiftBedsOfPartsWrittenApart);
        var sent = await rendered.Page.RunAndWaitForRequestAsync(() => rendered.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Find beds", Exact = true }).ClickAsync(), "**/shift-beds/beds**");
        Assert.That(sent.Url, Does.EndWith("/refusals/values-and-sources/shift-beds/beds?Part=Dawn"));
        await Expect(rendered.Page.Locator("#beds")).ToHaveTextAsync("Beds of Dawn");
    }
}
