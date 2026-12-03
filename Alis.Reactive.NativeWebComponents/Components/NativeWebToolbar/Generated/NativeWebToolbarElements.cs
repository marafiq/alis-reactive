using System;
using System.Text.Json.Serialization;
using Alis.Reactive.Declarations;
using Alis.Reactive.Vendors;

namespace Alis.Reactive.NativeWebComponents.Components;

/// <summary>Give buttons, toggles, menus and fields one tab stop with arrow-key navigation.</summary>
public sealed partial class NativeWebToolbar : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>The controller's methods, undefined until the element connects. `focus()`: Moves focus to the item that holds the toolbar's tab stop: the one focused last, or the first.</summary>
    public ApiFocusObject Api => LiveObject<ApiFocusObject>(name: "api");

    /// <summary>The controller's methods, undefined until the element connects. `focus()`: Moves focus to the item that holds the toolbar's tab stop: the one focused last, or the first.</summary>
    public ReadOnly<ApiFocusObject> ApiReference => ReadOnly<ApiFocusObject>(name: "api");

    /// <summary>Focuses the toolbar from anywhere. Create one with `createToolbarController()`.</summary>
    public ControllerFocusObject Controller => LiveObject<ControllerFocusObject>(name: "controller");

    /// <summary>Focuses the toolbar from anywhere. Create one with `createToolbarController()`.</summary>
    public Property<ControllerFocusObject> ControllerReference => Property<ControllerFocusObject>(name: "controller");

    /// <summary>Logs every change to the console, with its reason and what caused it.</summary>
    public Property<bool> Debug => Property<bool>(name: "debug");

    /// <summary>Stops every item from being used. Items stay focusable with `aria-disabled`, so the toolbar keeps its tab stop and stays discoverable.</summary>
    public Property<bool> Disabled => Property<bool>(name: "disabled");

    /// <summary>Whether arrow keys wrap from the last item to the first.</summary>
    public Property<bool> Loop => Property<bool>(name: "loop");

    /// <summary>Which arrow keys move between items: left and right, or up and down.</summary>
    public Property<OrientationChoice?> Orientation => Property<OrientationChoice?>(name: "orientation");

    /// <summary>The { focus: () =&gt; void; } object.</summary>
    public sealed class ApiFocusObject : JsObject
    {
        /// <summary>Moves focus to the item that holds the toolbar's tab stop: the one focused last, or the first.</summary>
        public void Focus() => Method(name: "focus");
    }

    /// <summary>The AlisCatalogType186 object.</summary>
    public sealed class ControllerFocusObject : JsObject
    {
        /// <summary>Accesses focus.</summary>
        public void Focus() => Method(name: "focus");
    }

    /// <summary>The values UI SDK accepts for Orientation.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<OrientationChoice>))]
    public enum OrientationChoice
    {
        /// <summary>horizontal</summary>
        [JsonStringEnumMemberName("horizontal")]
        Horizontal,

        /// <summary>vertical</summary>
        [JsonStringEnumMemberName("vertical")]
        Vertical,
    }
}

/// <summary>Builds the server-rendered ui-toolbar element.</summary>
public sealed partial class NativeWebToolbarMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-toolbar");

    internal NativeWebToolbarMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebToolbarMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebToolbarMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebToolbarMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>Which arrow keys move between items: left and right, or up and down.</summary>
    public NativeWebToolbarMarkup Orientation(NativeWebToolbarOrientationOption value)
    {
        Markup.Set("orientation", value switch
        {
            NativeWebToolbarOrientationOption.Horizontal => "horizontal",
            NativeWebToolbarOrientationOption.Vertical => "vertical",
            _ => throw new ArgumentOutOfRangeException(nameof(value))
        });
        return this;
    }

    /// <summary>Whether arrow keys wrap from the last item to the first.</summary>
    public NativeWebToolbarMarkup Loop(bool value)
    {
        Markup.Boolean("loop", value);
        return this;
    }

    /// <summary>Stops every item from being used. Items stay focusable with `aria-disabled`, so the toolbar keeps its tab stop and stays discoverable.</summary>
    public NativeWebToolbarMarkup Disabled(bool value)
    {
        Markup.Presence("disabled", value);
        return this;
    }

    /// <summary>Logs every change to the console, with its reason and what caused it.</summary>
    public NativeWebToolbarMarkup Debug(bool value)
    {
        Markup.Boolean("debug", value);
        return this;
    }

    /// <summary>Appends a ui-toolbar-button in the documented composition.</summary>
    public NativeWebToolbarMarkup Button(Action<NativeWebToolbarButtonMarkup> configure)
    {
        var part = new NativeWebToolbarButtonMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }

    /// <summary>Appends a ui-toolbar-group in the documented composition.</summary>
    public NativeWebToolbarMarkup Group(Action<NativeWebToolbarGroupMarkup> configure)
    {
        var part = new NativeWebToolbarGroupMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }

    /// <summary>Appends a ui-toolbar-input in the documented composition.</summary>
    public NativeWebToolbarMarkup Input(Action<NativeWebToolbarInputMarkup> configure)
    {
        var part = new NativeWebToolbarInputMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }

    /// <summary>Appends a ui-toolbar-link in the documented composition.</summary>
    public NativeWebToolbarMarkup Link(Action<NativeWebToolbarLinkMarkup> configure)
    {
        var part = new NativeWebToolbarLinkMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }

    /// <summary>Appends a ui-toolbar-separator in the documented composition.</summary>
    public NativeWebToolbarMarkup Separator(Action<NativeWebToolbarSeparatorMarkup> configure)
    {
        var part = new NativeWebToolbarSeparatorMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }
}

