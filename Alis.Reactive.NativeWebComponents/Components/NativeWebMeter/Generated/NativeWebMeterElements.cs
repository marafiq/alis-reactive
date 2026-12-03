using System;
using Alis.Reactive.Declarations;
using Alis.Reactive.Vendors;

namespace Alis.Reactive.NativeWebComponents.Components;

/// <summary>Show a measurement within a known range, such as storage used or an account quota.</summary>
public sealed partial class NativeWebMeter : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>Logs every change to the console, with its reason and what caused it.</summary>
    public Property<bool> Debug => Property<bool>(name: "debug");

    /// <summary>How the value reads, for screen readers and the Value part: `Intl.NumberFormat` options, or a function of the value. A percent style shows where the value sits between `min` and `max`; any other style shows the value itself, like `{ style: "unit", unit: "gigabyte" }`.</summary>
    public NumberFormatOptionsObject FormatNumberFormatOptionsObject => LiveObject<NumberFormatOptionsObject>(name: "format", optional: true, nullable: true);

    /// <summary>How the value reads, for screen readers and the Value part: `Intl.NumberFormat` options, or a function of the value. A percent style shows where the value sits between `min` and `max`; any other style shows the value itself, like `{ style: "unit", unit: "gigabyte" }`.</summary>
    public Property<NumberFormatOptionsObject?> FormatNumberFormatOptionsObjectReference => Property<NumberFormatOptionsObject?>(name: "format", optional: true);

    /// <summary>How the value reads, for screen readers and the Value part: `Intl.NumberFormat` options, or a function of the value. A percent style shows where the value sits between `min` and `max`; any other style shows the value itself, like `{ style: "unit", unit: "gigabyte" }`.</summary>
    public Callback<FormatCallbackArguments, string> FormatCallback => Callback<FormatCallbackArguments, string>(name: "format", optional: true);

    /// <summary>The text screen readers announce for the value, when the formatted value says too little, like "3 of 12 files". It receives the value, null while a progress bar is indeterminate, and details: the `formatted` value, its `percent`, `min` and `max`.</summary>
    public Callback<GetValueLabelArguments, string> GetValueLabel => Callback<GetValueLabelArguments, string>(name: "getValueLabel", optional: true);

    /// <summary>The locale the value is formatted in. Defaults to the page's `lang`, or the browser's language without one, once the page is interactive. Server markup uses English until then, so it never disagrees with the client.</summary>
    public Property<string?> Locale => Property<string?>(name: "locale");

    /// <summary>The highest value.</summary>
    public Property<double?> Max => Property<double?>(name: "max");

    /// <summary>The lowest value.</summary>
    public Property<double?> Min => Property<double?>(name: "min");

    /// <summary>The reading, between `min` and `max`. Outside them, the fill, the percentage and `aria-valuenow` are clamped, while the state keeps the value as given. A meter always has a value, since there's no busy state.</summary>
    public Property<double?> Value => Property<double?>(name: "value");

    /// <summary>The NumberFormatOptions object.</summary>
    public sealed class NumberFormatOptionsObject : JsObject
    {

    }

    /// <summary>Arguments passed to format.</summary>
    public sealed class FormatCallbackArguments : JsObject
    {
        /// <summary>value</summary>
        public ReadOnly<double> Value => Argument<double>(0);
    }

    /// <summary>The GaugeLabelDetails&lt;number&gt; object.</summary>
    public sealed class GaugeLabelDetailsObject : JsObject
    {
        /// <summary>The value as `format` and `locale` show it. Empty while there is no value.</summary>
        public Property<string> Formatted => Property<string>(name: "formatted");

        /// <summary>Where the value sits between `min` and `max`, from 0 to 100. Null while there is no value.</summary>
        public Property<double> Percent => Property<double>(name: "percent");

        /// <summary>The lowest value.</summary>
        public Property<double> Min => Property<double>(name: "min");

        /// <summary>The highest value.</summary>
        public Property<double> Max => Property<double>(name: "max");
    }

    /// <summary>Arguments passed to getValueLabel.</summary>
    public sealed class GetValueLabelArguments : JsObject
    {
        /// <summary>value</summary>
        public ReadOnly<double> Value => Argument<double>(0);

        /// <summary>details</summary>
        public ReadOnly<GaugeLabelDetailsObject> Details => Argument<GaugeLabelDetailsObject>(1);
    }
}

