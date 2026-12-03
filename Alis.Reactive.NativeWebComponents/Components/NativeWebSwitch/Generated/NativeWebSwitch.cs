using Alis.Reactive.Declarations;
using Alis.Reactive.Vendors;

namespace Alis.Reactive.NativeWebComponents.Components;

/// <summary>The UI SDK switch control.</summary>
public sealed partial class NativeWebSwitch : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
    /// <summary>Gets the current Checked value.</summary>
    public Property<bool> Checked => Property<bool>();
    /// <summary>Fires when the switch value changes.</summary>
    public Event<NativeWebChange<bool>> CheckedChange => Event<NativeWebChange<bool>>("checkedchange");
}
