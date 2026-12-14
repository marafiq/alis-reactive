using Microsoft.Playwright;

namespace Alis.Reactive.Conformance.PlaywrightTests.Harness;

internal static class Waits
{
    private const float ActionMilliseconds = 5000;
    private const float NavigationMilliseconds = 15000;

    internal static void SetOnEveryExpectation() => Assertions.SetDefaultExpectTimeout(ActionMilliseconds);

    internal static void SetOn(IBrowserContext context)
    {
        context.SetDefaultTimeout(ActionMilliseconds);
        context.SetDefaultNavigationTimeout(NavigationMilliseconds);
    }
}
