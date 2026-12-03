using System;
using Alis.Reactive.Declarations;
using Alis.Reactive.Vendors;

namespace Alis.Reactive.NativeWebComponents.Components;

/// <summary>Show a task’s progress, or an indeterminate state while its progress is unknown.</summary>
public sealed partial class NativeWebProgress : Component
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

    /// <summary>How far the task has come, between `min` and `max`. Null means it's under way but how far is unknown, and the bar is indeterminate.</summary>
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

    /// <summary>The GaugeLabelDetails&lt;number | null&gt; object.</summary>
    public sealed class GaugeLabelDetailsObject : JsObject
    {
        /// <summary>The value as `format` and `locale` show it. Empty while there is no value.</summary>
        public Property<string> Formatted => Property<string>(name: "formatted");

        /// <summary>Where the value sits between `min` and `max`, from 0 to 100. Null while there is no value.</summary>
        public Property<double?> Percent => Property<double?>(name: "percent");

        /// <summary>The lowest value.</summary>
        public Property<double> Min => Property<double>(name: "min");

        /// <summary>The highest value.</summary>
        public Property<double> Max => Property<double>(name: "max");
    }

    /// <summary>Arguments passed to getValueLabel.</summary>
    public sealed class GetValueLabelArguments : JsObject
    {
        /// <summary>value</summary>
        public ReadOnly<double?> Value => Argument<double?>(0);

        /// <summary>details</summary>
        public ReadOnly<GaugeLabelDetailsObject> Details => Argument<GaugeLabelDetailsObject>(1);
    }
}

/// <summary>Builds the server-rendered ui-progress element.</summary>
public sealed partial class NativeWebProgressMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-progress");

    internal NativeWebProgressMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebProgressMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebProgressMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebProgressMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The lowest value.</summary>
    public NativeWebProgressMarkup Min(double value)
    {
        Markup.Number("min", value);
        return this;
    }

    /// <summary>The highest value.</summary>
    public NativeWebProgressMarkup Max(double value)
    {
        Markup.Number("max", value);
        return this;
    }

    /// <summary>The locale the value is formatted in. Defaults to the page's `lang`, or the browser's language without one, once the page is interactive. Server markup uses English until then, so it never disagrees with the client.</summary>
    public NativeWebProgressMarkup Locale(string value)
    {
        Markup.Set("locale", value);
        return this;
    }

    /// <summary>How far the task has come, between `min` and `max`. Null means it's under way but how far is unknown, and the bar is indeterminate.</summary>
    public NativeWebProgressMarkup Value(double value)
    {
        Markup.Number("value", value);
        return this;
    }

    /// <summary>Logs every change to the console, with its reason and what caused it.</summary>
    public NativeWebProgressMarkup Debug(bool value)
    {
        Markup.Boolean("debug", value);
        return this;
    }

    /// <summary>Appends a ui-progress-label in the documented composition.</summary>
    public NativeWebProgressMarkup Label(Action<NativeWebProgressLabelMarkup> configure)
    {
        var part = new NativeWebProgressLabelMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }

    /// <summary>Appends a ui-progress-track in the documented composition.</summary>
    public NativeWebProgressMarkup Track(Action<NativeWebProgressTrackMarkup> configure)
    {
        var part = new NativeWebProgressTrackMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }

    /// <summary>Appends a ui-progress-value in the documented composition.</summary>
    public NativeWebProgressMarkup Value(Action<NativeWebProgressValueMarkup> configure)
    {
        var part = new NativeWebProgressValueMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }
}

/// <summary>Part of `&lt;ui-progress&gt;`.</summary>
public sealed partial class NativeWebProgressIndicator : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-progress-indicator element.</summary>
public sealed partial class NativeWebProgressIndicatorMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-progress-indicator");

    internal NativeWebProgressIndicatorMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebProgressIndicatorMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebProgressIndicatorMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebProgressIndicatorMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-progress&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebProgressIndicatorMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebProgressIndicatorMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }
}

/// <summary>Part of `&lt;ui-progress&gt;`.</summary>
public sealed partial class NativeWebProgressLabel : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-progress-label element.</summary>
public sealed partial class NativeWebProgressLabelMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-progress-label");

    internal NativeWebProgressLabelMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebProgressLabelMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebProgressLabelMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebProgressLabelMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-progress&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebProgressLabelMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebProgressLabelMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }
}

/// <summary>Part of `&lt;ui-progress&gt;`.</summary>
public sealed partial class NativeWebProgressTrack : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-progress-track element.</summary>
public sealed partial class NativeWebProgressTrackMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-progress-track");

    internal NativeWebProgressTrackMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebProgressTrackMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebProgressTrackMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebProgressTrackMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-progress&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebProgressTrackMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebProgressTrackMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }

    /// <summary>Appends a ui-progress-indicator in the documented composition.</summary>
    public NativeWebProgressTrackMarkup Indicator(Action<NativeWebProgressIndicatorMarkup> configure)
    {
        var part = new NativeWebProgressIndicatorMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }
}

/// <summary>Part of `&lt;ui-progress&gt;`.</summary>
public sealed partial class NativeWebProgressValue : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-progress-value element.</summary>
public sealed partial class NativeWebProgressValueMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-progress-value");

    internal NativeWebProgressValueMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebProgressValueMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebProgressValueMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebProgressValueMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-progress&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebProgressValueMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebProgressValueMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }
}
