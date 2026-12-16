using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.Validation;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenTheLeastHoldsACharacterOnlyDotNetReadsAsBlank(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M8_F3.M8_X2_0)]
    public async Task a_zero_width_no_break_space_fails_before_sending_and_a_next_line_sends_the_start()
    {
        var round = await NewWorld();
        await round.Page.GotoAsync(CarePages.LeastDoseRound);
        await round.Page.GetByRole(AriaRole.Textbox, new PageGetByRoleOptions { Name = "Least", Exact = true }).FillAsync("﻿");
        await round.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Save", Exact = true }).ClickAsync();
        await Expect(round.Page.GetByRole(AriaRole.Group, new PageGetByRoleOptions { Name = "Least dose", Exact = true })
            .GetByText("The value '﻿' is not valid for Least.", new LocatorGetByTextOptions { Exact = true })).ToBeVisibleAsync();
        await Expect(round.Page.Locator("#saved")).ToBeEmptyAsync();
        Assert.That(round.SentTo(CareEndpoints.LeastDoseRounds), Is.EqualTo(0));

        var blank = await NewWorld();
        await blank.Page.GotoAsync(CarePages.LeastDoseRound);
        await blank.Page.GetByRole(AriaRole.Textbox, new PageGetByRoleOptions { Name = "Least", Exact = true }).FillAsync("\u0085");
        await blank.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Save", Exact = true }).ClickAsync();
        await Expect(blank.Page.Locator("#saved")).ToHaveTextAsync("0, 0");
        await Expect(blank.Page.GetByRole(AriaRole.Group, new PageGetByRoleOptions { Name = "Least dose", Exact = true })
            .GetByText("The value '\u0085' is not valid for Least.", new LocatorGetByTextOptions { Exact = true })).ToBeHiddenAsync();
    }
}
