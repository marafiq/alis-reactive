using System;
using System.Text.Json.Serialization;
using Alis.Reactive.Declarations;
using Alis.Reactive.ValuesAndSources;
using Alis.Reactive.Vendors;

namespace Alis.Reactive.NativeWebComponents.Components;

/// <summary>Enter a one-time code with support for pasting, autofill, and native form validation.</summary>
public sealed partial class NativeWebOtpInput : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>The controller's methods, undefined until the element connects. `getValue()`: The code. `setValue()`: Sets the code, as typing it would. Characters that don't fit the pattern are dropped. Returns false when the change was canceled or nothing changed. `clear()`: Empties the code. Returns false when the change was canceled or nothing changed. `focus()`: Moves focus to the input.</summary>
    public ApiObject Api => LiveObject<ApiObject>(name: "api");

    /// <summary>The controller's methods, undefined until the element connects. `getValue()`: The code. `setValue()`: Sets the code, as typing it would. Characters that don't fit the pattern are dropped. Returns false when the change was canceled or nothing changed. `clear()`: Empties the code. Returns false when the change was canceled or nothing changed. `focus()`: Moves focus to the input.</summary>
    public ReadOnly<ApiObject> ApiReference => ReadOnly<ApiObject>(name: "api");

    /// <summary>The input's `autocomplete`. `"one-time-code"` lets phones offer a code from a message, and password managers fill it.</summary>
    public Property<string?> AutoComplete => Property<string?>(name: "autoComplete");

    /// <summary>Reads and writes the code from anywhere. Create one with `createOTPInputController()`.</summary>
    public ControllerObject Controller => LiveObject<ControllerObject>(name: "controller");

    /// <summary>Reads and writes the code from anywhere. Create one with `createOTPInputController()`.</summary>
    public Property<ControllerObject> ControllerReference => Property<ControllerObject>(name: "controller");

    /// <summary>Logs every change to the console, with its reason and what caused it.</summary>
    public Property<bool> Debug => Property<bool>(name: "debug");

    /// <summary>The code it starts with, when uncontrolled. A form reset returns here.</summary>
    public Property<string?> DefaultValue => Property<string?>(name: "defaultValue");

    /// <summary>Disables it like a native input: it can't be focused, and isn't submitted.</summary>
    public Property<bool> Disabled => Property<bool>(name: "disabled");

    /// <summary>The id of a form to belong to, when it isn't inside that form.</summary>
    public Property<string?> Form => Property<string?>(name: "form");

    /// <summary>The keyboard touch screens show.</summary>
    public Property<string> InputMode => Property<string>(name: "inputMode");

    /// <summary>How many characters the code has, one slot each.</summary>
    public Property<double?> MaxLength => Property<double?>(name: "maxLength");

    /// <summary>The name it submits the code under.</summary>
    public Property<string?> Name => Property<string?>(name: "name");

    /// <summary>Which characters it accepts: `"digits"`, `"letters"`, `"alphanumeric"`, or a regular expression each character must match, like `/[A-F0-9]/i`. Anything else typed, pasted or dropped is ignored.</summary>
    public Property<PatternChoice> PatternAsChoice => Property<PatternChoice>(name: "pattern");

    /// <summary>Which characters it accepts: `"digits"`, `"letters"`, `"alphanumeric"`, or a regular expression each character must match, like `/[A-F0-9]/i`. Anything else typed, pasted or dropped is ignored.</summary>
    public RegExpObject PatternRegExpObject => LiveObject<RegExpObject>(name: "pattern");

    /// <summary>Which characters it accepts: `"digits"`, `"letters"`, `"alphanumeric"`, or a regular expression each character must match, like `/[A-F0-9]/i`. Anything else typed, pasted or dropped is ignored.</summary>
    public Property<RegExpObject> PatternRegExpObjectReference => Property<RegExpObject>(name: "pattern");

    /// <summary>Makes it read-only: focusable and submitted, but the code can't change.</summary>
    public Property<bool> ReadOnlyValue => Property<bool>(name: "readOnly");

    /// <summary>Requires a code before the form submits. A partial code is too short either way.</summary>
    public Property<bool> Required => Property<bool>(name: "required");

    /// <summary>Where the invisible input keeps its text and caret. It decides where the browser puts its own popups, like the paste menu on phones. `"start"` and `"end"` follow the reading direction.</summary>
    public Property<TextAlignChoice?> TextAlign => Property<TextAlignChoice?>(name: "textAlign");

    /// <summary>The code, for a controlled input.</summary>
    public Property<string> Value => Property<string>(name: "value");

    /// <summary>Runs when the code changes: typing or deleting (`"input-change"`), a paste (`"paste"`), the browser's undo and redo, a form reset, or a controller. Autofill and codes from the keyboard's suggestions are `"input-change"`. `event.preventDefault()` keeps the code as it was.</summary>
    public Event<ValueChangeEventArgs> ValueChange => Event<ValueChangeEventArgs>("valuechange");

    /// <summary>Runs when a change fills every slot, with the whole code, like to verify it. A controller filling it counts, so does a code that changes while full.</summary>
    public Event<ValueCommitEventArgs> ValueCommit => Event<ValueCommitEventArgs>("valuecommit");

    /// <summary>The values UI SDK accepts for ApiSetValueOptionsReason.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<ApiSetValueOptionsReasonChoice>))]
    public enum ApiSetValueOptionsReasonChoice
    {
        /// <summary>imperative</summary>
        [JsonStringEnumMemberName("imperative")]
        Imperative,

        /// <summary>input-change</summary>
        [JsonStringEnumMemberName("input-change")]
        InputChange,

        /// <summary>paste</summary>
        [JsonStringEnumMemberName("paste")]
        Paste,

        /// <summary>redo</summary>
        [JsonStringEnumMemberName("redo")]
        Redo,

        /// <summary>reset</summary>
        [JsonStringEnumMemberName("reset")]
        Reset,

        /// <summary>restore</summary>
        [JsonStringEnumMemberName("restore")]
        Restore,

        /// <summary>undo</summary>
        [JsonStringEnumMemberName("undo")]
        Undo,
    }

    /// <summary>The Event object.</summary>
    public sealed class EventObject : JsObject
    {
        /// <summary>The **`defaultPrevented`** read-only property of the Event interface returns a boolean value indicating whether or not the call to Event.preventDefault() canceled the event.</summary>
        public ReadOnly<bool> DefaultPrevented => ReadOnly<bool>(name: "defaultPrevented");

        /// <summary>The **`type`** read-only property of the Event interface returns a string containing the event's type. It is set when the event is constructed and is the name commonly used to refer to the specific event, such as click, load, or error.</summary>
        public ReadOnly<string> Type => ReadOnly<string>(name: "type");

        /// <summary>The **`preventDefault()`** method of the Event interface tells the user agent that the event is being explicitly handled, so its default action, such as page scrolling, link navigation, or pasting text, should not be taken.</summary>
        public void PreventDefault() => Method(name: "preventDefault");

        /// <summary>The **`stopPropagation()`** method of the Event interface prevents further propagation of the current event in the capturing and bubbling phases. It does not, however, prevent any default behaviors from occurring; for instance, clicks on links are still processed. If you want to stop those behaviors, see the preventDefault() method. It also does not prevent propagation to other event-handlers of the current element. If you want to stop those, see stopImmediatePropagation().</summary>
        public void StopPropagation() => Method(name: "stopPropagation");
    }

    /// <summary>The OTPInputChangeOptions object.</summary>
    public sealed class OTPInputChangeOptionsObject : JsObject
    {
        /// <summary>The reason passed to the change callback.</summary>
        public Property<ApiSetValueOptionsReasonChoice?> Reason => Property<ApiSetValueOptionsReasonChoice?>(name: "reason", optional: true);

        /// <summary>The event behind the change, if any, passed to the change callback.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event", optional: true, nullable: true);

        /// <summary>The event behind the change, if any, passed to the change callback.</summary>
        public Property<EventObject?> EventValueReference => Property<EventObject?>(name: "event", optional: true);
    }

    /// <summary>The { getValue: () =&gt; string; setValue: (value: string, options?: OTPInputChangeOptions | undefined) =&gt; boolean; clear: (options?: OTPInputChangeOptions | undefined) =&gt; boolean; focus: () =&gt; void; } object.</summary>
    public sealed class ApiObject : JsObject
    {
        /// <summary>The code.</summary>
        public MethodResult<string> GetValue() => Method<string>(name: "getValue");

        /// <summary>Sets the code, as typing it would. Characters that don't fit the pattern are dropped.</summary>
        public MethodResult<bool> SetValue(Arg<string> @value) => Method<bool>([@value], name: "setValue");

        /// <summary>Sets the code, as typing it would. Characters that don't fit the pattern are dropped.</summary>
        public MethodResult<bool> SetValue(Arg<string> @value, TypedSource<OTPInputChangeOptionsObject> @options) => Method<bool>([@value, (Arg<OTPInputChangeOptionsObject>)@options], name: "setValue");

        /// <summary>Empties the code. Returns false when the change was canceled or nothing changed.</summary>
        public MethodResult<bool> Clear() => Method<bool>(name: "clear");

        /// <summary>Empties the code. Returns false when the change was canceled or nothing changed.</summary>
        public MethodResult<bool> Clear(TypedSource<OTPInputChangeOptionsObject> @options) => Method<bool>([(Arg<OTPInputChangeOptionsObject>)@options], name: "clear");

        /// <summary>Moves focus to the input.</summary>
        public void Focus() => Method(name: "focus");
    }

    /// <summary>The AlisCatalogType125 object.</summary>
    public sealed class ControllerObject : JsObject
    {
        /// <summary>Accesses getValue.</summary>
        public MethodResult<string> GetValue() => Method<string>(name: "getValue");

        /// <summary>Accesses setValue.</summary>
        public MethodResult<bool> SetValue(Arg<string> @value) => Method<bool>([@value], name: "setValue");

        /// <summary>Accesses setValue.</summary>
        public MethodResult<bool> SetValue<TOptions>(Arg<string> @value, Arg<TOptions> @options) => Method<bool>([@value, @options], name: "setValue");

        /// <summary>Accesses clear.</summary>
        public MethodResult<bool> Clear() => Method<bool>(name: "clear");

        /// <summary>Accesses clear.</summary>
        public MethodResult<bool> Clear<TOptions>(Arg<TOptions> @options) => Method<bool>([@options], name: "clear");

        /// <summary>Accesses focus.</summary>
        public void Focus() => Method(name: "focus");
    }

    /// <summary>The values UI SDK accepts for Pattern.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<PatternChoice>))]
    public enum PatternChoice
    {
        /// <summary>alphanumeric</summary>
        [JsonStringEnumMemberName("alphanumeric")]
        Alphanumeric,

        /// <summary>digits</summary>
        [JsonStringEnumMemberName("digits")]
        Digits,

        /// <summary>letters</summary>
        [JsonStringEnumMemberName("letters")]
        Letters,
    }

    /// <summary>The RegExp object.</summary>
    public sealed class RegExpObject : JsObject
    {

    }

    /// <summary>The values UI SDK accepts for TextAlign.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<TextAlignChoice>))]
    public enum TextAlignChoice
    {
        /// <summary>center</summary>
        [JsonStringEnumMemberName("center")]
        Center,

        /// <summary>end</summary>
        [JsonStringEnumMemberName("end")]
        End,

        /// <summary>start</summary>
        [JsonStringEnumMemberName("start")]
        Start,
    }

    /// <summary>The Event | InputEvent | ClipboardEvent | KeyboardEvent object.</summary>
    public sealed class ValuechangeEventDetailEventObject : JsObject
    {
        /// <summary>The **`defaultPrevented`** read-only property of the Event interface returns a boolean value indicating whether or not the call to Event.preventDefault() canceled the event.</summary>
        public ReadOnly<bool> DefaultPrevented => ReadOnly<bool>(name: "defaultPrevented");

        /// <summary>The **`type`** read-only property of the Event interface returns a string containing the event's type. It is set when the event is constructed and is the name commonly used to refer to the specific event, such as click, load, or error.</summary>
        public ReadOnly<string> Type => ReadOnly<string>(name: "type");

        /// <summary>The **`preventDefault()`** method of the Event interface tells the user agent that the event is being explicitly handled, so its default action, such as page scrolling, link navigation, or pasting text, should not be taken.</summary>
        public void PreventDefault() => Method(name: "preventDefault");

        /// <summary>The **`stopPropagation()`** method of the Event interface prevents further propagation of the current event in the capturing and bubbling phases. It does not, however, prevent any default behaviors from occurring; for instance, clicks on links are still processed. If you want to stop those behaviors, see the preventDefault() method. It also does not prevent propagation to other event-handlers of the current element. If you want to stop those, see stopImmediatePropagation().</summary>
        public void StopPropagation() => Method(name: "stopPropagation");

        /// <summary>The **`UIEvent.detail`** read-only property, when non-zero, provides the current (or next, depending on the event) click count.</summary>
        public ReadOnly<double> Detail => ReadOnly<double>(name: "detail", optional: true);

        /// <summary>The KeyboardEvent interface's **`key`** read-only property returns the value of the key pressed by the user, taking into consideration the state of modifier keys such as Shift as well as the keyboard locale and layout.</summary>
        public ReadOnly<string> Key => ReadOnly<string>(name: "key", optional: true);
    }

    /// <summary>The values UI SDK accepts for ValuechangeEventDetailSource.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<ValuechangeEventDetailSourceChoice>))]
    public enum ValuechangeEventDetailSourceChoice
    {
        /// <summary>agent</summary>
        [JsonStringEnumMemberName("agent")]
        Agent,

        /// <summary>keyboard</summary>
        [JsonStringEnumMemberName("keyboard")]
        Keyboard,

        /// <summary>mouse</summary>
        [JsonStringEnumMemberName("mouse")]
        Mouse,

        /// <summary>pen</summary>
        [JsonStringEnumMemberName("pen")]
        Pen,

        /// <summary>programmatic</summary>
        [JsonStringEnumMemberName("programmatic")]
        Programmatic,

        /// <summary>touch</summary>
        [JsonStringEnumMemberName("touch")]
        Touch,

        /// <summary>virtual</summary>
        [JsonStringEnumMemberName("virtual")]
        Virtual,
    }

    /// <summary>The UiChangeDetail&lt;string, { reason: "imperative"; event?: undefined; source: ChangeSource; cancel: () =&gt; void; readonly canceled: boolean; } | { reason: "input-change"; event?: Event | undefined; source: ChangeSource; cancel: () =&gt; void; readonly canceled: boolean; } | ... 4 more ... | { ...; }&gt; object.</summary>
    public sealed class ValueChangeDetail : JsObject
    {
        /// <summary>Why it changed, like `"escape-key"`.</summary>
        public Property<ApiSetValueOptionsReasonChoice> Reason => Property<ApiSetValueOptionsReasonChoice>(name: "reason");

        /// <summary>The DOM event behind it, typed by `reason`. Undefined for controllers and cascades.</summary>
        public ValuechangeEventDetailEventObject EventValue => LiveObject<ValuechangeEventDetailEventObject>(name: "event", optional: true, nullable: true);

        /// <summary>The DOM event behind it, typed by `reason`. Undefined for controllers and cascades.</summary>
        public Property<ValuechangeEventDetailEventObject?> EventValueReference => Property<ValuechangeEventDetailEventObject?>(name: "event", optional: true);

        /// <summary>How the user caused it: `"mouse"`, `"touch"`, `"pen"`, `"keyboard"`, `"virtual"` (a click with no pointer or key behind it, which may be assistive technology), `"agent"` (an AI agent's call through `@ui-sdk/core/agent`) or `"programmatic"`. For analytics and focus choices, never for behavior.</summary>
        public Property<ValuechangeEventDetailSourceChoice> Source => Property<ValuechangeEventDetailSourceChoice>(name: "source");

        /// <summary>Accesses value.</summary>
        public Property<string> Value => Property<string>(name: "value");
    }

    /// <summary>The values UI SDK accepts for ValuechangeEventDetailValueReason.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<ValuechangeEventDetailValueReasonChoice>))]
    public enum ValuechangeEventDetailValueReasonChoice
    {
        /// <summary>imperative</summary>
        [JsonStringEnumMemberName("imperative")]
        Imperative,
    }

    /// <summary>The UiChangeEvent&lt;string, OTPInputValueChangeReason&gt; object.</summary>
    public sealed class ValueChangeEventArgs : JsObject
    {
        /// <summary>The read-only **`detail`** property of the CustomEvent interface returns any data passed when initializing the event.</summary>
        public ValueChangeDetail Detail => LiveObject<ValueChangeDetail>(name: "detail");

        /// <summary>The read-only **`detail`** property of the CustomEvent interface returns any data passed when initializing the event.</summary>
        public ReadOnly<ValueChangeDetail> DetailReference => ReadOnly<ValueChangeDetail>(name: "detail");

        /// <summary>The **`defaultPrevented`** read-only property of the Event interface returns a boolean value indicating whether or not the call to Event.preventDefault() canceled the event.</summary>
        public ReadOnly<bool> DefaultPrevented => ReadOnly<bool>(name: "defaultPrevented");

        /// <summary>The **`type`** read-only property of the Event interface returns a string containing the event's type. It is set when the event is constructed and is the name commonly used to refer to the specific event, such as click, load, or error.</summary>
        public ReadOnly<string> Type => ReadOnly<string>(name: "type");

        /// <summary>The **`preventDefault()`** method of the Event interface tells the user agent that the event is being explicitly handled, so its default action, such as page scrolling, link navigation, or pasting text, should not be taken.</summary>
        public void PreventDefault() => Method(name: "preventDefault");

        /// <summary>The **`stopPropagation()`** method of the Event interface prevents further propagation of the current event in the capturing and bubbling phases. It does not, however, prevent any default behaviors from occurring; for instance, clicks on links are still processed. If you want to stop those behaviors, see the preventDefault() method. It also does not prevent propagation to other event-handlers of the current element. If you want to stop those, see stopImmediatePropagation().</summary>
        public void StopPropagation() => Method(name: "stopPropagation");
    }

    /// <summary>The UiChangeDetail&lt;string, CommitDetails&lt;OTPInputValueChangeReason&gt;&gt; object.</summary>
    public sealed class ValueCommitDetail : JsObject
    {
        /// <summary>What changed the value, like `"drag"` or `"step-key"`.</summary>
        public Property<ApiSetValueOptionsReasonChoice> Reason => Property<ApiSetValueOptionsReasonChoice>(name: "reason");

        /// <summary>The DOM event that ended the interaction, or the one behind the last change when the end was another kind, like a blur after a wheel. Undefined for controllers.</summary>
        public ValuechangeEventDetailEventObject EventValue => LiveObject<ValuechangeEventDetailEventObject>(name: "event", optional: true, nullable: true);

        /// <summary>The DOM event that ended the interaction, or the one behind the last change when the end was another kind, like a blur after a wheel. Undefined for controllers.</summary>
        public Property<ValuechangeEventDetailEventObject?> EventValueReference => Property<ValuechangeEventDetailEventObject?>(name: "event", optional: true);

        /// <summary>How the user caused it, like `"mouse"` or `"keyboard"`.</summary>
        public Property<ValuechangeEventDetailSourceChoice> Source => Property<ValuechangeEventDetailSourceChoice>(name: "source");

        /// <summary>Accesses value.</summary>
        public Property<string> Value => Property<string>(name: "value");
    }

    /// <summary>The UiDetailedChangeEvent&lt;string, CommitDetails&lt;OTPInputValueChangeReason&gt;&gt; object.</summary>
    public sealed class ValueCommitEventArgs : JsObject
    {
        /// <summary>The read-only **`detail`** property of the CustomEvent interface returns any data passed when initializing the event.</summary>
        public ValueCommitDetail Detail => LiveObject<ValueCommitDetail>(name: "detail");

        /// <summary>The read-only **`detail`** property of the CustomEvent interface returns any data passed when initializing the event.</summary>
        public ReadOnly<ValueCommitDetail> DetailReference => ReadOnly<ValueCommitDetail>(name: "detail");

        /// <summary>The **`defaultPrevented`** read-only property of the Event interface returns a boolean value indicating whether or not the call to Event.preventDefault() canceled the event.</summary>
        public ReadOnly<bool> DefaultPrevented => ReadOnly<bool>(name: "defaultPrevented");

        /// <summary>The **`type`** read-only property of the Event interface returns a string containing the event's type. It is set when the event is constructed and is the name commonly used to refer to the specific event, such as click, load, or error.</summary>
        public ReadOnly<string> Type => ReadOnly<string>(name: "type");

        /// <summary>The **`preventDefault()`** method of the Event interface tells the user agent that the event is being explicitly handled, so its default action, such as page scrolling, link navigation, or pasting text, should not be taken.</summary>
        public void PreventDefault() => Method(name: "preventDefault");

        /// <summary>The **`stopPropagation()`** method of the Event interface prevents further propagation of the current event in the capturing and bubbling phases. It does not, however, prevent any default behaviors from occurring; for instance, clicks on links are still processed. If you want to stop those behaviors, see the preventDefault() method. It also does not prevent propagation to other event-handlers of the current element. If you want to stop those, see stopImmediatePropagation().</summary>
        public void StopPropagation() => Method(name: "stopPropagation");
    }
}

