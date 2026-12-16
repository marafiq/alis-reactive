using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.RequestsAndResponses;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenAReplyReadsBackAnInputSentAtAListPosition(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M6_F2.X10_31_0)]
    public async Task each_position_reads_back_the_name_its_card_sent()
    {
        var adaFirst = await NewWorld();
        await adaFirst.Page.GotoAsync(CarePages.CircleSentAsAForm);
        await adaFirst.Page.GetByRole(AriaRole.Region, new PageGetByRoleOptions { Name = "First member", Exact = true })
            .GetByRole(AriaRole.Textbox, new LocatorGetByRoleOptions { Name = "Name", Exact = true }).FillAsync("Ada");
        await adaFirst.Page.GetByRole(AriaRole.Region, new PageGetByRoleOptions { Name = "Second member", Exact = true })
            .GetByRole(AriaRole.Textbox, new LocatorGetByRoleOptions { Name = "Name", Exact = true }).FillAsync("Ben");
        await adaFirst.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Save", Exact = true }).ClickAsync();
        await Expect(adaFirst.Page.Locator("#bound")).ToHaveTextAsync("member 0 Ada and member 1 Ben");
        await Expect(adaFirst.Page.Locator("#first-sent")).ToHaveTextAsync("Ada");
        await Expect(adaFirst.Page.Locator("#second-sent")).ToHaveTextAsync("Ben");

        var benFirst = await NewWorld();
        await benFirst.Page.GotoAsync(CarePages.CircleSentAsAForm);
        await benFirst.Page.GetByRole(AriaRole.Region, new PageGetByRoleOptions { Name = "First member", Exact = true })
            .GetByRole(AriaRole.Textbox, new LocatorGetByRoleOptions { Name = "Name", Exact = true }).FillAsync("Ben");
        await benFirst.Page.GetByRole(AriaRole.Region, new PageGetByRoleOptions { Name = "Second member", Exact = true })
            .GetByRole(AriaRole.Textbox, new LocatorGetByRoleOptions { Name = "Name", Exact = true }).FillAsync("Ada");
        await benFirst.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Save", Exact = true }).ClickAsync();
        await Expect(benFirst.Page.Locator("#bound")).ToHaveTextAsync("member 0 Ben and member 1 Ada");
        await Expect(benFirst.Page.Locator("#first-sent")).ToHaveTextAsync("Ben");
        await Expect(benFirst.Page.Locator("#second-sent")).ToHaveTextAsync("Ada");
    }
}
