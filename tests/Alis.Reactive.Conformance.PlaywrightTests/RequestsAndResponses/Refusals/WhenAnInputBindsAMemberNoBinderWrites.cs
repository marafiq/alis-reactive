using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.RequestsAndResponses;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenAnInputBindsAMemberNoBinderWrites(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M6_F1.M6_X66002_0)]
    public async Task the_input_is_refused_where_the_view_renders_and_one_over_an_init_setter_is_sent()
    {
        var getterAlone = await NewWorld();
        await getterAlone.Page.GotoAsync(RefusalPages.DoseCapInputWithAGetterAlone);
        await Expect(getterAlone.Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions
        {
            Name = "InvalidOperationException: Input 'Max' binds a member no binder writes inside container 'dose-cap', which a request sends: "
                + "it has no setter and no constructor parameter, so the endpoint keeps its start whatever the container sends; give it a setter, or render the input outside the container.",
            Exact = true,
        })).ToBeVisibleAsync();

        var initSetter = await NewWorld();
        await initSetter.Page.GotoAsync(RefusalPages.DoseCapInputWithAnInitSetter);
        await initSetter.Page.GetByRole(AriaRole.Textbox, new PageGetByRoleOptions { Name = "Max", Exact = true }).FillAsync("9");
        await initSetter.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Cap the dose", Exact = true }).ClickAsync();
        await Expect(initSetter.Page.Locator("#capped")).ToHaveTextAsync("Max 9");
    }
}
