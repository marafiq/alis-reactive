using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.RequestsAndResponses;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenAReplyReadsAMemberAContainerSendsInJson(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M6_F2.X10_38_0)]
    public async Task the_read_is_refused_where_the_view_renders_and_so_is_a_read_of_a_holder_of_a_sent_member()
    {
        var container = await NewWorld();
        await container.Page.GotoAsync(RefusalPages.VisitorPassSentInJson);
        await Expect(container.Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions
        {
            Name = "InvalidOperationException: 'sent => sent.Name' is sent in the request's JSON body, and a reply reads back only a member the request sent in its path, query or form data; "
                + "read the value from its source, or send the member in the path, query or form data.",
            Exact = true,
        })).ToBeVisibleAsync();

        var holder = await NewWorld();
        await holder.Page.GotoAsync(RefusalPages.VisitorPassReadByItsHolder);
        await Expect(holder.Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions
        {
            Name = "InvalidOperationException: 'sent => sent.Visitor' holds a member that is sent in the request's JSON body, and a reply reads back only a member the request sent in its path, query or form data; "
                + "read the value from its source, or send the member in the path, query or form data.",
            Exact = true,
        })).ToBeVisibleAsync();

        var form = await NewWorld();
        await form.Page.GotoAsync(RefusalPages.VisitorPassSentAsAForm);
        await form.Page.GetByRole(AriaRole.Textbox, new PageGetByRoleOptions { Name = "Name", Exact = true }).FillAsync("Ada");
        await form.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Issue the pass", Exact = true }).ClickAsync();
        await Expect(form.Page.Locator("#pass-name")).ToHaveTextAsync("Ada");
    }
}