/// <summary>Builds the server-rendered ui-otp-input element.</summary>
public sealed partial class NativeWebOtpInputMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-otp-input");

    internal NativeWebOtpInputMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebOtpInputMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebOtpInputMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebOtpInputMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The code, for a controlled input.</summary>
    public NativeWebOtpInputMarkup Value(string value)
    {
        Markup.Set("value", value);
        return this;
    }

    /// <summary>The code it starts with, when uncontrolled. A form reset returns here.</summary>
    public NativeWebOtpInputMarkup DefaultValue(string value)
    {
        Markup.Set("default-value", value);
        return this;
    }

    /// <summary>How many characters the code has, one slot each.</summary>
    public NativeWebOtpInputMarkup MaxLength(double value)
    {
        Markup.Number("max-length", value);
        return this;
    }

    /// <summary>Which characters it accepts: `"digits"`, `"letters"`, `"alphanumeric"`, or a regular expression each character must match, like `/[A-F0-9]/i`. Anything else typed, pasted or dropped is ignored.</summary>
    public NativeWebOtpInputMarkup Pattern(NativeWebOtpInputPatternOption value)
    {
        Markup.Set("pattern", value switch
        {
            NativeWebOtpInputPatternOption.Digits => "digits",
            NativeWebOtpInputPatternOption.Letters => "letters",
            NativeWebOtpInputPatternOption.Alphanumeric => "alphanumeric",
            _ => throw new ArgumentOutOfRangeException(nameof(value))
        });
        return this;
    }

    /// <summary>The keyboard touch screens show.</summary>
    public NativeWebOtpInputMarkup InputMode(NativeWebOtpInputInputModeOption value)
    {
        Markup.Set("input-mode", value switch
        {
            NativeWebOtpInputInputModeOption.None => "none",
            NativeWebOtpInputInputModeOption.Text => "text",
            NativeWebOtpInputInputModeOption.Tel => "tel",
            NativeWebOtpInputInputModeOption.Numeric => "numeric",
            NativeWebOtpInputInputModeOption.Decimal => "decimal",
            _ => throw new ArgumentOutOfRangeException(nameof(value))
        });
        return this;
    }

    /// <summary>Where the invisible input keeps its text and caret. It decides where the browser puts its own popups, like the paste menu on phones. `"start"` and `"end"` follow the reading direction.</summary>
    public NativeWebOtpInputMarkup TextAlign(NativeWebOtpInputTextAlignOption value)
    {
        Markup.Set("text-align", value switch
        {
            NativeWebOtpInputTextAlignOption.Center => "center",
            NativeWebOtpInputTextAlignOption.Start => "start",
            NativeWebOtpInputTextAlignOption.End => "end",
            _ => throw new ArgumentOutOfRangeException(nameof(value))
        });
        return this;
    }

    /// <summary>The input's `autocomplete`. `"one-time-code"` lets phones offer a code from a message, and password managers fill it.</summary>
    public NativeWebOtpInputMarkup AutoComplete(string value)
    {
        Markup.Set("auto-complete", value);
        return this;
    }

    /// <summary>Disables it like a native input: it can't be focused, and isn't submitted.</summary>
    public NativeWebOtpInputMarkup Disabled(bool value)
    {
        Markup.Presence("disabled", value);
        return this;
    }

    /// <summary>Makes it read-only: focusable and submitted, but the code can't change.</summary>
    public NativeWebOtpInputMarkup ReadOnly(bool value)
    {
        Markup.Boolean("read-only", value);
        return this;
    }

    /// <summary>Requires a code before the form submits. A partial code is too short either way.</summary>
    public NativeWebOtpInputMarkup Required(bool value)
    {
        Markup.Presence("required", value);
        return this;
    }

    /// <summary>The name it submits the code under.</summary>
    public NativeWebOtpInputMarkup Name(string value)
    {
        Markup.Set("name", value);
        return this;
    }

    /// <summary>The id of a form to belong to, when it isn't inside that form.</summary>
    public NativeWebOtpInputMarkup Form(string value)
    {
        Markup.Set("form", value);
        return this;
    }

    /// <summary>Logs every change to the console, with its reason and what caused it.</summary>
    public NativeWebOtpInputMarkup Debug(bool value)
    {
        Markup.Boolean("debug", value);
        return this;
    }

    /// <summary>Appends a ui-otp-input-group in the documented composition.</summary>
    public NativeWebOtpInputMarkup Group(Action<NativeWebOtpInputGroupMarkup> configure)
    {
        var part = new NativeWebOtpInputGroupMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }
}