/// <summary>Values for orientation.</summary>
public enum NativeWebToolbarOrientationOption
{
    /// <summary>horizontal</summary>
    Horizontal,
    /// <summary>vertical</summary>
    Vertical
}

/// <summary>Part of `&lt;ui-toolbar&gt;`.</summary>
public sealed partial class NativeWebToolbarButton : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>Stops the item from being used. It stays focusable with `aria-disabled`, so arrow keys still reach it and a tooltip can say why.</summary>
    public Property<bool> Disabled => Property<bool>(name: "disabled");

    /// <summary>Whether a disabled item stays reachable with arrow keys. Turn it off to skip it, natively disabled.</summary>
    public Property<bool> FocusableWhenDisabled => Property<bool>(name: "focusableWhenDisabled");
}

/// <summary>Builds the server-rendered ui-toolbar-button element.</summary>
public sealed partial class NativeWebToolbarButtonMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-toolbar-button");

    internal NativeWebToolbarButtonMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebToolbarButtonMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebToolbarButtonMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebToolbarButtonMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>Stops the item from being used. It stays focusable with `aria-disabled`, so arrow keys still reach it and a tooltip can say why.</summary>
    public NativeWebToolbarButtonMarkup Disabled(bool value)
    {
        Markup.Presence("disabled", value);
        return this;
    }

    /// <summary>Whether a disabled item stays reachable with arrow keys. Turn it off to skip it, natively disabled.</summary>
    public NativeWebToolbarButtonMarkup FocusableWhenDisabled(bool value)
    {
        Markup.Boolean("focusable-when-disabled", value);
        return this;
    }

    /// <summary>The id of the &lt;ui-toolbar&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebToolbarButtonMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }
}

/// <summary>Part of `&lt;ui-toolbar&gt;`.</summary>
public sealed partial class NativeWebToolbarGroup : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>Disables every item in the group. They stay focusable with `aria-disabled`.</summary>
    public Property<bool> Disabled => Property<bool>(name: "disabled");
}

/// <summary>Builds the server-rendered ui-toolbar-group element.</summary>
public sealed partial class NativeWebToolbarGroupMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-toolbar-group");

    internal NativeWebToolbarGroupMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebToolbarGroupMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebToolbarGroupMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebToolbarGroupMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>Disables every item in the group. They stay focusable with `aria-disabled`.</summary>
    public NativeWebToolbarGroupMarkup Disabled(bool value)
    {
        Markup.Presence("disabled", value);
        return this;
    }

    /// <summary>The id of the &lt;ui-toolbar&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebToolbarGroupMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebToolbarGroupMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }

    /// <summary>Appends a ui-toolbar-button in the documented composition.</summary>
    public NativeWebToolbarGroupMarkup Button(Action<NativeWebToolbarButtonMarkup> configure)
    {
        var part = new NativeWebToolbarButtonMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }
}

/// <summary>Part of `&lt;ui-toolbar&gt;`.</summary>
public sealed partial class NativeWebToolbarInput : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>Stops the item from being used. It stays focusable with `aria-disabled`, so arrow keys still reach it and a tooltip can say why.</summary>
    public Property<bool> Disabled => Property<bool>(name: "disabled");

    /// <summary>Whether a disabled item stays reachable with arrow keys. Turn it off to skip it, natively disabled.</summary>
    public Property<bool> FocusableWhenDisabled => Property<bool>(name: "focusableWhenDisabled");
}

/// <summary>Builds the server-rendered ui-toolbar-input element.</summary>
public sealed partial class NativeWebToolbarInputMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-toolbar-input");

    internal NativeWebToolbarInputMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebToolbarInputMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebToolbarInputMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebToolbarInputMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>Stops the item from being used. It stays focusable with `aria-disabled`, so arrow keys still reach it and a tooltip can say why.</summary>
    public NativeWebToolbarInputMarkup Disabled(bool value)
    {
        Markup.Presence("disabled", value);
        return this;
    }

    /// <summary>Whether a disabled item stays reachable with arrow keys. Turn it off to skip it, natively disabled.</summary>
    public NativeWebToolbarInputMarkup FocusableWhenDisabled(bool value)
    {
        Markup.Boolean("focusable-when-disabled", value);
        return this;
    }

    /// <summary>The id of the &lt;ui-toolbar&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebToolbarInputMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }
}

/// <summary>Part of `&lt;ui-toolbar&gt;`.</summary>
public sealed partial class NativeWebToolbarLink : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-toolbar-link element.</summary>
public sealed partial class NativeWebToolbarLinkMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-toolbar-link");

    internal NativeWebToolbarLinkMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebToolbarLinkMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebToolbarLinkMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebToolbarLinkMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-toolbar&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebToolbarLinkMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }
}

/// <summary>Part of `&lt;ui-toolbar&gt;`.</summary>
public sealed partial class NativeWebToolbarSeparator : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-toolbar-separator element.</summary>
public sealed partial class NativeWebToolbarSeparatorMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-toolbar-separator");

    internal NativeWebToolbarSeparatorMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebToolbarSeparatorMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebToolbarSeparatorMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebToolbarSeparatorMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-toolbar&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebToolbarSeparatorMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebToolbarSeparatorMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }
}
