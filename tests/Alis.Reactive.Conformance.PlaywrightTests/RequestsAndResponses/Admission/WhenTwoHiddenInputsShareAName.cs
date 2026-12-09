using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.RequestsAndResponses;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenTwoHiddenInputsShareAName(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M6_F2.M6_X66009_0)]
    public async Task the_reply_reads_back_the_first_value_the_endpoint_binds()
    {
        var transfer = await NewWorld();
        await transfer.Page.GotoAsync(CarePages.WardMove);
        var sent = await transfer.Page.RunAndWaitForRequestAsync(() => transfer.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Transfer", Exact = true }).ClickAsync(), "**/ward-move/moves");
        Assert.That(sent.PostData, Is.EqualTo("Ward=North&Ward=South"));
        await Expect(transfer.Page.Locator("#bound-ward")).ToHaveTextAsync("North");
        await Expect(transfer.Page.Locator("#sent-ward")).ToHaveTextAsync("North");
    }
}
