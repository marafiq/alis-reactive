using System;
using System.Text.Json.Serialization;
using Alis.Reactive.Declarations;
using Alis.Reactive.ValuesAndSources;
using Alis.Reactive.Vendors;

namespace Alis.Reactive.NativeWebComponents.Components;

/// <summary>Keep a button pressed, or group toggles with a shared value and arrow-key navigation.</summary>
public sealed partial class NativeWebToggle
{
    /// <summary>The controller's methods, undefined until the element connects. `isPressed()`: Whether it's pressed. Inside a group, it follows the group's value. `setPressed()`: Presses or unpresses it, as a user would. A disabled toggle ignores it. Returns false when canceled. `toggle()`: Presses it, or unpresses it. `focus()`: Moves focus to it.</summary>
    public ApiObject Api => LiveObject<ApiObject>(name: "api");

    /// <summary>The controller's methods, undefined until the element connects. `isPressed()`: Whether it's pressed. Inside a group, it follows the group's value. `setPressed()`: Presses or unpresses it, as a user would. A disabled toggle ignores it. Returns false when canceled. `toggle()`: Presses it, or unpresses it. `focus()`: Moves focus to it.</summary>
    public ReadOnly<ApiObject> ApiReference => ReadOnly<ApiObject>(name: "api");

    /// <summary>Presses it from anywhere. Create one with `createToggleController()`.</summary>
    public ControllerObject Controller => LiveObject<ControllerObject>(name: "controller");

    /// <summary>Presses it from anywhere. Create one with `createToggleController()`.</summary>
    public Property<ControllerObject> ControllerReference => Property<ControllerObject>(name: "controller");

    /// <summary>Logs every change to the console, with its reason and what caused it.</summary>
    public Property<bool> Debug => Property<bool>(name: "debug");

    /// <summary>Whether it's pressed at first, when uncontrolled.</summary>
    public Property<bool> DefaultPressed => Property<bool>(name: "defaultPressed");

    /// <summary>Stops presses. Alone, the toggle is natively disabled, unless `focusableWhenDisabled` is set. Inside a group or a toolbar, it stays focusable with `aria-disabled`, so arrow keys still reach it.</summary>
    public Property<bool> Disabled => Property<bool>(name: "disabled");

    /// <summary>Keeps a disabled toggle in the tab order with `aria-disabled` instead of the native attribute. Toggles in a group or a toolbar always are.</summary>
    public Property<bool> FocusableWhenDisabled => Property<bool>(name: "focusableWhenDisabled");

    /// <summary>Identifies the toggle inside a group, whose value lists the pressed toggles' values. Defaults to a generated id.</summary>
    public Property<string?> Value => Property<string?>(name: "value");

    /// <summary>Runs when a press wants to change it. `event.detail.reason` says why, and `event.preventDefault()` stops it. Inside a group, it runs before the group's `valuechange`, and canceling it cancels the group's change too.</summary>
    public Event<PressedChangeEventArgs> PressedChangeEvent => Event<PressedChangeEventArgs>("pressedchange");

    /// <summary>The values UI SDK accepts for ApiSetPressedOptionsReason.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<ApiSetPressedOptionsReasonChoice>))]
    public enum ApiSetPressedOptionsReasonChoice
    {
        /// <summary>imperative</summary>
        [JsonStringEnumMemberName("imperative")]
        Imperative,

        /// <summary>press</summary>
        [JsonStringEnumMemberName("press")]
        Press,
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

    /// <summary>The ToggleChangeOptions object.</summary>
    public sealed class ToggleChangeOptionsObject : JsObject
    {
        /// <summary>The reason passed to the change callback.</summary>
        public Property<ApiSetPressedOptionsReasonChoice?> Reason => Property<ApiSetPressedOptionsReasonChoice?>(name: "reason", optional: true);

        /// <summary>The event behind the change, if any, passed to the change callback.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event", optional: true, nullable: true);