/// <summary>Values for pattern.</summary>
public enum NativeWebOtpInputPatternOption
{
    /// <summary>digits</summary>
    Digits,
    /// <summary>letters</summary>
    Letters,
    /// <summary>alphanumeric</summary>
    Alphanumeric
}

/// <summary>Values for input-mode.</summary>
public enum NativeWebOtpInputInputModeOption
{
    /// <summary>none</summary>
    None,
    /// <summary>text</summary>
    Text,
    /// <summary>tel</summary>
    Tel,
    /// <summary>numeric</summary>
    Numeric,
    /// <summary>decimal</summary>
    Decimal
}

/// <summary>Values for text-align.</summary>
public enum NativeWebOtpInputTextAlignOption
{
    /// <summary>center</summary>
    Center,
    /// <summary>start</summary>
    Start,
    /// <summary>end</summary>
    End
}

/// <summary>Part of `&lt;ui-otp-input&gt;`.</summary>
public sealed partial class NativeWebOtpInputControl : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-otp-input-control element.</summary>
public sealed partial class NativeWebOtpInputControlMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-otp-input-control");

    internal NativeWebOtpInputControlMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebOtpInputControlMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebOtpInputControlMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebOtpInputControlMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-otp-input&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebOtpInputControlMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }
}

