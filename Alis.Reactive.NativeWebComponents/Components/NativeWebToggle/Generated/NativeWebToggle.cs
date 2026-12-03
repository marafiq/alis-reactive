using Alis.Reactive.Declarations;
using Alis.Reactive.Vendors;

namespace Alis.Reactive.NativeWebComponents.Components;

/// <summary>The UI SDK toggle control.</summary>
public sealed partial class NativeWebToggle : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
    /// <summary>Gets the current Pressed value.</summary>
    public Property<bool> Pressed => Property<bool>();
    /// <summary>Fires when the toggle value changes.</summary>
    public Event<NativeWebChange<bool>> PressedChange => Event<NativeWebChange<bool>>("pressedchange");
}
