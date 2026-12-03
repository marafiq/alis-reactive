using System;
using Alis.Reactive.Declarations;
using Alis.Reactive.Vendors;

namespace Alis.Reactive.NativeWebComponents.Components;

/// <summary>Name any control with a label, and let a press on the label reach it.</summary>
public sealed partial class NativeWebLabel : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>Logs every change to the console, with its reason and what caused it.</summary>
    public Property<bool> Debug => Property<bool>(name: "debug");
}

/// <summary>Builds the server-rendered ui-label element.</summary>
public sealed partial class NativeWebLabelMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-label");

    internal NativeWebLabelMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebLabelMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebLabelMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebLabelMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>Logs every change to the console, with its reason and what caused it.</summary>
    public NativeWebLabelMarkup Debug(bool value)
    {
        Markup.Boolean("debug", value);
        return this;
    }
}
