using System;
using System.Text.Json.Serialization;
using Alis.Reactive.Declarations;
using Alis.Reactive.ValuesAndSources;
using Alis.Reactive.Vendors;

namespace Alis.Reactive.NativeWebComponents.Components;

/// <summary>Enter text, add a clear button, and connect the value to your form or state.</summary>
public sealed partial class NativeWebInput
{
    /// <summary>The controller's methods, undefined until the element connects. `getValue()`: The current value. `setValue()`: Sets the value as if the user typed it, so `input` fires. Returns false when the change was canceled or nothing changed. `clear()`: Empties the field, as if the user deleted the text, so `input` fires. Returns false when the change was canceled or nothing changed. `focus()`: Moves focus to the field.</summary>
    public ApiObject Api => LiveObject<ApiObject>(name: "api");

    /// <summary>The controller's methods, undefined until the element connects. `getValue()`: The current value. `setValue()`: Sets the value as if the user typed it, so `input` fires. Returns false when the change was canceled or nothing changed. `clear()`: Empties the field, as if the user deleted the text, so `input` fires. Returns false when the change was canceled or nothing changed. `focus()`: Moves focus to the field.</summary>
    public ReadOnly<ApiObject> ApiReference => ReadOnly<ApiObject>(name: "api");

    /// <summary>Reads and writes the field from anywhere. Create one with `createInputController()`.</summary>
    public ControllerObject Controller => LiveObject<ControllerObject>(name: "controller");

    /// <summary>Reads and writes the field from anywhere. Create one with `createInputController()`.</summary>
    public Property<ControllerObject> ControllerReference => Property<ControllerObject>(name: "controller");

    /// <summary>Logs every change to the console, with its reason and what caused it.</summary>
    public Property<bool> Debug => Property<bool>(name: "debug");

    /// <summary>The value it starts with. A form reset returns here.</summary>
    public Property<string?> DefaultValue => Property<string?>(name: "defaultValue");

    /// <summary>Called when the user changes the value: typing (`"input-change"`), a Clear part (`"clear-press"`), a form reset (`"reset"`) or a controller (`"imperative"`). `event.preventDefault()` keeps the value as it was.</summary>
    public Event<ValueChangeEventArgs> ValueChangeEvent => Event<ValueChangeEventArgs>("valuechange");

    /// <summary>The values UI SDK accepts for ApiSetValueOptionsReason.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<ApiSetValueOptionsReasonChoice>))]
    public enum ApiSetValueOptionsReasonChoice
    {
        /// <summary>clear-press</summary>
        [JsonStringEnumMemberName("clear-press")]
        ClearPress,

        /// <summary>imperative</summary>
        [JsonStringEnumMemberName("imperative")]
        Imperative,

        /// <summary>input-change</summary>
        [JsonStringEnumMemberName("input-change")]
        InputChange,

        /// <summary>reset</summary>
        [JsonStringEnumMemberName("reset")]
        Reset,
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

    /// <summary>The ChangeOptions&lt;InputValueChangeReason&gt; object.</summary>
    public sealed class ChangeOptionsObject : JsObject
    {
        /// <summary>The reason passed to the change callback.</summary>
        public Property<ApiSetValueOptionsReasonChoice?> Reason => Property<ApiSetValueOptionsReasonChoice?>(name: "reason", optional: true);

        /// <summary>The event behind the change, if any, passed to the change callback.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event", optional: true, nullable: true);

        /// <summary>The event behind the change, if any, passed to the change callback.</summary>
        public Property<EventObject?> EventValueReference => Property<EventObject?>(name: "event", optional: true);
    }

    /// <summary>The { getValue: () =&gt; string; setValue: (value: string, options?: ChangeOptions&lt;InputValueChangeReason&gt; | undefined) =&gt; boolean; clear: (options?: ChangeOptions&lt;...&gt; | undefined) =&gt; boolean; focus: () =&gt; void; } object.</summary>
    public sealed class ApiObject : JsObject
    {
        /// <summary>The current value.</summary>
        public MethodResult<string> GetValue() => Method<string>(name: "getValue");

        /// <summary>Sets the value as if the user typed it, so `input` fires.</summary>
        public MethodResult<bool> SetValue(Arg<string> @value) => Method<bool>([@value], name: "setValue");

        /// <summary>Sets the value as if the user typed it, so `input` fires.</summary>
        public MethodResult<bool> SetValue(Arg<string> @value, TypedSource<ChangeOptionsObject> @options) => Method<bool>([@value, (Arg<ChangeOptionsObject>)@options], name: "setValue");

        /// <summary>Empties the field, as if the user deleted the text, so `input` fires.</summary>
        public MethodResult<bool> Clear() => Method<bool>(name: "clear");

