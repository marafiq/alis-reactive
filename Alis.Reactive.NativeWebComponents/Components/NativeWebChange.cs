using Alis.Reactive.Declarations;

namespace Alis.Reactive.NativeWebComponents.Components;

/// <summary>The change event carrying a component's new value.</summary>
public sealed class NativeWebChange<TValue> : JsObject
{
    /// <summary>Gets the change details supplied by the component.</summary>
    public NativeWebChangeDetail<TValue> Detail => LiveObject<NativeWebChangeDetail<TValue>>();
}

/// <summary>The committed value of a change.</summary>
public sealed class NativeWebChangeDetail<TValue> : JsObject
{
    /// <summary>Gets the new value.</summary>
    public ReadOnly<TValue> Value => ReadOnly<TValue>();
}
