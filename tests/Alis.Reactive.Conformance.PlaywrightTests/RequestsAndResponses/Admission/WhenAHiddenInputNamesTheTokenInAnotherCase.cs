using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.RequestsAndResponses;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.AntiforgeryField))]
[Category(Hosts.AntiforgeryFieldName)]
public sealed class WhenAHiddenInputNamesTheTokenInAnotherCase(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M6_F1.M6_X58002_0)]
    public async Task the_request_sends_its_own_token_alone()
    {
        var slip = await NewWorld();
        await slip.Page.GotoAsync(CarePages.TransferSlip);
        var sent = await slip.Page.RunAndWaitForRequestAsync(() => slip.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Transfer to East", Exact = true }).ClickAsync(), "**/transfer-slip/transferred");
        Assert.That(sent.PostData, Does.StartWith("Resident=Ada+Hart&Ward=East&__RequestVerificationToken=").And.Not.Contain("__requestverificationtoken"));
        await Expect(slip.Page.Locator("#transferred")).ToHaveTextAsync("Ada Hart transferred to East");
    }
}