/// <summary>Part of `&lt;ui-otp-input&gt;`.</summary>
public sealed partial class NativeWebOtpInputGroup : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-otp-input-group element.</summary>
public sealed partial class NativeWebOtpInputGroupMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-otp-input-group");

    internal NativeWebOtpInputGroupMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebOtpInputGroupMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebOtpInputGroupMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebOtpInputGroupMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-otp-input&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebOtpInputGroupMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebOtpInputGroupMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }

    /// <summary>Appends a ui-otp-input-slot in the documented composition.</summary>
    public NativeWebOtpInputGroupMarkup Slot(Action<NativeWebOtpInputSlotMarkup> configure)
    {
        var part = new NativeWebOtpInputSlotMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }
}

/// <summary>Part of `&lt;ui-otp-input&gt;`.</summary>
public sealed partial class NativeWebOtpInputSeparator : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-otp-input-separator element.</summary>
public sealed partial class NativeWebOtpInputSeparatorMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-otp-input-separator");

    internal NativeWebOtpInputSeparatorMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebOtpInputSeparatorMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebOtpInputSeparatorMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebOtpInputSeparatorMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-otp-input&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebOtpInputSeparatorMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebOtpInputSeparatorMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }
}

/// <summary>Part of `&lt;ui-otp-input&gt;`.</summary>
public sealed partial class NativeWebOtpInputSlot : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>Which character of the code the slot shows, from 0.</summary>
    public Property<double?> Index => Property<double?>(name: "index");
}

/// <summary>Builds the server-rendered ui-otp-input-slot element.</summary>
public sealed partial class NativeWebOtpInputSlotMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-otp-input-slot");

    internal NativeWebOtpInputSlotMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebOtpInputSlotMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebOtpInputSlotMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebOtpInputSlotMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>Which character of the code the slot shows, from 0.</summary>
    public NativeWebOtpInputSlotMarkup Index(double value)
    {
        Markup.Number("index", value);
        return this;
    }

    /// <summary>The id of the &lt;ui-otp-input&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebOtpInputSlotMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebOtpInputSlotMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }
}
