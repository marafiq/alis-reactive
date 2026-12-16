using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.RequestsAndResponses;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenAContainerSendsAListPositionPastOneItLacks(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M6_F1.M6_X48007_0)]
    public async Task the_request_stops_before_it_is_sent()
    {
        var second = await NewWorld();
        await second.Page.GotoAsync(CarePages.FamilyOfTheSecondMember);
        await second.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Save the family", Exact = true }).ClickAsync();
        await Expect(second.Page.Locator("#family-sending")).ToHaveTextAsync("Sending");
        await Expect(second.Page.Locator("#family-saved")).ToHaveTextAsync("-");
        Assert.That(second.ConsoleErrors, Is.EqualTo(new[] { "Input 'Members[1].Name' writes position 1 of a list inside container 'family-members', and no input inside it writes position 0, so the endpoint's list would end before it on both hosts." }));

        var both = await NewWorld();
        await both.Page.GotoAsync(CarePages.FamilyOfBothMembers);
        var sent = await both.Page.RunAndWaitForRequestAsync(() => both.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Save the family", Exact = true }).ClickAsync(), "**/family-member-edit/saved");
        Assert.That(sent.PostData, Is.EqualTo("Members%5B0%5D.Name=Ada&Members%5B1%5D.Name=Ben"));
        await Expect(both.Page.Locator("#family-saved")).ToHaveTextAsync("Saved Ada and Ben");
    }
}
