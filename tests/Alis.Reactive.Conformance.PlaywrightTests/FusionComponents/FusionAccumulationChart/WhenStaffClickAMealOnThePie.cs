using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.FusionComponents;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenStaffClickAMealOnThePie(string host) : FusionFixture(host)
{
    [Test]
    [FailsFor(Promises.M21_F75010.M21_X75010_0)]
    public async Task the_page_shows_the_share_of_the_meal_staff_clicked()
    {
        var ward = await NewWorld();
        await ward.Page.GotoAsync(CarePages.MealsEaten);
        await Expect(ward.Page.Locator("#meals-eaten").GetByText("Meals eaten this week", new LocatorGetByTextOptions { Exact = true })).ToBeVisibleAsync();
        await Expect(ward.Page.GetByRole(AriaRole.Status, new PageGetByRoleOptions { Name = "Share", Exact = true })).ToHaveTextAsync("No share");

        await ward.Page.Locator("#meals-eaten").GetByRole(AriaRole.Img, new LocatorGetByRoleOptions { Name = "Lunch: 35%. Meals", Exact = true }).ClickAsync();

        await Expect(ward.Page.GetByRole(AriaRole.Status, new PageGetByRoleOptions { Name = "Share", Exact = true })).ToHaveTextAsync("35");
    }
}
