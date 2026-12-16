using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.RequestsAndResponses;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenASetMemberIsSentByAnInputUnderACondition(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M6_F1.X10_37_0)]
    public async Task the_set_value_is_sent_where_the_condition_fails_and_the_input_where_it_holds()
    {
        var asSet = await NewWorld();
        await asSet.Page.GotoAsync(CarePages.PreferredName);
        await asSet.Page.GetByRole(AriaRole.Textbox, new PageGetByRoleOptions { Name = "Name", Exact = true }).FillAsync("Bea");
        var set = await asSet.Page.RunAndWaitForRequestAsync(() => asSet.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Save the name", Exact = true }).ClickAsync(), "**" + CareEndpoints.PreferredNames + "**");
        Assert.That(set.Url, Does.EndWith(CareEndpoints.PreferredNames + "?Name=Ada"));
        await Expect(asSet.Page.Locator("#saved-name")).ToHaveTextAsync("Called Ada");

        var typed = await NewWorld();
        await typed.Page.GotoAsync(CarePages.PreferredName);
        await typed.Page.GetByRole(AriaRole.Checkbox, new PageGetByRoleOptions { Name = "Use the typed name", Exact = true }).CheckAsync();
        await typed.Page.GetByRole(AriaRole.Textbox, new PageGetByRoleOptions { Name = "Name", Exact = true }).FillAsync("Bea");
        var input = await typed.Page.RunAndWaitForRequestAsync(() => typed.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Save the name", Exact = true }).ClickAsync(), "**" + CareEndpoints.PreferredNames + "**");
        Assert.That(input.Url, Does.EndWith(CareEndpoints.PreferredNames + "?Name=Bea"));
        await Expect(typed.Page.Locator("#saved-name")).ToHaveTextAsync("Called Bea");
    }
}
