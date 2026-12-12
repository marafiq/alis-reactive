using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.RequestsAndResponses;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenAnInputThatSendsNoFieldLeavesAPositionOfAList(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M6_F1.M6_X66001_0)]
    public async Task the_request_stops_before_it_is_sent()
    {
        var none = await NewWorld();
        await none.Page.GotoAsync(CarePages.FamilyAllergies);
        await none.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Save the allergies", Exact = true }).ClickAsync();
        await Expect(none.Page.Locator("#allergies-sending")).ToHaveTextAsync("Sending");
        await Expect(none.Page.Locator("#allergies-saved")).ToHaveTextAsync("-");
        Assert.That(none.ConsoleErrors, Is.EqualTo(new[] { "Input 'Members[1].Name' writes position 1 of a list inside container 'family-allergies', and no input inside it sends a field of position 0, so the endpoint's list would end before it on both hosts." }));
        Assert.That(none.SentTo(CareEndpoints.FamilyAllergiesSaved), Is.EqualTo(0));

        var penicillin = await NewWorld();
        await penicillin.Page.GotoAsync(CarePages.FamilyAllergies);
        await penicillin.Page.GetByRole(AriaRole.Checkbox, new PageGetByRoleOptions { Name = "Penicillin", Exact = true }).CheckAsync();
        var sent = await penicillin.Page.RunAndWaitForRequestAsync(() => penicillin.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Save the allergies", Exact = true }).ClickAsync(), "**/family-allergies/saved");
        Assert.That(sent.PostData, Is.EqualTo("Members%5B0%5D.Codes=PEN&Members%5B1%5D.Name=Ada"));
        await Expect(penicillin.Page.Locator("#allergies-saved")).ToHaveTextAsync("Saved PEN and Ada");
    }
}
