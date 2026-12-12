using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.RequestsAndResponses;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenAHiddenInputNamesASetMemberInAnotherCase(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M6_F1.M6_X48004_0)]
    public async Task the_member_the_request_sets_replaces_the_hidden_input()
    {
        var rename = await NewWorld();
        await rename.Page.GotoAsync(CarePages.ResidentRename);
        var sent = await rename.Page.RunAndWaitForRequestAsync(() => rename.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Rename to Ada Hart", Exact = true }).ClickAsync(), "**/resident-rename/renamed");
        Assert.That(sent.PostData, Is.EqualTo("Ward=North&Name=Ada+Hart"));
        await Expect(rename.Page.Locator("#renamed")).ToHaveTextAsync("Renamed to Ada Hart in North");
    }
}