        /// <summary>The event behind the change, if any, passed to the change callback.</summary>
        public Property<EventObject?> EventValueReference => Property<EventObject?>(name: "event", optional: true);
    }

    /// <summary>The { isPressed: () =&gt; boolean; setPressed: (pressed: boolean, options?: ToggleChangeOptions | undefined) =&gt; boolean; toggle: (options?: ToggleChangeOptions | undefined) =&gt; boolean; focus: () =&gt; void; } object.</summary>
    public sealed class ApiObject : JsObject
    {
        /// <summary>Whether it's pressed. Inside a group, it follows the group's value.</summary>
        public MethodResult<bool> IsPressed() => Method<bool>(name: "isPressed");

        /// <summary>Presses or unpresses it, as a user would. A disabled toggle ignores it. Returns false when canceled.</summary>
        public MethodResult<bool> SetPressed(Arg<bool> @pressed) => Method<bool>([@pressed], name: "setPressed");

        /// <summary>Presses or unpresses it, as a user would. A disabled toggle ignores it. Returns false when canceled.</summary>
        public MethodResult<bool> SetPressed(Arg<bool> @pressed, TypedSource<ToggleChangeOptionsObject> @options) => Method<bool>([@pressed, (Arg<ToggleChangeOptionsObject>)@options], name: "setPressed");

        /// <summary>Presses it, or unpresses it.</summary>
        public MethodResult<bool> Toggle() => Method<bool>(name: "toggle");

        /// <summary>Presses it, or unpresses it.</summary>
        public MethodResult<bool> Toggle(TypedSource<ToggleChangeOptionsObject> @options) => Method<bool>([(Arg<ToggleChangeOptionsObject>)@options], name: "toggle");

        /// <summary>Moves focus to it.</summary>
        public void Focus() => Method(name: "focus");
    }

    /// <summary>The AlisCatalogType173 object.</summary>
    public sealed class ControllerObject : JsObject
    {
        /// <summary>Accesses isPressed.</summary>
        public MethodResult<bool> IsPressed() => Method<bool>(name: "isPressed");

        /// <summary>Accesses setPressed.</summary>
        public MethodResult<bool> SetPressed(Arg<bool> @pressed) => Method<bool>([@pressed], name: "setPressed");

        /// <summary>Accesses setPressed.</summary>
        public MethodResult<bool> SetPressed<TOptions>(Arg<bool> @pressed, Arg<TOptions> @options) => Method<bool>([@pressed, @options], name: "setPressed");

        /// <summary>Accesses toggle.</summary>
        public MethodResult<bool> Toggle() => Method<bool>(name: "toggle");

        /// <summary>Accesses toggle.</summary>
        public MethodResult<bool> Toggle<TOptions>(Arg<TOptions> @options) => Method<bool>([@options], name: "toggle");

        /// <summary>Accesses focus.</summary>
        public void Focus() => Method(name: "focus");
    }

    /// <summary>The MouseEvent | KeyboardEvent object.</summary>
    public sealed class PressedchangeEventDetailEventObject : JsObject
    {
        /// <summary>The **`UIEvent.detail`** read-only property, when non-zero, provides the current (or next, depending on the event) click count.</summary>
        public ReadOnly<double> Detail => ReadOnly<double>(name: "detail");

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

        /// <summary>The KeyboardEvent interface's **`key`** read-only property returns the value of the key pressed by the user, taking into consideration the state of modifier keys such as Shift as well as the keyboard locale and layout.</summary>
        public ReadOnly<string> Key => ReadOnly<string>(name: "key", optional: true);
    }

    /// <summary>The values UI SDK accepts for PressedchangeEventDetailSource.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<PressedchangeEventDetailSourceChoice>))]
    public enum PressedchangeEventDetailSourceChoice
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

