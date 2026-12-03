using System;
using Alis.Reactive.Declarations;
using Alis.Reactive.InputsAndIds;
using Alis.Reactive.RenderingAndDelivery;
using Alis.Reactive.Vendors;

namespace Alis.Reactive.NativeWebComponents.Components;

/// <summary>A UI SDK input bound to a text field.</summary>
public sealed partial class NativeWebInput : Component, IInputComponent
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
    /// <summary>Gets the text held by the control.</summary>
    public Property<string> Value => Property<string>();
    /// <summary>Fires when the text changes.</summary>
    public Event<NativeWebChange<string>> ValueChange => Event<NativeWebChange<string>>("valuechange");
    ComponentInput IInputComponent.Input => ComponentInput.Of(Value, committedBy: ValueChange);
}

/// <summary>Configures the rendered input.</summary>
public sealed class NativeWebInputBuilder
{
    internal NativeWebInputBuilder() { }
    internal string? Hint { get; private set; }

    /// <summary>Shows the supplied hint when the control is empty.</summary>
    public NativeWebInputBuilder Placeholder(string text)
    {
        Hint = text ?? throw new ArgumentNullException(nameof(text));
        return this;
    }
}

/// <summary>Renders a model-bound input.</summary>
public static class NativeWebInputHtml
{
    /// <summary>Creates the field and associates its label with the focusable control.</summary>
    public static Rendered<NativeWebInput, TModel> NativeWebInput<TModel>(this InputField<TModel, string?> field,
        string label, Action<NativeWebInputBuilder>? configure = null)
    {
        var builder = new NativeWebInputBuilder();
        configure?.Invoke(builder);
        return TextMarkup.Field<NativeWebInput, TModel>(field, "ui-input", label, builder.Hint, false, "");
    }
}
