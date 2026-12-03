using Alis.Reactive.Vendors;

namespace Alis.Reactive.NativeWebComponents.Components;

internal static class NativeWebCallbackListening
{
    internal static ComponentVendor Vendor { get; } = ComponentVendor.DefineCallbackProperties("nativeWebCallbacks", "");
}
