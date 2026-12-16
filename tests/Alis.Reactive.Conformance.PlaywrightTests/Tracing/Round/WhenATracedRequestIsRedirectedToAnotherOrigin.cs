using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.Tracing;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Tracing))]
[Category(Hosts.TracingName)]
public sealed class WhenATracedRequestIsRedirectedToAnotherOrigin(string host) : ConformanceFixture(host)
{
    [Test]
    [FailsFor(Promises.M26_F3.X20_4_1)]
    public async Task the_other_origins_preflight_decides_the_trace_headers()
    {
        var formulary = await NewWorld();
        await formulary.Page.GotoAsync(CarePages.PharmacyCheck);
        await formulary.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Check the moved formulary", Exact = true }).ClickAsync();
        await Expect(formulary.Page.Locator("#formulary-status")).ToHaveTextAsync("network");
        await formulary.Page.GotoAsync(WorldPages.SecondOriginLog);
        await Expect(formulary.Page.GetByRole(AriaRole.Listitem)).ToHaveTextAsync(["OPTIONS " + WorldEndpoints.FormularyStock]);

        var pharmacy = await NewWorld();
        await pharmacy.Page.GotoAsync(CarePages.PharmacyCheck);
        await pharmacy.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Check the moved pharmacy", Exact = true }).ClickAsync();
        await Expect(pharmacy.Page.Locator("#moved-pharmacy-status")).ToHaveTextAsync("redirect");
        await pharmacy.Page.GotoAsync(WorldPages.SecondOriginLog);
        await Expect(pharmacy.Page.GetByRole(AriaRole.Listitem)).ToHaveTextAsync(["OPTIONS " + WorldEndpoints.PharmacyStock, "GET " + WorldEndpoints.PharmacyStock]);

        var ward = await NewWorld();
        await ward.Page.GotoAsync(CarePages.PharmacyCheck);
        await ward.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Check the moved ward", Exact = true }).ClickAsync();
        await Expect(ward.Page.Locator("#moved-ward-echo")).ToHaveTextAsync("traceparent flags 01 in the page's trace");
    }
}
