using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.ArrayLambdas;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenALambdaWidensAFloatToADouble(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M4_F1.M4_X68002_0)]
    public async Task a_float_compared_with_a_double_is_refused_where_the_view_renders_naming_the_float()
    {
        var refused = await NewWorld();
        await refused.Page.GotoAsync(RefusalPages.InfusionsAtTheBolus);
        await Expect(refused.Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions
        {
            Name = "InvalidOperationException: 'i.Millilitres' is a float widened to a double, which .NET reads as the float's binary value, 0.10000000149011612 for 0.1f, "
                + "and the browser as its text, 0.1; compare it with a float value, such as d => d.Weight == 0.1f, or declare it double or decimal.",
            Exact = true,
        })).ToBeVisibleAsync();

        var rendered = await NewWorld();
        await rendered.Page.GotoAsync(RefusalPages.TheInfusionRound);
        await Expect(rendered.Page.Locator("#count")).ToHaveTextAsync("1");
    }

    [Test]
    [FailsFor(Promises.M4_F1.M4_X68002_1)]
    public async Task a_sum_of_floats_is_refused_where_the_view_renders_naming_the_float()
    {
        var refused = await NewWorld();
        await refused.Page.GotoAsync(RefusalPages.InfusionVolumesTotalled);
        await Expect(refused.Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions
        {
            Name = "InvalidOperationException: 'i.Millilitres' is a float widened to a double, which .NET reads as the float's binary value, 0.10000000149011612 for 0.1f, "
                + "and the browser as its text, 0.1; compare it with a float value, such as d => d.Weight == 0.1f, or declare it double or decimal.",
            Exact = true,
        })).ToBeVisibleAsync();

        var rendered = await NewWorld();
        await rendered.Page.GotoAsync(RefusalPages.TheInfusionRound);
        await Expect(rendered.Page.Locator("#total")).ToHaveTextAsync("0.3");
    }

    [Test]
    [FailsFor(Promises.M4_F1.M4_X68002_2)]
    public async Task a_float_coalesced_with_a_double_is_refused_where_the_view_renders_naming_the_float()
    {
        var refused = await NewWorld();
        await refused.Page.GotoAsync(RefusalPages.InfusionFlushesTotalled);
        await Expect(refused.Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions
        {
            Name = "InvalidOperationException: 'i.Flush' is a float widened to a double, which .NET reads as the float's binary value, 0.10000000149011612 for 0.1f, "
                + "and the browser as its text, 0.1; compare it with a float value, such as d => d.Weight == 0.1f, or declare it double or decimal.",
            Exact = true,
        })).ToBeVisibleAsync();

        var rendered = await NewWorld();
        await rendered.Page.GotoAsync(RefusalPages.TheInfusionRound);
        await Expect(rendered.Page.Locator("#flushes")).ToHaveTextAsync("1");
    }
}
