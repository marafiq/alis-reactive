using Alis.Reactive.Declarations;
using Alis.Reactive.Vendors;

namespace Alis.Reactive.NativeWebComponents.Components;

/// <summary>The UI SDK pagination control.</summary>
public sealed partial class NativeWebPagination : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
    /// <summary>Gets the current Page value.</summary>
    public Property<int> Page => Property<int>();
    /// <summary>Fires when the pagination value changes.</summary>
    public Event<NativeWebChange<int>> PageChange => Event<NativeWebChange<int>>("pagechange");
}
