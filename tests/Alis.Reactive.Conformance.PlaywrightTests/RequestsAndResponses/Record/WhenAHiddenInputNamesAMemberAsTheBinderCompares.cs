using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.RequestsAndResponses;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenAHiddenInputNamesAMemberAsTheBinderCompares(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M6_F1.M6_X58003_0)]
    public async Task the_member_the_request_sends_replaces_the_hidden_input()
    {
        var given = await NewWorld();
        await given.Page.GotoAsync(CarePages.WardTally);
        var sentGiven = await given.Page.RunAndWaitForRequestAsync(() => given.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Send the new total", Exact = true }).ClickAsync(), "**/ward-tally/totals");
        Assert.That(sentGiven.PostData, Is.EqualTo("%CE%A3=new"));
        await Expect(given.Page.Locator("#total-sent")).ToHaveTextAsync("Σ new");

        var typed = await NewWorld();
        await typed.Page.GotoAsync(CarePages.WardTally);
        await typed.Page.GetByRole(AriaRole.Textbox, new PageGetByRoleOptions { Name = "Total", Exact = true }).FillAsync("14");
        var sentTyped = await typed.Page.RunAndWaitForRequestAsync(() => typed.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Send the typed total", Exact = true }).ClickAsync(), "**/ward-tally/totals");
        Assert.That(sentTyped.PostData, Is.EqualTo("%CE%A3=14"));
        await Expect(typed.Page.Locator("#total-sent")).ToHaveTextAsync("Σ 14");
    }
}
