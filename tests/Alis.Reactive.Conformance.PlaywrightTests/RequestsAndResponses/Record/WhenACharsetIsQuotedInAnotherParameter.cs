using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.RequestsAndResponses;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenACharsetIsQuotedInAnotherParameter(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M6_F2.M6_X45007_0)]
    public async Task the_text_is_decoded_by_the_media_types_own_charset()
    {
        var quoted = await NewWorld();
        await quoted.Page.GotoAsync(CarePages.DietNoteWithAQuotedProfile);
        await quoted.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Load note", Exact = true }).ClickAsync();
        await Expect(quoted.Page.Locator("#diet-note")).ToHaveTextAsync("café");

        var windows = await NewWorld();
        await windows.Page.GotoAsync(CarePages.DietNoteInWindows1252);
        await windows.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Load note", Exact = true }).ClickAsync();
        await Expect(windows.Page.Locator("#diet-note")).ToHaveTextAsync("café");
    }
}