        /// <summary>Empties the field, as if the user deleted the text, so `input` fires.</summary>
        public MethodResult<bool> Clear(TypedSource<ChangeOptionsObject> @options) => Method<bool>([(Arg<ChangeOptionsObject>)@options], name: "clear");

        /// <summary>Moves focus to the field.</summary>
        public void Focus() => Method(name: "focus");
    }

    /// <summary>The AlisCatalogType106 object.</summary>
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

    /// <summary>The Event | MouseEvent | KeyboardEvent object.</summary>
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

        /// <summary>The **`MouseEvent.button`** read-only property indicates which button was pressed or released on the mouse to trigger the event.</summary>
        public ReadOnly<double> Button => ReadOnly<double>(name: "button", optional: true);

        /// <summary>The **`clientX`** read-only property of the MouseEvent interface provides the horizontal coordinate within the application's viewport at which the event occurred (as opposed to the coordinate within the page).</summary>
        public ReadOnly<double> ClientX => ReadOnly<double>(name: "clientX", optional: true);

        /// <summary>The **`clientY`** read-only property of the MouseEvent interface provides the vertical coordinate within the application's viewport at which the event occurred (as opposed to the coordinate within the page).</summary>
        public ReadOnly<double> ClientY => ReadOnly<double>(name: "clientY", optional: true);

        /// <summary>The **`MouseEvent.x`** property is an alias for the MouseEvent.clientX property.</summary>
        public ReadOnly<double> X => ReadOnly<double>(name: "x", optional: true);

        /// <summary>The **`MouseEvent.y`** property is an alias for the MouseEvent.clientY property.</summary>
        public ReadOnly<double> Y => ReadOnly<double>(name: "y", optional: true);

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

    /// <summary>The UiChangeDetail&lt;string, { reason: "imperative"; event?: undefined; source: ChangeSource; cancel: () =&gt; void; readonly canceled: boolean; } | { reason: "input-change"; event?: Event | undefined; source: ChangeSource; cancel: () =&gt; void; readonly canceled: boolean; } | { ...; } | { ...; }&gt; object.</summary>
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

    /// <summary>The UiChangeEvent&lt;string, InputValueChangeReason&gt; object.</summary>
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
}

/// <summary>Builds the server-rendered ui-input element.</summary>
public sealed partial class NativeWebInputMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-input");

    internal NativeWebInputMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebInputMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebInputMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebInputMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The value, for a controlled field.</summary>
    public NativeWebInputMarkup Value(string value)
    {
        Markup.Set("value", value);
        return this;
    }

    /// <summary>The value it starts with. A form reset returns here.</summary>
    public NativeWebInputMarkup DefaultValue(string value)
    {
        Markup.Set("default-value", value);
        return this;
    }

    /// <summary>Logs every change to the console, with its reason and what caused it.</summary>
    public NativeWebInputMarkup Debug(bool value)
    {
        Markup.Boolean("debug", value);
        return this;
    }
}

/// <summary>Part of `&lt;ui-input-group&gt;`.</summary>
public sealed partial class NativeWebInputClear : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-input-clear element.</summary>
public sealed partial class NativeWebInputClearMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-input-clear");

    internal NativeWebInputClearMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebInputClearMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebInputClearMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebInputClearMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-input-group&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebInputClearMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }
}

/// <summary>&lt;ui-input-group&gt; holds a field with icons, text and buttons around it. Presses on its text and icons focus the field. &lt;ui-input-clear&gt; wraps a button that empties the field, shown while there's text to clear.</summary>
public sealed partial class NativeWebInputGroup : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>Logs every change to the console, with its reason and what caused it.</summary>
    public Property<bool> Debug => Property<bool>(name: "debug");
}

/// <summary>Builds the server-rendered ui-input-group element.</summary>
public sealed partial class NativeWebInputGroupMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-input-group");

    internal NativeWebInputGroupMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebInputGroupMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebInputGroupMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebInputGroupMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>Logs every change to the console, with its reason and what caused it.</summary>
    public NativeWebInputGroupMarkup Debug(bool value)
    {
        Markup.Boolean("debug", value);
        return this;
    }

    /// <summary>Appends a ui-input in the documented composition.</summary>
    public NativeWebInputGroupMarkup Input(Action<NativeWebInputMarkup> configure)
    {
        var part = new NativeWebInputMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }

    /// <summary>Appends a ui-input-clear in the documented composition.</summary>
    public NativeWebInputGroupMarkup Clear(Action<NativeWebInputClearMarkup> configure)
    {
        var part = new NativeWebInputClearMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }
}
