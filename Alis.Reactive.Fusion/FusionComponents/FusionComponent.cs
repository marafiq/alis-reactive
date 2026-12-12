using Alis.Reactive.Vendors;

namespace Alis.Reactive.Fusion.FusionComponents;

/// <summary>
/// A Syncfusion EJ2 component: the object EJ2 creates on the element its render helper rendered is the object a view
/// reads, writes and listens to.
/// </summary>
/// <remarks>
/// A listener is set through the event's property, as EJ2's own helpers set a handler: EJ2's setter adds it to the
/// component's observer, so it hears the events EJ2 raises only while that property holds a handler as well, and it
/// receives the event's arguments object, which each event declares.
/// </remarks>
public abstract class FusionComponent : Component
{
    /// <summary>Gets the vendor of every Fusion component: EJ2's object on the element, listened to as EJ2 listens.</summary>
    public static ComponentVendor FusionVendor { get; } = ComponentVendor.DefineCallbackProperties("fusion", objectPath: "ej2_instances.0");

    /// <summary>Gets the vendor of the component, <see cref="FusionVendor"/>.</summary>
    public sealed override ComponentVendor Vendor => FusionVendor;
}
