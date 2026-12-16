using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.FusionComponents;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenStaffOrganizeTheMorningCareSchedule(string host) : FusionFixture(host)
{
    [Test]
    [FailsFor(Promises.M21_F23.M21_X251_0)]
    public async Task the_round_leader_can_put_the_room_or_the_resident_first()
    {
        var rounds = await NewWorld();
        await rounds.Page.GotoAsync(CarePages.GridColumns);
        var headers = rounds.Page.GetByRole(AriaRole.Columnheader);
        await Expect(headers).ToHaveTextAsync(new[] { "Resident", "Room", "Visit", "Care partner" }, new() { UseInnerText = true });

        await rounds.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Put room first", Exact = true }).ClickAsync();
        await Expect(headers).ToHaveTextAsync(new[] { "Room", "Resident", "Visit", "Care partner" }, new() { UseInnerText = true });

        await rounds.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Put room first", Exact = true }).ClickAsync();
        await Expect(headers).ToHaveTextAsync(new[] { "Room", "Resident", "Visit", "Care partner" }, new() { UseInnerText = true });

        await rounds.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Put resident first", Exact = true }).ClickAsync();
        await Expect(headers).ToHaveTextAsync(new[] { "Resident", "Room", "Visit", "Care partner" }, new() { UseInnerText = true });
    }

    [Test]
    [FailsFor(Promises.M21_F23.M21_X252_0)]
    public async Task the_handover_field_count_tracks_the_columns_staff_can_see()
    {
        var handover = await NewWorld();
        await handover.Page.GotoAsync(CarePages.GridColumns);
        var summary = handover.Page.GetByRole(AriaRole.Status, new PageGetByRoleOptions { Name = "Schedule fields", Exact = true });
        var headers = handover.Page.GetByRole(AriaRole.Columnheader);

        await handover.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Hide care partner", Exact = true }).ClickAsync();
        await Expect(summary).ToHaveTextAsync("3 fields shown");
        await Expect(headers).ToHaveTextAsync(new[] { "Resident", "Room", "Visit" }, new() { UseInnerText = true });

        await handover.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Show care partner", Exact = true }).ClickAsync();
        await Expect(summary).ToHaveTextAsync("4 fields shown");
        await Expect(headers).ToHaveTextAsync(new[] { "Resident", "Room", "Visit", "Care partner" }, new() { UseInnerText = true });
    }
}
