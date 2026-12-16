using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.FusionComponents;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenANurseAnswersTheFamily(string host) : FusionFixture(host)
{
    [Test]
    [FailsFor(Promises.M21_F73003.M21_X73003_0)]
    public async Task the_chat_shows_the_message_the_nurse_sent()
    {
        var chat = await NewWorld();
        await chat.Page.GotoAsync(CarePages.FamilyChat);
        await Expect(chat.Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions { Name = "Family chat", Exact = true })).ToBeVisibleAsync();
        var sent = chat.Page.GetByRole(AriaRole.Status, new PageGetByRoleOptions { Name = "Last message sent", Exact = true });
        await Expect(sent).ToHaveTextAsync("Nothing sent");

        await chat.Page.Locator("#family-chat").GetByRole(AriaRole.Textbox).PressSequentiallyAsync("She ate well today");
        await chat.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Submit", Exact = true }).ClickAsync();

        await Expect(sent).ToHaveTextAsync("She ate well today");
    }
}
