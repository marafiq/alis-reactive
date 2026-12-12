using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.NativeComponents;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenACheckListsOptionsAreTheDaysNumbers(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M24_F4.M24_X20_0)]
    public async Task the_box_of_the_day_the_member_holds_starts_checked()
    {
        var rota = await NewWorld();
        await rota.Page.GotoAsync(CarePages.VisitRota);
        await Expect(rota.Page.GetByRole(AriaRole.Group, new PageGetByRoleOptions { Name = "Chaplain visits", Exact = true }).GetByRole(AriaRole.Checkbox, new LocatorGetByRoleOptions { Name = "Tue", Exact = true })).ToBeCheckedAsync();
        await Expect(rota.Page.GetByRole(AriaRole.Group, new PageGetByRoleOptions { Name = "Chaplain visits", Exact = true }).GetByRole(AriaRole.Checkbox, new LocatorGetByRoleOptions { Name = "Mon", Exact = true })).Not.ToBeCheckedAsync();
    }
}
