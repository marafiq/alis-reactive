using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.Validation;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenACountHoldsAWholeNumberPastItsType(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M8_F3.X16_4_2)]
    public async Task a_count_below_the_least_int_shows_the_binders_message_and_nothing_is_sent()
    {
        var past = await NewWorld();
        await past.Page.GotoAsync(CarePages.SupplyRestock);
        await past.Page.GetByRole(AriaRole.Textbox, new PageGetByRoleOptions { Name = "Item", Exact = true }).FillAsync("Gloves");
        await past.Page.GetByRole(AriaRole.Textbox, new PageGetByRoleOptions { Name = "Count", Exact = true }).FillAsync("-2147483649");
        await past.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Save", Exact = true }).ClickAsync();
        await Expect(past.Page.GetByRole(AriaRole.Group, new PageGetByRoleOptions { Name = "Count", Exact = true })
            .GetByText("The value '-2147483649' is not valid for Count.", new LocatorGetByTextOptions { Exact = true })).ToBeVisibleAsync();
        await Expect(past.Page.Locator("#saved")).ToBeEmptyAsync();
        Assert.That(past.SentTo(CareEndpoints.SupplyRestocks), Is.EqualTo(0));

        var least = await NewWorld();
        await least.Page.GotoAsync(CarePages.SupplyRestock);
        await least.Page.GetByRole(AriaRole.Textbox, new PageGetByRoleOptions { Name = "Item", Exact = true }).FillAsync("Gloves");
        await least.Page.GetByRole(AriaRole.Textbox, new PageGetByRoleOptions { Name = "Count", Exact = true }).FillAsync("-2147483648");
        await least.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Save", Exact = true }).ClickAsync();
        await Expect(least.Page.Locator("#saved")).ToHaveTextAsync("Gloves: -2147483648");
        await Expect(least.Page.GetByRole(AriaRole.Listitem)).ToHaveCountAsync(0);
    }
}
