using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.RequestsAndResponses;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenAJsonBodySetsAMemberPastAListPosition(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M6_F1.X9_50_0)]
    public async Task the_set_member_is_checked_and_sent_beside_the_containers_inputs_and_an_input_wins_its_own_name()
    {
        var team = await NewWorld();
        await team.Page.GotoAsync(CarePages.CareTeam);
        await team.Page.GetByRole(AriaRole.Region, new PageGetByRoleOptions { Name = "Lead", Exact = true })
            .GetByRole(AriaRole.Textbox, new LocatorGetByRoleOptions { Name = "Name", Exact = true }).FillAsync("Ada");
        await team.Page.GetByRole(AriaRole.Region, new PageGetByRoleOptions { Name = "Carer", Exact = true })
            .GetByRole(AriaRole.Textbox, new LocatorGetByRoleOptions { Name = "Name", Exact = true }).FillAsync("Ben");
        await team.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Save", Exact = true }).ClickAsync();
        await Expect(team.Page.Locator("#saved")).ToHaveTextAsync("Ada as Lead and Ben as Carer");

        var noCarersRole = await NewWorld();
        await noCarersRole.Page.GotoAsync(CarePages.CareTeam);
        await noCarersRole.Page.GetByRole(AriaRole.Region, new PageGetByRoleOptions { Name = "Lead", Exact = true })
            .GetByRole(AriaRole.Textbox, new LocatorGetByRoleOptions { Name = "Name", Exact = true }).FillAsync("Ada");
        await noCarersRole.Page.GetByRole(AriaRole.Region, new PageGetByRoleOptions { Name = "Carer", Exact = true })
            .GetByRole(AriaRole.Textbox, new LocatorGetByRoleOptions { Name = "Name", Exact = true }).FillAsync("Ben");
        await noCarersRole.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Save without the carer's role", Exact = true }).ClickAsync();
        await Expect(noCarersRole.Page.GetByRole(AriaRole.Listitem)).ToHaveTextAsync(["Give each member a role."]);
        Assert.That(noCarersRole.SentTo(CareEndpoints.CareTeams), Is.EqualTo(0));
    }
}
