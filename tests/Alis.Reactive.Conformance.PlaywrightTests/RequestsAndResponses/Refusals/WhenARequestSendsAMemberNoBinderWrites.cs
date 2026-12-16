using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.RequestsAndResponses;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenARequestSendsAMemberNoBinderWrites(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M6_F1.M6_X49004_0)]
    public async Task the_member_is_refused_where_the_view_renders_and_one_with_an_init_setter_is_sent()
    {
        var getterAlone = await NewWorld();
        await getterAlone.Page.GotoAsync(RefusalPages.DoseCapWithAGetterAlone);
        await Expect(getterAlone.Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions
        {
            Name = "InvalidOperationException: 'cap => cap.Max' sends a member no binder writes: it has no setter and no constructor parameter, "
                + "so the endpoint keeps its start whatever the request sends; give it a setter, or leave it out of the request.",
            Exact = true,
        })).ToBeVisibleAsync();

        var initSetter = await NewWorld();
        await initSetter.Page.GotoAsync(RefusalPages.DoseCapWithAnInitSetter);
        await initSetter.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Cap the dose", Exact = true }).ClickAsync();
        await Expect(initSetter.Page.Locator("#capped")).ToHaveTextAsync("Max 0");
    }
}