    /// <summary>The UiChangeDetail&lt;boolean, { reason: "imperative"; event?: undefined; source: ChangeSource; cancel: () =&gt; void; readonly canceled: boolean; } | { reason: "press"; event?: MouseEvent | KeyboardEvent | undefined; source: ChangeSource; cancel: () =&gt; void; readonly canceled: boolean; }&gt; object.</summary>
    public sealed class PressedChangeDetail : JsObject
    {
        /// <summary>Why it changed, like `"escape-key"`.</summary>
        public Property<ApiSetPressedOptionsReasonChoice> Reason => Property<ApiSetPressedOptionsReasonChoice>(name: "reason");

        /// <summary>The DOM event behind it, typed by `reason`. Undefined for controllers and cascades.</summary>
        public PressedchangeEventDetailEventObject EventValue => LiveObject<PressedchangeEventDetailEventObject>(name: "event", optional: true, nullable: true);

        /// <summary>The DOM event behind it, typed by `reason`. Undefined for controllers and cascades.</summary>
        public Property<PressedchangeEventDetailEventObject?> EventValueReference => Property<PressedchangeEventDetailEventObject?>(name: "event", optional: true);

        /// <summary>How the user caused it: `"mouse"`, `"touch"`, `"pen"`, `"keyboard"`, `"virtual"` (a click with no pointer or key behind it, which may be assistive technology), `"agent"` (an AI agent's call through `@ui-sdk/core/agent`) or `"programmatic"`. For analytics and focus choices, never for behavior.</summary>
        public Property<PressedchangeEventDetailSourceChoice> Source => Property<PressedchangeEventDetailSourceChoice>(name: "source");

        /// <summary>Accesses value.</summary>
        public Property<bool> Value => Property<bool>(name: "value");
    }

    /// <summary>The values UI SDK accepts for PressedchangeEventDetailValueReason.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<PressedchangeEventDetailValueReasonChoice>))]
    public enum PressedchangeEventDetailValueReasonChoice
    {
        /// <summary>imperative</summary>
        [JsonStringEnumMemberName("imperative")]
        Imperative,
    }

    /// <summary>The UiChangeEvent&lt;boolean, TogglePressedChangeReason&gt; object.</summary>
    public sealed class PressedChangeEventArgs : JsObject
    {
        /// <summary>The read-only **`detail`** property of the CustomEvent interface returns any data passed when initializing the event.</summary>
        public PressedChangeDetail Detail => LiveObject<PressedChangeDetail>(name: "detail");

        /// <summary>The read-only **`detail`** property of the CustomEvent interface returns any data passed when initializing the event.</summary>
        public ReadOnly<PressedChangeDetail> DetailReference => ReadOnly<PressedChangeDetail>(name: "detail");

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

/// <summary>Builds the server-rendered ui-toggle element.</summary>
public sealed partial class NativeWebToggleMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-toggle");

    internal NativeWebToggleMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebToggleMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebToggleMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebToggleMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>Whether it's pressed. Pass it to control the toggle. Inside a group, the group's value decides.</summary>
    public NativeWebToggleMarkup Pressed(bool value)
    {
        Markup.Boolean("pressed", value);
        return this;
    }

    /// <summary>Whether it's pressed at first, when uncontrolled.</summary>
    public NativeWebToggleMarkup DefaultPressed(bool value)
    {
        Markup.Boolean("default-pressed", value);
        return this;
    }

    /// <summary>Identifies the toggle inside a group, whose value lists the pressed toggles' values. Defaults to a generated id.</summary>
    public NativeWebToggleMarkup Value(string value)
    {
        Markup.Set("value", value);
        return this;
    }

    /// <summary>Stops presses. Alone, the toggle is natively disabled, unless `focusableWhenDisabled` is set. Inside a group or a toolbar, it stays focusable with `aria-disabled`, so arrow keys still reach it.</summary>
    public NativeWebToggleMarkup Disabled(bool value)
    {
        Markup.Presence("disabled", value);
        return this;
    }

    /// <summary>Keeps a disabled toggle in the tab order with `aria-disabled` instead of the native attribute. Toggles in a group or a toolbar always are.</summary>
    public NativeWebToggleMarkup FocusableWhenDisabled(bool value)
    {
        Markup.Boolean("focusable-when-disabled", value);
        return this;
    }

