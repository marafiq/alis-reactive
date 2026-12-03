using System;
using System.Text.Json.Serialization;
using Alis.Reactive.Declarations;
using Alis.Reactive.Vendors;

namespace Alis.Reactive.NativeWebComponents.Components;

/// <summary>Connect a form control to its label, description, and validation errors.</summary>
public sealed partial class NativeWebField : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>Logs every change to the console, with its reason and what caused it.</summary>
    public Property<bool> Debug => Property<bool>(name: "debug");

    /// <summary>Disables the control, and marks every part.</summary>
    public Property<bool> Disabled => Property<bool>(name: "disabled");

    /// <summary>`true` shows the field invalid, `false` shows no errors whatever the browser thinks, and `undefined` hands it back to the browser's own validation. It reflects the `invalid` attribute: `""`, `"false"` or none.</summary>
    public Property<bool?> Invalid => Property<bool?>(name: "invalid");

    /// <summary>The name the control submits under, when the control doesn't set its own.</summary>
    public Property<string?> Name => Property<string?>(name: "name");
}

/// <summary>Builds the server-rendered ui-field element.</summary>
public sealed partial class NativeWebFieldMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-field");

    internal NativeWebFieldMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebFieldMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebFieldMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebFieldMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The name the control submits under, when the control doesn't set its own.</summary>
    public NativeWebFieldMarkup Name(string value)
    {
        Markup.Set("name", value);
        return this;
    }

    /// <summary>Disables the control, and marks every part.</summary>
    public NativeWebFieldMarkup Disabled(bool value)
    {
        Markup.Presence("disabled", value);
        return this;
    }

    /// <summary>Whether the field shows as invalid, when your code decides, like a form library or an error from the server. `true` shows its errors now, `false` shows none whatever the browser thinks. Leave it out to show the browser's own validation once a submit finds the field invalid.</summary>
    public NativeWebFieldMarkup Invalid(bool value)
    {
        Markup.Boolean("invalid", value);
        return this;
    }

    /// <summary>Logs every change to the console, with its reason and what caused it.</summary>
    public NativeWebFieldMarkup Debug(bool value)
    {
        Markup.Boolean("debug", value);
        return this;
    }

    /// <summary>Appends a ui-field-description in the documented composition.</summary>
    public NativeWebFieldMarkup Description(Action<NativeWebFieldDescriptionMarkup> configure)
    {
        var part = new NativeWebFieldDescriptionMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }

    /// <summary>Appends a ui-field-error in the documented composition.</summary>
    public NativeWebFieldMarkup Error(Action<NativeWebFieldErrorMarkup> configure)
    {
        var part = new NativeWebFieldErrorMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }

    /// <summary>Appends a ui-field-label in the documented composition.</summary>
    public NativeWebFieldMarkup Label(Action<NativeWebFieldLabelMarkup> configure)
    {
        var part = new NativeWebFieldLabelMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }
}

/// <summary>Describes the nearest field, or the whole field set when no field is closer.</summary>
public sealed partial class NativeWebFieldDescription : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-field-description element.</summary>
public sealed partial class NativeWebFieldDescriptionMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-field-description");

    internal NativeWebFieldDescriptionMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebFieldDescriptionMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebFieldDescriptionMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebFieldDescriptionMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-field&gt; or &lt;ui-field-set&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebFieldDescriptionMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebFieldDescriptionMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }
}

/// <summary>Part of `&lt;ui-field&gt;`.</summary>
public sealed partial class NativeWebFieldError : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>When this error shows. `true` shows it always and `false` never. A validity flag, like `"valueMissing"`, shows it only for that problem of the browser's own validation. Without it, any problem shows it.</summary>
    public Property<NativeWebChoice<MatchChoice, bool>?> Match => Property<NativeWebChoice<MatchChoice, bool>?>(name: "match");

    /// <summary>The values UI SDK accepts for Match.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<MatchChoice>))]
    public enum MatchChoice
    {
        /// <summary>badInput</summary>
        [JsonStringEnumMemberName("badInput")]
        BadInput,

        /// <summary>customError</summary>
        [JsonStringEnumMemberName("customError")]
        CustomError,

        /// <summary>patternMismatch</summary>
        [JsonStringEnumMemberName("patternMismatch")]
        PatternMismatch,

        /// <summary>rangeOverflow</summary>
        [JsonStringEnumMemberName("rangeOverflow")]
        RangeOverflow,

        /// <summary>rangeUnderflow</summary>
        [JsonStringEnumMemberName("rangeUnderflow")]
        RangeUnderflow,

        /// <summary>stepMismatch</summary>
        [JsonStringEnumMemberName("stepMismatch")]
        StepMismatch,

        /// <summary>tooLong</summary>
        [JsonStringEnumMemberName("tooLong")]
        TooLong,

        /// <summary>tooShort</summary>
        [JsonStringEnumMemberName("tooShort")]
        TooShort,

        /// <summary>typeMismatch</summary>
        [JsonStringEnumMemberName("typeMismatch")]
        TypeMismatch,

        /// <summary>valueMissing</summary>
        [JsonStringEnumMemberName("valueMissing")]
        ValueMissing,
    }
}

