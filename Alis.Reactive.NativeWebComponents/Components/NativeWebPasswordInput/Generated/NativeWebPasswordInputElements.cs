using System;
using System.Text.Json.Serialization;
using Alis.Reactive.Declarations;
using Alis.Reactive.ValuesAndSources;
using Alis.Reactive.Vendors;

namespace Alis.Reactive.NativeWebComponents.Components;

/// <summary>Enter a password, show or hide it, and use it in a native form.</summary>
public sealed partial class NativeWebPasswordInput : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>The controller's methods, undefined until the element connects. `getValue()`: The current value. `setValue()`: Sets the value as if the user typed it, so `input` fires. Returns false when the change was canceled or nothing changed. `clear()`: Empties the field, as if the user deleted the text, so `input` fires. Returns false when the change was canceled or nothing changed. `isVisible()`: Whether the password is shown. `setVisible()`: Shows or hides the password. Returns false when canceled. `toggleVisible()`: Shows the password if it's hidden, and hides it if it's shown. Returns false when canceled. `focus()`: Moves focus to the field.</summary>
    public ApiObject Api => LiveObject<ApiObject>(name: "api");

    /// <summary>The controller's methods, undefined until the element connects. `getValue()`: The current value. `setValue()`: Sets the value as if the user typed it, so `input` fires. Returns false when the change was canceled or nothing changed. `clear()`: Empties the field, as if the user deleted the text, so `input` fires. Returns false when the change was canceled or nothing changed. `isVisible()`: Whether the password is shown. `setVisible()`: Shows or hides the password. Returns false when canceled. `toggleVisible()`: Shows the password if it's hidden, and hides it if it's shown. Returns false when canceled. `focus()`: Moves focus to the field.</summary>
    public ReadOnly<ApiObject> ApiReference => ReadOnly<ApiObject>(name: "api");

    /// <summary>Reads, writes, shows and hides it from anywhere. Create one with `createPasswordInputController()`.</summary>
    public ApiObject Controller => LiveObject<ApiObject>(name: "controller", optional: true, nullable: true);

    /// <summary>Reads, writes, shows and hides it from anywhere. Create one with `createPasswordInputController()`.</summary>
    public Property<ApiObject?> ControllerReference => Property<ApiObject?>(name: "controller", optional: true);

    /// <summary>Logs every change to the console, with its reason and what caused it.</summary>
    public Property<bool> Debug => Property<bool>(name: "debug");

    /// <summary>The value it starts with. A form reset returns here.</summary>
    public Property<string?> DefaultValue => Property<string?>(name: "defaultValue");

    /// <summary>Whether the password is shown at first, when uncontrolled.</summary>
    public Property<bool> DefaultVisible => Property<bool>(name: "defaultVisible");

    /// <summary>Disables the field and the toggle. Inside a Field or a disabled `&lt;fieldset&gt;`, they follow it.</summary>
    public Property<bool> Disabled => Property<bool>(name: "disabled");

    /// <summary>The id of the form the field belongs to, when it isn't inside it.</summary>
    public Property<string?> Form => Property<string?>(name: "form");

    /// <summary>The name the password submits under. Inside a Field, the Field's name.</summary>
    public Property<string?> Name => Property<string?>(name: "name");

    /// <summary>Makes the field read-only. The toggle still shows and hides it.</summary>
    public Property<bool> ReadOnlyValue => Property<bool>(name: "readOnly");

    /// <summary>Whether a password is required to submit the form.</summary>
    public Property<bool> Required => Property<bool>(name: "required");

    /// <summary>The value, for a controlled field.</summary>
    public Property<string> Value => Property<string>(name: "value");

    /// <summary>Whether the password is shown. Pass it to control it.</summary>
    public Property<bool> Visible => Property<bool>(name: "visible");

    /// <summary>Called when the user changes the value: typing (`"input-change"`), a Clear part (`"clear-press"`), a form reset (`"reset"`) or a controller (`"imperative"`). `event.preventDefault()` keeps the value as it was.</summary>
    public Event<ValueChangeEventArgs> ValueChange => Event<ValueChangeEventArgs>("valuechange");

    /// <summary>Runs when the password wants to be shown or hidden: the toggle (`"toggle-press"`), submitting or resetting its form (`"form-submit"`, `"reset"`), the page being hidden (`"page-hide"`) or a controller (`"imperative"`). `event.preventDefault()` keeps it as it was; the field is a password field while the browser reads a submitted form either way.</summary>
    public Event<VisibleChangeEventArgs> VisibleChange => Event<VisibleChangeEventArgs>("visiblechange");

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

    /// <summary>The values UI SDK accepts for ApiSetVisibleOptionsReason.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<ApiSetVisibleOptionsReasonChoice>))]
    public enum ApiSetVisibleOptionsReasonChoice
    {
        /// <summary>form-submit</summary>
        [JsonStringEnumMemberName("form-submit")]
        FormSubmit,

        /// <summary>imperative</summary>
        [JsonStringEnumMemberName("imperative")]
        Imperative,

        /// <summary>page-hide</summary>
        [JsonStringEnumMemberName("page-hide")]
        PageHide,

        /// <summary>reset</summary>
        [JsonStringEnumMemberName("reset")]
        Reset,

        /// <summary>toggle-press</summary>
        [JsonStringEnumMemberName("toggle-press")]
        TogglePress,
    }

    /// <summary>The ChangeOptions&lt;PasswordInputVisibleChangeReason&gt; object.</summary>
    public sealed class ChangeOptionsObjectType : JsObject
    {
        /// <summary>The reason passed to the change callback.</summary>
        public Property<ApiSetVisibleOptionsReasonChoice?> Reason => Property<ApiSetVisibleOptionsReasonChoice?>(name: "reason", optional: true);

        /// <summary>The event behind the change, if any, passed to the change callback.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event", optional: true, nullable: true);

        /// <summary>The event behind the change, if any, passed to the change callback.</summary>
        public Property<EventObject?> EventValueReference => Property<EventObject?>(name: "event", optional: true);
    }

    /// <summary>The { getValue: () =&gt; string; setValue: (value: string, options?: ChangeOptions&lt;InputValueChangeReason&gt; | undefined) =&gt; boolean; clear: (options?: ChangeOptions&lt;...&gt; | undefined) =&gt; boolean; isVisible: () =&gt; boolean; setVisible: (visible: boolean, options?: ChangeOptions&lt;...&gt; | undefined) =&gt; boolean; toggleVisible: (opt... object.</summary>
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

        /// <summary>Whether the password is shown.</summary>
        public MethodResult<bool> IsVisible() => Method<bool>(name: "isVisible");

        /// <summary>Shows or hides the password. Returns false when canceled.</summary>
        public MethodResult<bool> SetVisible(Arg<bool> @visible) => Method<bool>([@visible], name: "setVisible");

        /// <summary>Shows or hides the password. Returns false when canceled.</summary>
        public MethodResult<bool> SetVisible(Arg<bool> @visible, TypedSource<ChangeOptionsObjectType> @options) => Method<bool>([@visible, (Arg<ChangeOptionsObjectType>)@options], name: "setVisible");

        /// <summary>Shows the password if it's hidden, and hides it if it's shown. Returns false when canceled.</summary>
        public MethodResult<bool> ToggleVisible() => Method<bool>(name: "toggleVisible");

        /// <summary>Shows the password if it's hidden, and hides it if it's shown. Returns false when canceled.</summary>
        public MethodResult<bool> ToggleVisible(TypedSource<ChangeOptionsObjectType> @options) => Method<bool>([(Arg<ChangeOptionsObjectType>)@options], name: "toggleVisible");

        /// <summary>Moves focus to the field.</summary>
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

    /// <summary>The MouseEvent | KeyboardEvent | SubmitEvent | PageTransitionEvent object.</summary>
    public sealed class VisiblechangeEventDetailEventObject : JsObject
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

    /// <summary>The UiChangeDetail&lt;boolean, { reason: "imperative"; event?: undefined; source: ChangeSource; cancel: () =&gt; void; readonly canceled: boolean; } | { reason: "reset"; event?: undefined; source: ChangeSource; cancel: () =&gt; void; readonly canceled: boolean; } | { ...; } | { ...; } | { ...; }&gt; object.</summary>
    public sealed class VisibleChangeDetail : JsObject
    {
        /// <summary>Why it changed, like `"escape-key"`.</summary>
        public Property<ApiSetVisibleOptionsReasonChoice> Reason => Property<ApiSetVisibleOptionsReasonChoice>(name: "reason");

        /// <summary>The DOM event behind it, typed by `reason`. Undefined for controllers and cascades.</summary>
        public VisiblechangeEventDetailEventObject EventValue => LiveObject<VisiblechangeEventDetailEventObject>(name: "event", optional: true, nullable: true);

        /// <summary>The DOM event behind it, typed by `reason`. Undefined for controllers and cascades.</summary>
        public Property<VisiblechangeEventDetailEventObject?> EventValueReference => Property<VisiblechangeEventDetailEventObject?>(name: "event", optional: true);

        /// <summary>How the user caused it: `"mouse"`, `"touch"`, `"pen"`, `"keyboard"`, `"virtual"` (a click with no pointer or key behind it, which may be assistive technology), `"agent"` (an AI agent's call through `@ui-sdk/core/agent`) or `"programmatic"`. For analytics and focus choices, never for behavior.</summary>
        public Property<ValuechangeEventDetailSourceChoice> Source => Property<ValuechangeEventDetailSourceChoice>(name: "source");

        /// <summary>Accesses value.</summary>
        public Property<bool> Value => Property<bool>(name: "value");
    }

    /// <summary>The UiChangeEvent&lt;boolean, PasswordInputVisibleChangeReason&gt; object.</summary>
    public sealed class VisibleChangeEventArgs : JsObject
    {
        /// <summary>The read-only **`detail`** property of the CustomEvent interface returns any data passed when initializing the event.</summary>
        public VisibleChangeDetail Detail => LiveObject<VisibleChangeDetail>(name: "detail");

        /// <summary>The read-only **`detail`** property of the CustomEvent interface returns any data passed when initializing the event.</summary>
        public ReadOnly<VisibleChangeDetail> DetailReference => ReadOnly<VisibleChangeDetail>(name: "detail");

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

/// <summary>Builds the server-rendered ui-password-input element.</summary>
public sealed partial class NativeWebPasswordInputMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-password-input");

    internal NativeWebPasswordInputMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebPasswordInputMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebPasswordInputMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebPasswordInputMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The value, for a controlled field.</summary>
    public NativeWebPasswordInputMarkup Value(string value)
    {
        Markup.Set("value", value);
        return this;
    }

    /// <summary>The value it starts with. A form reset returns here.</summary>
    public NativeWebPasswordInputMarkup DefaultValue(string value)
    {
        Markup.Set("default-value", value);
        return this;
    }

    /// <summary>Whether the password is shown. Pass it to control it.</summary>
    public NativeWebPasswordInputMarkup Visible(bool value)
    {
        Markup.Boolean("visible", value);
        return this;
    }

    /// <summary>Whether the password is shown at first, when uncontrolled.</summary>
    public NativeWebPasswordInputMarkup DefaultVisible(bool value)
    {
        Markup.Boolean("default-visible", value);
        return this;
    }

    /// <summary>The name the password submits under. Inside a Field, the Field's name.</summary>
    public NativeWebPasswordInputMarkup Name(string value)
    {
        Markup.Set("name", value);
        return this;
    }

    /// <summary>The id of the form the field belongs to, when it isn't inside it.</summary>
    public NativeWebPasswordInputMarkup Form(string value)
    {
        Markup.Set("form", value);
        return this;
    }

    /// <summary>Whether a password is required to submit the form.</summary>
    public NativeWebPasswordInputMarkup Required(bool value)
    {
        Markup.Presence("required", value);
        return this;
    }

    /// <summary>Disables the field and the toggle. Inside a Field or a disabled `&lt;fieldset&gt;`, they follow it.</summary>
    public NativeWebPasswordInputMarkup Disabled(bool value)
    {
        Markup.Presence("disabled", value);
        return this;
    }

    /// <summary>Makes the field read-only. The toggle still shows and hides it.</summary>
    public NativeWebPasswordInputMarkup ReadOnly(bool value)
    {
        Markup.Boolean("read-only", value);
        return this;
    }

    /// <summary>Logs every change to the console, with its reason and what caused it.</summary>
    public NativeWebPasswordInputMarkup Debug(bool value)
    {
        Markup.Boolean("debug", value);
        return this;
    }

    /// <summary>Appends a ui-password-input-toggle in the documented composition.</summary>
    public NativeWebPasswordInputMarkup Toggle(Action<NativeWebPasswordInputToggleMarkup> configure)
    {
        var part = new NativeWebPasswordInputToggleMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }
}

/// <summary>Part of `&lt;ui-password-input&gt;`.</summary>
public sealed partial class NativeWebPasswordInputToggle : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-password-input-toggle element.</summary>
public sealed partial class NativeWebPasswordInputToggleMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-password-input-toggle");

    internal NativeWebPasswordInputToggleMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebPasswordInputToggleMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebPasswordInputToggleMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebPasswordInputToggleMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-password-input&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebPasswordInputToggleMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }
}