    /// <summary>Logs every change to the console, with its reason and what caused it.</summary>
    public NativeWebToggleMarkup Debug(bool value)
    {
        Markup.Boolean("debug", value);
        return this;
    }
}

/// <summary>&lt;ui-toggle-group&gt; holds toggles that share one value, with one tab stop and arrow keys between them. `value` and `default-value` take comma-separated values.</summary>
public sealed partial class NativeWebToggleGroup : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>The controller's methods, undefined until the element connects. `getValue()`: The pressed toggles' values, in the order they appear. `setValue()`: Sets the pressed toggles. Only the first counts unless `multiple` is set. Returns false when canceled. `isPressed()`: Whether a toggle is pressed. `toggle()`: Presses a toggle, or unpresses a pressed one, as a user would. Disabled toggles and `deselectable={false}` refuse it. `focus()`: Moves focus to a toggle, or to the one that holds the group's tab stop.</summary>
    public ToggleGroupControllerObject Api => LiveObject<ToggleGroupControllerObject>(name: "api");

    /// <summary>The controller's methods, undefined until the element connects. `getValue()`: The pressed toggles' values, in the order they appear. `setValue()`: Sets the pressed toggles. Only the first counts unless `multiple` is set. Returns false when canceled. `isPressed()`: Whether a toggle is pressed. `toggle()`: Presses a toggle, or unpresses a pressed one, as a user would. Disabled toggles and `deselectable={false}` refuse it. `focus()`: Moves focus to a toggle, or to the one that holds the group's tab stop.</summary>
    public ReadOnly<ToggleGroupControllerObject> ApiReference => ReadOnly<ToggleGroupControllerObject>(name: "api");

    /// <summary>Presses toggles from anywhere. Create one with `createToggleGroupController()`.</summary>
    public ControllerObject Controller => LiveObject<ControllerObject>(name: "controller");

    /// <summary>Presses toggles from anywhere. Create one with `createToggleGroupController()`.</summary>
    public Property<ControllerObject> ControllerReference => Property<ControllerObject>(name: "controller");

    /// <summary>Logs every change to the console, with its reason and what caused it.</summary>
    public Property<bool> Debug => Property<bool>(name: "debug");

    /// <summary>The toggles pressed at first, when uncontrolled.</summary>
    public Property<string[]?> DefaultValue => Property<string[]?>(name: "defaultValue");

    /// <summary>Whether the pressed toggle can be unpressed when only one may be pressed. With `false`, one toggle stays pressed once any is, though `setValue([])` still clears it. Ignored with `multiple`.</summary>
    public Property<bool> Deselectable => Property<bool>(name: "deselectable");

    /// <summary>Stops every toggle from being pressed. They stay focusable with `aria-disabled`, so the group keeps its tab stop and stays discoverable.</summary>
    public Property<bool> Disabled => Property<bool>(name: "disabled");

    /// <summary>Whether arrow keys wrap from the last toggle to the first.</summary>
    public Property<bool> Loop => Property<bool>(name: "loop");

    /// <summary>Whether several toggles can be pressed at once. Otherwise pressing one unpresses the others.</summary>
    public Property<bool> Multiple => Property<bool>(name: "multiple");

    /// <summary>Which arrow keys move between toggles: left and right, or up and down.</summary>
    public Property<OrientationChoice?> Orientation => Property<OrientationChoice?>(name: "orientation");

    /// <summary>The pressed toggles' values. Pass it to control the group.</summary>
    public Property<string[]> Value => Property<string[]>(name: "value");

    /// <summary>Fires on pressedchange.</summary>
    public Event<PressedChangeEventArgs> PressedChange => Event<PressedChangeEventArgs>("pressedchange");

    /// <summary>Runs when a toggle wants to be pressed or unpressed. `event.detail.reason` says why, and `event.preventDefault()` stops it.</summary>
    public Event<ValueChangeEventArgs> ValueChange => Event<ValueChangeEventArgs>("valuechange");

