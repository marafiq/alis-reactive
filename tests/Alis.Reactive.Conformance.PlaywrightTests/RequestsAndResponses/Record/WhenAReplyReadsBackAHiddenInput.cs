using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.RequestsAndResponses;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenAReplyReadsBackAHiddenInput(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M6_F2.X10_39_0)]
    public async Task the_reply_reads_the_hidden_value_the_container_sent()
    {
        var shift = await NewWorld();
        await shift.Page.GotoAsync(CarePages.ShiftSignIn);
        await shift.Page.GetByRole(AriaRole.Textbox, new PageGetByRoleOptions { Name = "Name", Exact = true }).FillAsync("Ada");
        await shift.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Sign in for the night", Exact = true }).ClickAsync();
        await Expect(shift.Page.Locator("#signed-in")).ToHaveTextAsync("Ada on the Night shift with badge B-12");
        await Expect(shift.Page.Locator("#badge-sent")).ToHaveTextAsync("B-12");
    }
}
