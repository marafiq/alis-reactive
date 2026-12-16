using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.RequestsAndResponses;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenAReplyComparesAnEnumTheRequestSet(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M6_F2.X10_40_0)]
    public async Task the_member_read_back_equals_the_value_it_was_set_to()
    {
        var night = await NewWorld();
        await night.Page.GotoAsync(CarePages.ShiftSignIn);
        await night.Page.GetByRole(AriaRole.Textbox, new PageGetByRoleOptions { Name = "Name", Exact = true }).FillAsync("Ada");
        await night.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Sign in for the night", Exact = true }).ClickAsync();
        await Expect(night.Page.Locator("#signed-in")).ToHaveTextAsync("Ada on the Night shift with badge B-12");
        await Expect(night.Page.Locator("#shift-sent")).ToHaveTextAsync("The night shift");

        var day = await NewWorld();
        await day.Page.GotoAsync(CarePages.ShiftSignIn);
        await day.Page.GetByRole(AriaRole.Textbox, new PageGetByRoleOptions { Name = "Name", Exact = true }).FillAsync("Ada");
        await day.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Sign in for the day", Exact = true }).ClickAsync();
        await Expect(day.Page.Locator("#signed-in")).ToHaveTextAsync("Ada on the Day shift with badge B-12");
        await Expect(day.Page.Locator("#shift-sent")).ToHaveTextAsync("Another shift");
    }
}