    /// <summary>The values UI SDK accepts for ApiSetValueOptionsReason.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<ApiSetValueOptionsReasonChoice>))]
    public enum ApiSetValueOptionsReasonChoice
    {
        /// <summary>imperative</summary>
        [JsonStringEnumMemberName("imperative")]
        Imperative,

        /// <summary>item-press</summary>
        [JsonStringEnumMemberName("item-press")]
        ItemPress,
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

    /// <summary>The ToggleGroupChangeOptions object.</summary>
    public sealed class ToggleGroupChangeOptionsObject : JsObject
    {
        /// <summary>The reason passed to the change callback.</summary>
        public Property<ApiSetValueOptionsReasonChoice?> Reason => Property<ApiSetValueOptionsReasonChoice?>(name: "reason", optional: true);

        /// <summary>The event behind the change, if any, passed to the change callback.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event", optional: true, nullable: true);

        /// <summary>The event behind the change, if any, passed to the change callback.</summary>
        public Property<EventObject?> EventValueReference => Property<EventObject?>(name: "event", optional: true);
    }

    /// <summary>The ToggleGroupController object.</summary>
    public sealed class ToggleGroupControllerObject : JsObject
    {
        /// <summary>The pressed toggles' values, in the order they appear.</summary>
        public MethodResult<string[]> GetValue() => Method<string[]>(name: "getValue");

        /// <summary>Sets the pressed toggles. Only the first counts unless `multiple` is set. Returns false when canceled.</summary>
        public MethodResult<bool> SetValue(Arg<string[]> @value) => Method<bool>([@value], name: "setValue");

        /// <summary>Sets the pressed toggles. Only the first counts unless `multiple` is set. Returns false when canceled.</summary>
        public MethodResult<bool> SetValue(Arg<string[]> @value, TypedSource<ToggleGroupChangeOptionsObject> @options) => Method<bool>([@value, (Arg<ToggleGroupChangeOptionsObject>)@options], name: "setValue");

        /// <summary>Whether a toggle is pressed.</summary>
        public MethodResult<bool> IsPressed(Arg<string> @value) => Method<bool>([@value], name: "isPressed");

        /// <summary>Presses a toggle, or unpresses a pressed one, as a user would. Disabled toggles and `deselectable={false}` refuse it.</summary>
        public MethodResult<bool> Toggle(Arg<string> @value) => Method<bool>([@value], name: "toggle");

        /// <summary>Presses a toggle, or unpresses a pressed one, as a user would. Disabled toggles and `deselectable={false}` refuse it.</summary>
        public MethodResult<bool> Toggle(Arg<string> @value, TypedSource<ToggleGroupChangeOptionsObject> @options) => Method<bool>([@value, (Arg<ToggleGroupChangeOptionsObject>)@options], name: "toggle");

        /// <summary>Moves focus to a toggle, or to the one that holds the group's tab stop.</summary>
        public void Focus() => Method(name: "focus");

        /// <summary>Moves focus to a toggle, or to the one that holds the group's tab stop.</summary>
        public void Focus(Arg<string> @value) => Method([@value], name: "focus");
    }

    /// <summary>The AlisCatalogType175 object.</summary>
    public sealed class ControllerObject : JsObject
    {
        /// <summary>Accesses getValue.</summary>
        public MethodResult<string[]> GetValue() => Method<string[]>(name: "getValue");

        /// <summary>Accesses setValue.</summary>
        public MethodResult<bool> SetValue(Arg<string[]> @value) => Method<bool>([@value], name: "setValue");

        /// <summary>Accesses setValue.</summary>
        public MethodResult<bool> SetValue<TOptions>(Arg<string[]> @value, Arg<TOptions> @options) => Method<bool>([@value, @options], name: "setValue");

        /// <summary>Accesses isPressed.</summary>
        public MethodResult<bool> IsPressed(Arg<string> @value) => Method<bool>([@value], name: "isPressed");

