using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.ArrayLambdas;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenALambdaCastsADoubleToAFloat(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M4_F1.M4_X64002_0)]
    public async Task the_page_is_refused_where_the_view_renders_naming_the_cast()
    {
        var refused = await NewWorld();
        await refused.Page.GotoAsync(RefusalPages.PumpSettingMatched);
        await Expect(refused.Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions
        {
            Name = "InvalidOperationException: '(float)d.Milligrams' casts a number to a narrower one, which changes the value as C# computes it and not as the browser does; "
                + "compare the member itself.",
            Exact = true,
        })).ToBeVisibleAsync();

        var rendered = await NewWorld();
        await rendered.Page.GotoAsync(RefusalPages.PrescriptionMatched);
        await Expect(rendered.Page.Locator("#count")).ToHaveTextAsync("1");
    }
}
