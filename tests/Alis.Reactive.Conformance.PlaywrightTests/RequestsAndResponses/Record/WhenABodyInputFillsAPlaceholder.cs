using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.RequestsAndResponses;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenABodyInputFillsAPlaceholder(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M6_F1.M6_X58001_0)]
    public async Task the_input_fills_the_placeholder_and_the_body_together()
    {
        var order = await NewWorld();
        await order.Page.GotoAsync(CarePages.OrderAmend);
        await order.Page.GetByRole(AriaRole.Textbox, new PageGetByRoleOptions { Name = "Order code", Exact = true }).FillAsync("RX-7");
        var sent = await order.Page.RunAndWaitForRequestAsync(() => order.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Amend the order", Exact = true }).ClickAsync(), "**/order-amend/orders/*");
        Assert.That(sent.Url, Does.EndWith("/order-amend/orders/RX-7"));
        Assert.That(sent.PostData, Is.EqualTo("{\"code\":\"RX-7\"}"));
        await Expect(order.Page.Locator("#amended")).ToHaveTextAsync("Order RX-7 amended as RX-7");
    }
}