        /// <summary>Accesses toggle.</summary>
        public MethodResult<bool> Toggle(Arg<string> @value) => Method<bool>([@value], name: "toggle");

        /// <summary>Accesses toggle.</summary>
        public MethodResult<bool> Toggle<TOptions>(Arg<string> @value, Arg<TOptions> @options) => Method<bool>([@value, @options], name: "toggle");

        /// <summary>Accesses focus.</summary>
        public void Focus() => Method(name: "focus");

        /// <summary>Accesses focus.</summary>
        public void Focus(Arg<string> @value) => Method([@value], name: "focus");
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

    /// <summary>The values UI SDK accepts for PressedchangeEventDetailReason.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<PressedchangeEventDetailReasonChoice>))]
    public enum PressedchangeEventDetailReasonChoice
    {
        /// <summary>imperative</summary>
        [JsonStringEnumMemberName("imperative")]
        Imperative,

        /// <summary>press</summary>
        [JsonStringEnumMemberName("press")]
        Press,
    }

    /// <summary>The MouseEvent | KeyboardEvent object.</summary>
    public sealed class PressedchangeEventDetailEventObject : JsObject
    {
        /// <summary>The **`UIEvent.detail`** read-only property, when non-zero, provides the current (or next, depending on the event) click count.</summary>
        public ReadOnly<double> Detail => ReadOnly<double>(name: "detail");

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

        /// <summary>The KeyboardEvent interface's **`key`** read-only property returns the value of the key pressed by the user, taking into consideration the state of modifier keys such as Shift as well as the keyboard locale and layout.</summary>
        public ReadOnly<string> Key => ReadOnly<string>(name: "key", optional: true);
    }

    /// <summary>The values UI SDK accepts for PressedchangeEventDetailSource.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<PressedchangeEventDetailSourceChoice>))]
    public enum PressedchangeEventDetailSourceChoice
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

    /// <summary>The UiChangeDetail&lt;boolean, { reason: "imperative"; event?: undefined; source: ChangeSource; cancel: () =&gt; void; readonly canceled: boolean; } | { reason: "press"; event?: MouseEvent | KeyboardEvent | undefined; source: ChangeSource; cancel: () =&gt; void; readonly canceled: boolean; }&gt; object.</summary>
    public sealed class PressedChangeDetail : JsObject
    {
        /// <summary>Why it changed, like `"escape-key"`.</summary>
        public Property<PressedchangeEventDetailReasonChoice> Reason => Property<PressedchangeEventDetailReasonChoice>(name: "reason");

        /// <summary>The DOM event behind it, typed by `reason`. Undefined for controllers and cascades.</summary>
        public PressedchangeEventDetailEventObject EventValue => LiveObject<PressedchangeEventDetailEventObject>(name: "event", optional: true, nullable: true);

        /// <summary>The DOM event behind it, typed by `reason`. Undefined for controllers and cascades.</summary>
        public Property<PressedchangeEventDetailEventObject?> EventValueReference => Property<PressedchangeEventDetailEventObject?>(name: "event", optional: true);

        /// <summary>How the user caused it: `"mouse"`, `"touch"`, `"pen"`, `"keyboard"`, `"virtual"` (a click with no pointer or key behind it, which may be assistive technology), `"agent"` (an AI agent's call through `@ui-sdk/core/agent`) or `"programmatic"`. For analytics and focus choices, never for behavior.</summary>
        public Property<PressedchangeEventDetailSourceChoice> Source => Property<PressedchangeEventDetailSourceChoice>(name: "source");

        /// <summary>Accesses value.</summary>
        public Property<bool> Value => Property<bool>(name: "value");
    }

    /// <summary>The values UI SDK accepts for PressedchangeEventDetailValueReason.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<PressedchangeEventDetailValueReasonChoice>))]
    public enum PressedchangeEventDetailValueReasonChoice
    {
        /// <summary>imperative</summary>
        [JsonStringEnumMemberName("imperative")]
        Imperative,
    }

