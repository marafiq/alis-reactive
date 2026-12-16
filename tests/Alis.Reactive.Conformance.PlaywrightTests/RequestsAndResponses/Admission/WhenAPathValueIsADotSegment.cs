using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.RequestsAndResponses;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenAPathValueIsADotSegment(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M6_F1.X9_49_0)]
    public async Task one_dot_sends_no_request_and_its_finally_runs()
    {
        var desk = await NewWorld();
        await desk.Page.GotoAsync(CarePages.OpenRoom);
        await desk.Page.GetByRole(AriaRole.Textbox, new PageGetByRoleOptions { Name = "Room code", Exact = true }).FillAsync(".");
        await desk.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Open room", Exact = true }).ClickAsync();
        await Expect(desk.Page.Locator("#room-status")).ToHaveTextAsync("Done");
        await Expect(desk.Page.Locator("#room")).ToHaveTextAsync("-");

        var opened = await NewWorld();
        await opened.Page.GotoAsync(CarePages.OpenRoom);
        await opened.Page.GetByRole(AriaRole.Textbox, new PageGetByRoleOptions { Name = "Room code", Exact = true }).FillAsync("B.12");
        var sent = await opened.Page.RunAndWaitForRequestAsync(() => opened.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Open room", Exact = true }).ClickAsync(), "**/Rooms/*");
        Assert.That(sent.Method, Is.EqualTo("GET"));
        Assert.That(sent.Url, Does.EndWith("/Rooms/B.12"));
        await Expect(opened.Page.Locator("#room")).ToHaveTextAsync("Room B.12 is ready");
        await Expect(opened.Page.Locator("#room-status")).ToHaveTextAsync("Done");
    }

    [Test]
    [FailsFor(Promises.M6_F1.X9_49_1)]
    public async Task two_dots_send_no_request_and_its_finally_runs()
    {
        var desk = await NewWorld();
        await desk.Page.GotoAsync(CarePages.OpenRoom);
        await desk.Page.GetByRole(AriaRole.Textbox, new PageGetByRoleOptions { Name = "Room code", Exact = true }).FillAsync("..");
        await desk.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Open room", Exact = true }).ClickAsync();
        await Expect(desk.Page.Locator("#room-status")).ToHaveTextAsync("Done");
        await Expect(desk.Page.Locator("#room")).ToHaveTextAsync("-");

        var opened = await NewWorld();
        await opened.Page.GotoAsync(CarePages.OpenRoom);
        await opened.Page.GetByRole(AriaRole.Textbox, new PageGetByRoleOptions { Name = "Room code", Exact = true }).FillAsync("...");
        var sent = await opened.Page.RunAndWaitForRequestAsync(() => opened.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Open room", Exact = true }).ClickAsync(), "**/Rooms/*");
        Assert.That(sent.Method, Is.EqualTo("GET"));
        Assert.That(sent.Url, Does.EndWith("/Rooms/..."));
        await Expect(opened.Page.Locator("#room")).ToHaveTextAsync("Room ... is ready");
        await Expect(opened.Page.Locator("#room-status")).ToHaveTextAsync("Done");
    }
}