/// <summary>Builds the server-rendered ui-meter element.</summary>
public sealed partial class NativeWebMeterMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-meter");

    internal NativeWebMeterMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebMeterMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebMeterMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebMeterMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The lowest value.</summary>
    public NativeWebMeterMarkup Min(double value)
    {
        Markup.Number("min", value);
        return this;
    }

    /// <summary>The highest value.</summary>
    public NativeWebMeterMarkup Max(double value)
    {
        Markup.Number("max", value);
        return this;
    }

    /// <summary>The locale the value is formatted in. Defaults to the page's `lang`, or the browser's language without one, once the page is interactive. Server markup uses English until then, so it never disagrees with the client.</summary>
    public NativeWebMeterMarkup Locale(string value)
    {
        Markup.Set("locale", value);
        return this;
    }

    /// <summary>The reading, between `min` and `max`. Outside them, the fill, the percentage and `aria-valuenow` are clamped, while the state keeps the value as given. A meter always has a value, since there's no busy state.</summary>
    public NativeWebMeterMarkup Value(double value)
    {
        Markup.Number("value", value);
        return this;
    }

    /// <summary>Logs every change to the console, with its reason and what caused it.</summary>
    public NativeWebMeterMarkup Debug(bool value)
    {
        Markup.Boolean("debug", value);
        return this;
    }

    /// <summary>Appends a ui-meter-label in the documented composition.</summary>
    public NativeWebMeterMarkup Label(Action<NativeWebMeterLabelMarkup> configure)
    {
        var part = new NativeWebMeterLabelMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }

    /// <summary>Appends a ui-meter-track in the documented composition.</summary>
    public NativeWebMeterMarkup Track(Action<NativeWebMeterTrackMarkup> configure)
    {
        var part = new NativeWebMeterTrackMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }

    /// <summary>Appends a ui-meter-value in the documented composition.</summary>
    public NativeWebMeterMarkup Value(Action<NativeWebMeterValueMarkup> configure)
    {
        var part = new NativeWebMeterValueMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }
}

/// <summary>Part of `&lt;ui-meter&gt;`.</summary>
public sealed partial class NativeWebMeterIndicator : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-meter-indicator element.</summary>
public sealed partial class NativeWebMeterIndicatorMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-meter-indicator");

    internal NativeWebMeterIndicatorMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebMeterIndicatorMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebMeterIndicatorMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebMeterIndicatorMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-meter&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebMeterIndicatorMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebMeterIndicatorMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }
}

/// <summary>Part of `&lt;ui-meter&gt;`.</summary>
public sealed partial class NativeWebMeterLabel : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-meter-label element.</summary>
public sealed partial class NativeWebMeterLabelMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-meter-label");

    internal NativeWebMeterLabelMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebMeterLabelMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebMeterLabelMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebMeterLabelMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-meter&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebMeterLabelMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebMeterLabelMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }
}

/// <summary>Part of `&lt;ui-meter&gt;`.</summary>
public sealed partial class NativeWebMeterTrack : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-meter-track element.</summary>
public sealed partial class NativeWebMeterTrackMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-meter-track");

    internal NativeWebMeterTrackMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebMeterTrackMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebMeterTrackMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebMeterTrackMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-meter&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebMeterTrackMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebMeterTrackMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }

    /// <summary>Appends a ui-meter-indicator in the documented composition.</summary>
    public NativeWebMeterTrackMarkup Indicator(Action<NativeWebMeterIndicatorMarkup> configure)
    {
        var part = new NativeWebMeterIndicatorMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }
}

/// <summary>Part of `&lt;ui-meter&gt;`.</summary>
public sealed partial class NativeWebMeterValue : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-meter-value element.</summary>
public sealed partial class NativeWebMeterValueMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-meter-value");

    internal NativeWebMeterValueMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebMeterValueMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebMeterValueMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebMeterValueMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-meter&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebMeterValueMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebMeterValueMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }
}
