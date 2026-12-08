using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.NativeComponents;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenARadioGroupsOptionsAreTheLevelsNumbers(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M24_F7.M24_X52001_0)]
    public async Task the_radio_of_the_level_the_member_holds_starts_checked()
    {
        var care = await NewWorld();
        await care.Page.GotoAsync(CarePages.CarePlanLevel);
        await Expect(care.Page.GetByRole(AriaRole.Group, new PageGetByRoleOptions { Name = "Care plan level", Exact = true }).GetByRole(AriaRole.Radio, new LocatorGetByRoleOptions { Name = "Assisted", Exact = true })).ToBeCheckedAsync();
        await Expect(care.Page.GetByRole(AriaRole.Group, new PageGetByRoleOptions { Name = "Care plan level", Exact = true }).GetByRole(AriaRole.Radio, new LocatorGetByRoleOptions { Name = "Independent", Exact = true })).Not.ToBeCheckedAsync();
    }
}
