using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.RequestsAndResponses;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenAJsonLiteralIsWrittenByItsMembersConverter(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M6_F1.X9_51_0)]
    public async Task the_literal_is_sent_as_the_members_converter_writes_it()
    {
        var asText = await NewWorld();
        await asText.Page.GotoAsync(CarePages.DueBalance);
        var text = await asText.Page.RunAndWaitForRequestAsync(() => asText.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Record the due as text", Exact = true }).ClickAsync(), "**" + CareEndpoints.DuesWrittenAsText);
        Assert.That(text.PostData, Is.EqualTo("{\"due\":\"12\"}"));
        await Expect(asText.Page.Locator("#recorded-due")).ToHaveTextAsync("Due 12");

        var asANumber = await NewWorld();
        await asANumber.Page.GotoAsync(CarePages.DueBalance);
        var number = await asANumber.Page.RunAndWaitForRequestAsync(() => asANumber.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Record the due as a number", Exact = true }).ClickAsync(), "**" + CareEndpoints.Dues);
        Assert.That(number.PostData, Is.EqualTo("{\"due\":12}"));
        await Expect(asANumber.Page.Locator("#recorded-due")).ToHaveTextAsync("Due 12");
    }
}