/// <summary>Builds the server-rendered ui-field-error element.</summary>
public sealed partial class NativeWebFieldErrorMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-field-error");

    internal NativeWebFieldErrorMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebFieldErrorMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebFieldErrorMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebFieldErrorMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>When this error shows. `true` shows it always and `false` never. A validity flag, like `"valueMissing"`, shows it only for that problem of the browser's own validation. Without it, any problem shows it.</summary>
    public NativeWebFieldErrorMarkup Match(bool value)
    {
        Markup.Boolean("match", value);
        return this;
    }

    /// <summary>When this error shows. `true` shows it always and `false` never. A validity flag, like `"valueMissing"`, shows it only for that problem of the browser's own validation. Without it, any problem shows it.</summary>
    public NativeWebFieldErrorMarkup Match(NativeWebFieldErrorMatchOption value)
    {
        Markup.Set("match", value switch
        {
            NativeWebFieldErrorMatchOption.ValueMissing => "valueMissing",
            NativeWebFieldErrorMatchOption.RangeUnderflow => "rangeUnderflow",
            NativeWebFieldErrorMatchOption.RangeOverflow => "rangeOverflow",
            NativeWebFieldErrorMatchOption.BadInput => "badInput",
            NativeWebFieldErrorMatchOption.CustomError => "customError",
            NativeWebFieldErrorMatchOption.TypeMismatch => "typeMismatch",
            NativeWebFieldErrorMatchOption.PatternMismatch => "patternMismatch",
            NativeWebFieldErrorMatchOption.TooLong => "tooLong",
            NativeWebFieldErrorMatchOption.TooShort => "tooShort",
            NativeWebFieldErrorMatchOption.StepMismatch => "stepMismatch",
            _ => throw new ArgumentOutOfRangeException(nameof(value))
        });
        return this;
    }

    /// <summary>The id of the &lt;ui-field&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebFieldErrorMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebFieldErrorMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }
}

/// <summary>Values for match.</summary>
public enum NativeWebFieldErrorMatchOption
{
    /// <summary>valueMissing</summary>
    ValueMissing,
    /// <summary>rangeUnderflow</summary>
    RangeUnderflow,
    /// <summary>rangeOverflow</summary>
    RangeOverflow,
    /// <summary>badInput</summary>
    BadInput,
    /// <summary>customError</summary>
    CustomError,
    /// <summary>typeMismatch</summary>
    TypeMismatch,
    /// <summary>patternMismatch</summary>
    PatternMismatch,
    /// <summary>tooLong</summary>
    TooLong,
    /// <summary>tooShort</summary>
    TooShort,
    /// <summary>stepMismatch</summary>
    StepMismatch
}

/// <summary>&lt;ui-field&gt; ties the control inside it to its label and messages. The control can be any form control: a native input, or &lt;ui-checkbox&gt; and the others.</summary>
public sealed partial class NativeWebFieldGroup : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>Logs every change to the console, with its reason and what caused it.</summary>
    public Property<bool> Debug => Property<bool>(name: "debug");
}

/// <summary>Builds the server-rendered ui-field-group element.</summary>
public sealed partial class NativeWebFieldGroupMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-field-group");

    internal NativeWebFieldGroupMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebFieldGroupMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebFieldGroupMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebFieldGroupMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>Logs every change to the console, with its reason and what caused it.</summary>
    public NativeWebFieldGroupMarkup Debug(bool value)
    {
        Markup.Boolean("debug", value);
        return this;
    }
}

/// <summary>Outside any field, a label is plain. With as-child on a native &lt;label&gt;, it labels the control inside it, like a card around a whole field.</summary>
public sealed partial class NativeWebFieldLabel : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-field-label element.</summary>
public sealed partial class NativeWebFieldLabelMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-field-label");

    internal NativeWebFieldLabelMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebFieldLabelMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebFieldLabelMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebFieldLabelMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-field&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebFieldLabelMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebFieldLabelMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }
}

/// <summary>Part of `&lt;ui-field-set&gt;`.</summary>
public sealed partial class NativeWebFieldLegend : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-field-legend element.</summary>
public sealed partial class NativeWebFieldLegendMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-field-legend");

    internal NativeWebFieldLegendMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebFieldLegendMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebFieldLegendMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebFieldLegendMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-field-set&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebFieldLegendMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebFieldLegendMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }
}

/// <summary>Wraps a native &lt;fieldset&gt; and its &lt;legend&gt;, so `disabled` disables every control inside it the way the browser does.</summary>
public sealed partial class NativeWebFieldSet : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>Logs every change to the console, with its reason and what caused it.</summary>
    public Property<bool> Debug => Property<bool>(name: "debug");

    /// <summary>Disables every control inside it, except those in its legend, and leaves them out of the form.</summary>
    public Property<bool> Disabled => Property<bool>(name: "disabled");
}

/// <summary>Builds the server-rendered ui-field-set element.</summary>
public sealed partial class NativeWebFieldSetMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-field-set");

    internal NativeWebFieldSetMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebFieldSetMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebFieldSetMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebFieldSetMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>Disables every control inside it, except those in its legend, and leaves them out of the form.</summary>
    public NativeWebFieldSetMarkup Disabled(bool value)
    {
        Markup.Presence("disabled", value);
        return this;
    }

    /// <summary>Logs every change to the console, with its reason and what caused it.</summary>
    public NativeWebFieldSetMarkup Debug(bool value)
    {
        Markup.Boolean("debug", value);
        return this;
    }
}
