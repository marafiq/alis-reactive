using System;
using Alis.Reactive.Declarations;
using Alis.Reactive.InputsAndIds;
using Alis.Reactive.RenderingAndDelivery;
using Alis.Reactive.Vendors;

namespace Alis.Reactive.NativeWebComponents.Components;

/// <summary>A UI SDK textarea bound to a text field.</summary>
public sealed partial class NativeWebTextArea : Component, IInputComponent
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
    /// <summary>Gets the text held by the control.</summary>
    public Property<string> Value => Property<string>();
    /// <summary>Fires when the text changes.</summary>
    public Event<NativeWebChange<string>> ValueChange => Event<NativeWebChange<string>>("valuechange");
    ComponentInput IInputComponent.Input => ComponentInput.Of(Value, committedBy: ValueChange);
}

/// <summary>Configures the rendered textarea.</summary>
public sealed class NativeWebTextAreaBuilder
{
    internal NativeWebTextAreaBuilder() { }
    internal string? Hint { get; private set; }
    internal bool Resizes { get; private set; }

    /// <summary>Adjusts the height to fit the entered text.</summary>
    public NativeWebTextAreaBuilder AutoResize(bool enabled = true)
    {
        Resizes = enabled;
        return this;
    }

    /// <summary>Shows the supplied hint when the control is empty.</summary>
    public NativeWebTextAreaBuilder Placeholder(string text)
    {
        Hint = text ?? throw new ArgumentNullException(nameof(text));
        return this;
    }
}

/// <summary>Renders a model-bound textarea.</summary>
public static class NativeWebTextAreaHtml
{
    /// <summary>Creates the field and associates its label with the focusable control.</summary>
    public static Rendered<NativeWebTextArea, TModel> NativeWebTextArea<TModel>(this InputField<TModel, string?> field,
        string label, Action<NativeWebTextAreaBuilder>? configure = null)
    {
        var builder = new NativeWebTextAreaBuilder();
        configure?.Invoke(builder);
        return TextMarkup.Field<NativeWebTextArea, TModel>(field, "ui-textarea", label, builder.Hint, true, builder.Resizes ? " auto-resize" : "");
    }
}