    /// <summary>The UiChangeEvent&lt;boolean, TogglePressedChangeReason&gt; object.</summary>
    public sealed class PressedChangeEventArgs : JsObject
    {
        /// <summary>The read-only **`detail`** property of the CustomEvent interface returns any data passed when initializing the event.</summary>
        public PressedChangeDetail Detail => LiveObject<PressedChangeDetail>(name: "detail");

        /// <summary>The read-only **`detail`** property of the CustomEvent interface returns any data passed when initializing the event.</summary>
        public ReadOnly<PressedChangeDetail> DetailReference => ReadOnly<PressedChangeDetail>(name: "detail");

        /// <summary>The **`defaultPrevented`** read-only property of the Event interface returns a boolean value indicating whether or not the call to Event.preventDefault() canceled the event.</summary>
        public ReadOnly<bool> DefaultPrevented => ReadOnly<bool>(name: "defaultPrevented");

        /// <summary>The **`type`** read-only property of the Event interface returns a string containing the event's type. It is set when the event is constructed and is the name commonly used to refer to the specific event, such as click, load, or error.</summary>
        public ReadOnly<string> Type => ReadOnly<string>(name: "type");

        /// <summary>The **`preventDefault()`** method of the Event interface tells the user agent that the event is being explicitly handled, so its default action, such as page scrolling, link navigation, or pasting text, should not be taken.</summary>
        public void PreventDefault() => Method(name: "preventDefault");

        /// <summary>The **`stopPropagation()`** method of the Event interface prevents further propagation of the current event in the capturing and bubbling phases. It does not, however, prevent any default behaviors from occurring; for instance, clicks on links are still processed. If you want to stop those behaviors, see the preventDefault() method. It also does not prevent propagation to other event-handlers of the current element. If you want to stop those, see stopImmediatePropagation().</summary>
        public void StopPropagation() => Method(name: "stopPropagation");
    }

    /// <summary>The UiChangeDetail&lt;string[], { reason: "imperative"; event?: undefined; source: ChangeSource; cancel: () =&gt; void; readonly canceled: boolean; } | { reason: "item-press"; event?: MouseEvent | KeyboardEvent | undefined; source: ChangeSource; cancel: () =&gt; void; readonly canceled: boolean; }&gt; object.</summary>
    public sealed class ValueChangeDetail : JsObject
    {
        /// <summary>Why it changed, like `"escape-key"`.</summary>
        public Property<ApiSetValueOptionsReasonChoice> Reason => Property<ApiSetValueOptionsReasonChoice>(name: "reason");

        /// <summary>The DOM event behind it, typed by `reason`. Undefined for controllers and cascades.</summary>
        public PressedchangeEventDetailEventObject EventValue => LiveObject<PressedchangeEventDetailEventObject>(name: "event", optional: true, nullable: true);

        /// <summary>The DOM event behind it, typed by `reason`. Undefined for controllers and cascades.</summary>
        public Property<PressedchangeEventDetailEventObject?> EventValueReference => Property<PressedchangeEventDetailEventObject?>(name: "event", optional: true);

        /// <summary>How the user caused it: `"mouse"`, `"touch"`, `"pen"`, `"keyboard"`, `"virtual"` (a click with no pointer or key behind it, which may be assistive technology), `"agent"` (an AI agent's call through `@ui-sdk/core/agent`) or `"programmatic"`. For analytics and focus choices, never for behavior.</summary>
        public Property<PressedchangeEventDetailSourceChoice> Source => Property<PressedchangeEventDetailSourceChoice>(name: "source");

        /// <summary>Accesses value.</summary>
        public Property<string[]> Value => Property<string[]>(name: "value");
    }

    /// <summary>The UiChangeEvent&lt;string[], ToggleGroupValueChangeReason&gt; object.</summary>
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

/// <summary>Builds the server-rendered ui-toggle-group element.</summary>
public sealed partial class NativeWebToggleGroupMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-toggle-group");

