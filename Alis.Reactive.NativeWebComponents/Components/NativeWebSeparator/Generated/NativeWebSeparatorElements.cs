using System;
using System.Text.Json.Serialization;
using Alis.Reactive.Declarations;
using Alis.Reactive.Vendors;

namespace Alis.Reactive.NativeWebComponents.Components;

/// <summary>Divide groups of content with a horizontal or vertical line.</summary>
public sealed partial class NativeWebSeparator : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>Logs every change to the console, with its reason and what caused it.</summary>
    public Property<bool> Debug => Property<bool>(name: "debug");

    /// <summary>Hides the separator from assistive technology with `role="none"`, for a line that's only visual. Leave it off when the separator divides content a screen reader should hear as separate, like groups of menu items.</summary>
    public Property<bool> Decorative => Property<bool>(name: "decorative");

    /// <summary>Which way the line runs. A vertical separator divides items in a row.</summary>
    public Property<OrientationChoice?> Orientation => Property<OrientationChoice?>(name: "orientation", optional: true);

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

/// <summary>Builds the server-rendered ui-separator element.</summary>
public sealed partial class NativeWebSeparatorMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-separator");

    internal NativeWebSeparatorMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebSeparatorMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebSeparatorMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebSeparatorMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>Which way the line runs. A vertical separator divides items in a row.</summary>
    public NativeWebSeparatorMarkup Orientation(NativeWebSeparatorOrientationOption value)
    {
        Markup.Set("orientation", value switch
        {
            NativeWebSeparatorOrientationOption.Horizontal => "horizontal",
            NativeWebSeparatorOrientationOption.Vertical => "vertical",
            _ => throw new ArgumentOutOfRangeException(nameof(value))
        });
        return this;
    }

    /// <summary>Hides the separator from assistive technology with `role="none"`, for a line that's only visual. Leave it off when the separator divides content a screen reader should hear as separate, like groups of menu items.</summary>
    public NativeWebSeparatorMarkup Decorative(bool value)
    {
        Markup.Boolean("decorative", value);
        return this;
    }

    /// <summary>Logs every change to the console, with its reason and what caused it.</summary>
    public NativeWebSeparatorMarkup Debug(bool value)
    {
        Markup.Boolean("debug", value);
        return this;
    }
}

/// <summary>Values for orientation.</summary>
public enum NativeWebSeparatorOrientationOption
{
    /// <summary>horizontal</summary>
    Horizontal,
    /// <summary>vertical</summary>
    Vertical
}
