using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.RequestsAndResponses;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenAnInputBindsADictionaryKeyOfNumerals(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M6_F2.M6_X48005_0)]
    public async Task the_reply_reads_the_member_back_under_its_key()
    {
        var codes = await NewWorld();
        await codes.Page.GotoAsync(CarePages.RoomCodes);
        var sent = await codes.Page.RunAndWaitForRequestAsync(() => codes.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Save the codes", Exact = true }).ClickAsync(), "**/room-codes/saved");
        Assert.That(sent.PostData, Is.EqualTo("Codes%5B007%5D=K4"));
        await Expect(codes.Page.Locator("#codes-saved")).ToHaveTextAsync("room 007 K4");
        await Expect(codes.Page.Locator("#code-sent")).ToHaveTextAsync("K4");
    }
}