    internal NativeWebToggleGroupMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebToggleGroupMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebToggleGroupMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebToggleGroupMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The pressed toggles' values. Pass it to control the group. In the attribute, separate values with commas.</summary>
    public NativeWebToggleGroupMarkup Value(string value)
    {
        Markup.Set("value", value);
        return this;
    }

    /// <summary>The toggles pressed at first, when uncontrolled. In the attribute, separate values with commas.</summary>
    public NativeWebToggleGroupMarkup DefaultValue(string value)
    {
        Markup.Set("default-value", value);
        return this;
    }

    /// <summary>Whether several toggles can be pressed at once. Otherwise pressing one unpresses the others.</summary>
    public NativeWebToggleGroupMarkup Multiple(bool value)
    {
        Markup.Boolean("multiple", value);
        return this;
    }

    /// <summary>Whether the pressed toggle can be unpressed when only one may be pressed. With `false`, one toggle stays pressed once any is, though `setValue([])` still clears it. Ignored with `multiple`.</summary>
    public NativeWebToggleGroupMarkup Deselectable(bool value)
    {
        Markup.Boolean("deselectable", value);
        return this;
    }

    /// <summary>Stops every toggle from being pressed. They stay focusable with `aria-disabled`, so the group keeps its tab stop and stays discoverable.</summary>
    public NativeWebToggleGroupMarkup Disabled(bool value)
    {
        Markup.Presence("disabled", value);
        return this;
    }

    /// <summary>Which arrow keys move between toggles: left and right, or up and down.</summary>
    public NativeWebToggleGroupMarkup Orientation(NativeWebToggleGroupOrientationOption value)
    {
        Markup.Set("orientation", value switch
        {
            NativeWebToggleGroupOrientationOption.Horizontal => "horizontal",
            NativeWebToggleGroupOrientationOption.Vertical => "vertical",
            _ => throw new ArgumentOutOfRangeException(nameof(value))
        });
        return this;
    }

    /// <summary>Whether arrow keys wrap from the last toggle to the first.</summary>
    public NativeWebToggleGroupMarkup Loop(bool value)
    {
        Markup.Boolean("loop", value);
        return this;
    }

    /// <summary>Logs every change to the console, with its reason and what caused it.</summary>
    public NativeWebToggleGroupMarkup Debug(bool value)
    {
        Markup.Boolean("debug", value);
        return this;
    }

    /// <summary>Appends a ui-toggle in the documented composition.</summary>
    public NativeWebToggleGroupMarkup Toggle(Action<NativeWebToggleMarkup> configure)
    {
        var part = new NativeWebToggleMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }
}

/// <summary>Values for orientation.</summary>
public enum NativeWebToggleGroupOrientationOption
{
    /// <summary>horizontal</summary>
    Horizontal,
    /// <summary>vertical</summary>
    Vertical
}

/// <summary>An icon inside the toggle's button. Screen readers skip it.</summary>
public sealed partial class NativeWebToggleIcon : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>Flips the icon horizontally in right-to-left text, for icons that point a way, like arrows and chevrons. Icons that picture a thing, like a clock or a check, stay as they are.</summary>
    public Property<bool> Mirror => Property<bool>(name: "mirror");
}

/// <summary>Builds the server-rendered ui-toggle-icon element.</summary>
public sealed partial class NativeWebToggleIconMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-toggle-icon");

    internal NativeWebToggleIconMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebToggleIconMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebToggleIconMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebToggleIconMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>Flips the icon horizontally in right-to-left text, for icons that point a way, like arrows and chevrons. Icons that picture a thing, like a clock or a check, stay as they are.</summary>
    public NativeWebToggleIconMarkup Mirror(bool value)
    {
        Markup.Boolean("mirror", value);
        return this;
    }

    /// <summary>The id of the &lt;ui-toggle&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebToggleIconMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebToggleIconMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }
}
