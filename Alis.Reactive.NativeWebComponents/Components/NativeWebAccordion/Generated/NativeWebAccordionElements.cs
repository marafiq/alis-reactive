using System;
using System.Text.Json.Serialization;
using Alis.Reactive.Declarations;
using Alis.Reactive.ValuesAndSources;
using Alis.Reactive.Vendors;

namespace Alis.Reactive.NativeWebComponents.Components;

/// <summary>Show and hide sections of content from their headings.</summary>
public sealed partial class NativeWebAccordion : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>The controller's methods, undefined until the element connects. `getValue()`: The open items' values. `setValue()`: Sets the open items. Only the first counts unless `multiple` is set. Returns false when canceled. `isOpen()`: Whether an item is open. `open()`: Opens an item. With one item open at a time, closes the others. `close()`: Closes an item, unless it's the one item that must stay open. `toggle()`: Opens a closed item, or closes an open one. `openAll()`: Opens every enabled item. Only when `multiple` is set. `closeAll()`: Closes every item that may close. `focus()`: Moves focus to an item's trigger, or the first trigger.</summary>
    public AccordionControllerObject Api => LiveObject<AccordionControllerObject>(name: "api");

    /// <summary>The controller's methods, undefined until the element connects. `getValue()`: The open items' values. `setValue()`: Sets the open items. Only the first counts unless `multiple` is set. Returns false when canceled. `isOpen()`: Whether an item is open. `open()`: Opens an item. With one item open at a time, closes the others. `close()`: Closes an item, unless it's the one item that must stay open. `toggle()`: Opens a closed item, or closes an open one. `openAll()`: Opens every enabled item. Only when `multiple` is set. `closeAll()`: Closes every item that may close. `focus()`: Moves focus to an item's trigger, or the first trigger.</summary>
    public ReadOnly<AccordionControllerObject> ApiReference => ReadOnly<AccordionControllerObject>(name: "api");

    /// <summary>Whether the open item can close when only one may be open. With `false`, one item always stays open and its trigger reports it can't be pressed.</summary>
    public Property<bool> Collapsible => Property<bool>(name: "collapsible");

    /// <summary>Opens and closes items from anywhere. Create one with `createAccordionController()`.</summary>
    public ControllerObject Controller => LiveObject<ControllerObject>(name: "controller");

    /// <summary>Opens and closes items from anywhere. Create one with `createAccordionController()`.</summary>
    public Property<ControllerObject> ControllerReference => Property<ControllerObject>(name: "controller");

    /// <summary>Logs every change to the console, with its reason and what caused it.</summary>
    public Property<bool> Debug => Property<bool>(name: "debug");

    /// <summary>The items open at first, when uncontrolled.</summary>
    public Property<string[]?> DefaultValue => Property<string[]?>(name: "defaultValue");

    /// <summary>Stops every item from opening or closing. Triggers stay focusable.</summary>
    public Property<bool> Disabled => Property<bool>(name: "disabled");

    /// <summary>Keeps closed panels in the page as `hidden="until-found"`, so the browser's find in page can match their text and open them.</summary>
    public Property<bool> HiddenUntilFound => Property<bool>(name: "hiddenUntilFound");

    /// <summary>Whether closed panels stay in the page, hidden.</summary>
    public Property<bool> KeepMounted => Property<bool>(name: "keepMounted");

    /// <summary>Whether several items can be open at once. Otherwise opening one closes the others.</summary>
    public Property<bool> Multiple => Property<bool>(name: "multiple");

    /// <summary>The open items' values. Pass it to control the accordion.</summary>
    public Property<string[]> Value => Property<string[]>(name: "value");

    /// <summary>Fires on openchange.</summary>
    public Event<OpenChangeEventArgs> OpenChange => Event<OpenChangeEventArgs>("openchange");

    /// <summary>Fires on openchangecomplete.</summary>
    public Event<OpenChangeCompleteEventArgs> OpenChangeComplete => Event<OpenChangeCompleteEventArgs>("openchangecomplete");

    /// <summary>Runs when items want to open or close. `event.detail.reason` says why, and `event.preventDefault()` stops it.</summary>
    public Event<ValueChangeEventArgs> ValueChange => Event<ValueChangeEventArgs>("valuechange");

    /// <summary>The values UI SDK accepts for ApiSetValueOptionsReason.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<ApiSetValueOptionsReasonChoice>))]
    public enum ApiSetValueOptionsReasonChoice
    {
        /// <summary>find-in-page</summary>
        [JsonStringEnumMemberName("find-in-page")]
        FindInPage,

        /// <summary>imperative</summary>
        [JsonStringEnumMemberName("imperative")]
        Imperative,

        /// <summary>trigger-press</summary>
        [JsonStringEnumMemberName("trigger-press")]
        TriggerPress,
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

    /// <summary>The AccordionChangeOptions object.</summary>
    public sealed class AccordionChangeOptionsObject : JsObject
    {
        /// <summary>The reason passed to the change callback.</summary>
        public Property<ApiSetValueOptionsReasonChoice?> Reason => Property<ApiSetValueOptionsReasonChoice?>(name: "reason", optional: true);

        /// <summary>The event behind the change, if any, passed to the change callback.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event", optional: true, nullable: true);

        /// <summary>The event behind the change, if any, passed to the change callback.</summary>
        public Property<EventObject?> EventValueReference => Property<EventObject?>(name: "event", optional: true);
    }

    /// <summary>The AccordionController object.</summary>
    public sealed class AccordionControllerObject : JsObject
    {
        /// <summary>The open items' values.</summary>
        public MethodResult<string[]> GetValue() => Method<string[]>(name: "getValue");

        /// <summary>Sets the open items. Only the first counts unless `multiple` is set. Returns false when canceled.</summary>
        public MethodResult<bool> SetValue(Arg<string[]> @value) => Method<bool>([@value], name: "setValue");

        /// <summary>Sets the open items. Only the first counts unless `multiple` is set. Returns false when canceled.</summary>
        public MethodResult<bool> SetValue(Arg<string[]> @value, TypedSource<AccordionChangeOptionsObject> @options) => Method<bool>([@value, (Arg<AccordionChangeOptionsObject>)@options], name: "setValue");

        /// <summary>Whether an item is open.</summary>
        public MethodResult<bool> IsOpen(Arg<string> @value) => Method<bool>([@value], name: "isOpen");

        /// <summary>Opens an item. With one item open at a time, closes the others.</summary>
        public MethodResult<bool> Open(Arg<string> @value) => Method<bool>([@value], name: "open");

        /// <summary>Opens an item. With one item open at a time, closes the others.</summary>
        public MethodResult<bool> Open(Arg<string> @value, TypedSource<AccordionChangeOptionsObject> @options) => Method<bool>([@value, (Arg<AccordionChangeOptionsObject>)@options], name: "open");

        /// <summary>Closes an item, unless it's the one item that must stay open.</summary>
        public MethodResult<bool> Close(Arg<string> @value) => Method<bool>([@value], name: "close");

        /// <summary>Closes an item, unless it's the one item that must stay open.</summary>
        public MethodResult<bool> Close(Arg<string> @value, TypedSource<AccordionChangeOptionsObject> @options) => Method<bool>([@value, (Arg<AccordionChangeOptionsObject>)@options], name: "close");

        /// <summary>Opens a closed item, or closes an open one.</summary>
        public MethodResult<bool> Toggle(Arg<string> @value) => Method<bool>([@value], name: "toggle");

        /// <summary>Opens a closed item, or closes an open one.</summary>
        public MethodResult<bool> Toggle(Arg<string> @value, TypedSource<AccordionChangeOptionsObject> @options) => Method<bool>([@value, (Arg<AccordionChangeOptionsObject>)@options], name: "toggle");

        /// <summary>Opens every enabled item. Only when `multiple` is set.</summary>
        public MethodResult<bool> OpenAll() => Method<bool>(name: "openAll");

        /// <summary>Opens every enabled item. Only when `multiple` is set.</summary>
        public MethodResult<bool> OpenAll(TypedSource<AccordionChangeOptionsObject> @options) => Method<bool>([(Arg<AccordionChangeOptionsObject>)@options], name: "openAll");

        /// <summary>Closes every item that may close.</summary>
        public MethodResult<bool> CloseAll() => Method<bool>(name: "closeAll");

        /// <summary>Closes every item that may close.</summary>
        public MethodResult<bool> CloseAll(TypedSource<AccordionChangeOptionsObject> @options) => Method<bool>([(Arg<AccordionChangeOptionsObject>)@options], name: "closeAll");

        /// <summary>Moves focus to an item's trigger, or the first trigger.</summary>
        public void Focus() => Method(name: "focus");

        /// <summary>Moves focus to an item's trigger, or the first trigger.</summary>
        public void Focus(Arg<string> @value) => Method([@value], name: "focus");
    }

    /// <summary>The AlisCatalogType1 object.</summary>
    public sealed class ControllerObject : JsObject
    {
        /// <summary>Accesses getValue.</summary>
        public MethodResult<string[]> GetValue() => Method<string[]>(name: "getValue");

        /// <summary>Accesses setValue.</summary>
        public MethodResult<bool> SetValue(Arg<string[]> @value) => Method<bool>([@value], name: "setValue");

        /// <summary>Accesses setValue.</summary>
        public MethodResult<bool> SetValue<TOptions>(Arg<string[]> @value, Arg<TOptions> @options) => Method<bool>([@value, @options], name: "setValue");

        /// <summary>Accesses isOpen.</summary>
        public MethodResult<bool> IsOpen(Arg<string> @value) => Method<bool>([@value], name: "isOpen");

        /// <summary>Accesses open.</summary>
        public MethodResult<bool> Open(Arg<string> @value) => Method<bool>([@value], name: "open");

        /// <summary>Accesses open.</summary>
        public MethodResult<bool> Open<TOptions>(Arg<string> @value, Arg<TOptions> @options) => Method<bool>([@value, @options], name: "open");

        /// <summary>Accesses close.</summary>
        public MethodResult<bool> Close(Arg<string> @value) => Method<bool>([@value], name: "close");

        /// <summary>Accesses close.</summary>
        public MethodResult<bool> Close<TOptions>(Arg<string> @value, Arg<TOptions> @options) => Method<bool>([@value, @options], name: "close");

        /// <summary>Accesses toggle.</summary>
        public MethodResult<bool> Toggle(Arg<string> @value) => Method<bool>([@value], name: "toggle");

        /// <summary>Accesses toggle.</summary>
        public MethodResult<bool> Toggle<TOptions>(Arg<string> @value, Arg<TOptions> @options) => Method<bool>([@value, @options], name: "toggle");

        /// <summary>Accesses openAll.</summary>
        public MethodResult<bool> OpenAll() => Method<bool>(name: "openAll");

        /// <summary>Accesses openAll.</summary>
        public MethodResult<bool> OpenAll<TOptions>(Arg<TOptions> @options) => Method<bool>([@options], name: "openAll");

        /// <summary>Accesses closeAll.</summary>
        public MethodResult<bool> CloseAll() => Method<bool>(name: "closeAll");

        /// <summary>Accesses closeAll.</summary>
        public MethodResult<bool> CloseAll<TOptions>(Arg<TOptions> @options) => Method<bool>([@options], name: "closeAll");

        /// <summary>Accesses focus.</summary>
        public void Focus() => Method(name: "focus");

        /// <summary>Accesses focus.</summary>
        public void Focus(Arg<string> @value) => Method([@value], name: "focus");
    }

    /// <summary>The Event | MouseEvent | KeyboardEvent | TouchEvent object.</summary>
    public sealed class OpenchangeEventDetailEventObject : JsObject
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

    /// <summary>The values UI SDK accepts for OpenchangeEventDetailSource.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<OpenchangeEventDetailSourceChoice>))]
    public enum OpenchangeEventDetailSourceChoice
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

    /// <summary>The UiChangeDetail&lt;boolean, { reason: "trigger-press"; event?: MouseEvent | KeyboardEvent | TouchEvent | undefined; source: ChangeSource; cancel: () =&gt; void; readonly canceled: boolean; } | { ...; } | { ...; }&gt; object.</summary>
    public sealed class OpenChangeDetail : JsObject
    {
        /// <summary>Why it changed, like `"escape-key"`.</summary>
        public Property<ApiSetValueOptionsReasonChoice> Reason => Property<ApiSetValueOptionsReasonChoice>(name: "reason");

        /// <summary>The DOM event behind it, typed by `reason`. Undefined for controllers and cascades.</summary>
        public OpenchangeEventDetailEventObject EventValue => LiveObject<OpenchangeEventDetailEventObject>(name: "event", optional: true, nullable: true);

        /// <summary>The DOM event behind it, typed by `reason`. Undefined for controllers and cascades.</summary>
        public Property<OpenchangeEventDetailEventObject?> EventValueReference => Property<OpenchangeEventDetailEventObject?>(name: "event", optional: true);

        /// <summary>How the user caused it: `"mouse"`, `"touch"`, `"pen"`, `"keyboard"`, `"virtual"` (a click with no pointer or key behind it, which may be assistive technology), `"agent"` (an AI agent's call through `@ui-sdk/core/agent`) or `"programmatic"`. For analytics and focus choices, never for behavior.</summary>
        public Property<OpenchangeEventDetailSourceChoice> Source => Property<OpenchangeEventDetailSourceChoice>(name: "source");

        /// <summary>Accesses value.</summary>
        public Property<bool> Value => Property<bool>(name: "value");
    }

    /// <summary>The values UI SDK accepts for OpenchangeEventDetailValueReason.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<OpenchangeEventDetailValueReasonChoice>))]
    public enum OpenchangeEventDetailValueReasonChoice
    {
        /// <summary>trigger-press</summary>
        [JsonStringEnumMemberName("trigger-press")]
        TriggerPress,
    }

    /// <summary>The UiChangeEvent&lt;boolean, AccordionValueChangeReason&gt; object.</summary>
    public sealed class OpenChangeEventArgs : JsObject
    {
        /// <summary>The read-only **`detail`** property of the CustomEvent interface returns any data passed when initializing the event.</summary>
        public OpenChangeDetail Detail => LiveObject<OpenChangeDetail>(name: "detail");

        /// <summary>The read-only **`detail`** property of the CustomEvent interface returns any data passed when initializing the event.</summary>
        public ReadOnly<OpenChangeDetail> DetailReference => ReadOnly<OpenChangeDetail>(name: "detail");

        /// <summary>The **`defaultPrevented`** read-only property of the Event interface returns a boolean value indicating whether or not the call to Event.preventDefault() canceled the event.</summary>
        public ReadOnly<bool> DefaultPrevented => ReadOnly<bool>(name: "defaultPrevented");

        /// <summary>The **`type`** read-only property of the Event interface returns a string containing the event's type. It is set when the event is constructed and is the name commonly used to refer to the specific event, such as click, load, or error.</summary>
        public ReadOnly<string> Type => ReadOnly<string>(name: "type");

        /// <summary>The **`preventDefault()`** method of the Event interface tells the user agent that the event is being explicitly handled, so its default action, such as page scrolling, link navigation, or pasting text, should not be taken.</summary>
        public void PreventDefault() => Method(name: "preventDefault");

        /// <summary>The **`stopPropagation()`** method of the Event interface prevents further propagation of the current event in the capturing and bubbling phases. It does not, however, prevent any default behaviors from occurring; for instance, clicks on links are still processed. If you want to stop those behaviors, see the preventDefault() method. It also does not prevent propagation to other event-handlers of the current element. If you want to stop those, see stopImmediatePropagation().</summary>
        public void StopPropagation() => Method(name: "stopPropagation");
    }

    /// <summary>The { value: boolean; } object.</summary>
    public sealed class OpenChangeCompleteDetail : JsObject
    {
        /// <summary>Accesses value.</summary>
        public Property<bool> Value => Property<bool>(name: "value");
    }

    /// <summary>Data accepted by OpenchangecompleteEventDetail.</summary>
    public sealed record OpenchangecompleteEventDetailValueData
    {
        /// <summary>value</summary>
        [JsonPropertyName("value")]
        public required bool Value { get; init; }
    }

    /// <summary>The UiOpenChangeCompleteEvent object.</summary>
    public sealed class OpenChangeCompleteEventArgs : JsObject
    {
        /// <summary>The read-only **`detail`** property of the CustomEvent interface returns any data passed when initializing the event.</summary>
        public OpenChangeCompleteDetail Detail => LiveObject<OpenChangeCompleteDetail>(name: "detail");

        /// <summary>The read-only **`detail`** property of the CustomEvent interface returns any data passed when initializing the event.</summary>
        public ReadOnly<OpenChangeCompleteDetail> DetailReference => ReadOnly<OpenChangeCompleteDetail>(name: "detail");

        /// <summary>The **`defaultPrevented`** read-only property of the Event interface returns a boolean value indicating whether or not the call to Event.preventDefault() canceled the event.</summary>
        public ReadOnly<bool> DefaultPrevented => ReadOnly<bool>(name: "defaultPrevented");

        /// <summary>The **`type`** read-only property of the Event interface returns a string containing the event's type. It is set when the event is constructed and is the name commonly used to refer to the specific event, such as click, load, or error.</summary>
        public ReadOnly<string> Type => ReadOnly<string>(name: "type");

        /// <summary>The **`preventDefault()`** method of the Event interface tells the user agent that the event is being explicitly handled, so its default action, such as page scrolling, link navigation, or pasting text, should not be taken.</summary>
        public void PreventDefault() => Method(name: "preventDefault");

        /// <summary>The **`stopPropagation()`** method of the Event interface prevents further propagation of the current event in the capturing and bubbling phases. It does not, however, prevent any default behaviors from occurring; for instance, clicks on links are still processed. If you want to stop those behaviors, see the preventDefault() method. It also does not prevent propagation to other event-handlers of the current element. If you want to stop those, see stopImmediatePropagation().</summary>
        public void StopPropagation() => Method(name: "stopPropagation");
    }

    /// <summary>The UiChangeDetail&lt;string[], { reason: "trigger-press"; event?: MouseEvent | KeyboardEvent | TouchEvent | undefined; source: ChangeSource; cancel: () =&gt; void; readonly canceled: boolean; } | { ...; } | { ...; }&gt; object.</summary>
    public sealed class ValueChangeDetail : JsObject
    {
        /// <summary>Why it changed, like `"escape-key"`.</summary>
        public Property<ApiSetValueOptionsReasonChoice> Reason => Property<ApiSetValueOptionsReasonChoice>(name: "reason");

        /// <summary>The DOM event behind it, typed by `reason`. Undefined for controllers and cascades.</summary>
        public OpenchangeEventDetailEventObject EventValue => LiveObject<OpenchangeEventDetailEventObject>(name: "event", optional: true, nullable: true);

        /// <summary>The DOM event behind it, typed by `reason`. Undefined for controllers and cascades.</summary>
        public Property<OpenchangeEventDetailEventObject?> EventValueReference => Property<OpenchangeEventDetailEventObject?>(name: "event", optional: true);

        /// <summary>How the user caused it: `"mouse"`, `"touch"`, `"pen"`, `"keyboard"`, `"virtual"` (a click with no pointer or key behind it, which may be assistive technology), `"agent"` (an AI agent's call through `@ui-sdk/core/agent`) or `"programmatic"`. For analytics and focus choices, never for behavior.</summary>
        public Property<OpenchangeEventDetailSourceChoice> Source => Property<OpenchangeEventDetailSourceChoice>(name: "source");

        /// <summary>Accesses value.</summary>
        public Property<string[]> Value => Property<string[]>(name: "value");
    }

    /// <summary>The UiChangeEvent&lt;string[], AccordionValueChangeReason&gt; object.</summary>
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

/// <summary>Builds the server-rendered ui-accordion element.</summary>
public sealed partial class NativeWebAccordionMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-accordion");

    internal NativeWebAccordionMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebAccordionMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebAccordionMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebAccordionMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The open items' values. Pass it to control the accordion. In the attribute, separate values with commas.</summary>
    public NativeWebAccordionMarkup Value(string value)
    {
        Markup.Set("value", value);
        return this;
    }

    /// <summary>The items open at first, when uncontrolled. In the attribute, separate values with commas.</summary>
    public NativeWebAccordionMarkup DefaultValue(string value)
    {
        Markup.Set("default-value", value);
        return this;
    }

    /// <summary>Whether several items can be open at once. Otherwise opening one closes the others.</summary>
    public NativeWebAccordionMarkup Multiple(bool value)
    {
        Markup.Boolean("multiple", value);
        return this;
    }

    /// <summary>Whether the open item can close when only one may be open. With `false`, one item always stays open and its trigger reports it can't be pressed.</summary>
    public NativeWebAccordionMarkup Collapsible(bool value)
    {
        Markup.Boolean("collapsible", value);
        return this;
    }

    /// <summary>Stops every item from opening or closing. Triggers stay focusable.</summary>
    public NativeWebAccordionMarkup Disabled(bool value)
    {
        Markup.Presence("disabled", value);
        return this;
    }

    /// <summary>Whether closed panels stay in the page, hidden.</summary>
    public NativeWebAccordionMarkup KeepMounted(bool value)
    {
        Markup.Boolean("keep-mounted", value);
        return this;
    }

    /// <summary>Keeps closed panels in the page as `hidden="until-found"`, so the browser's find in page can match their text and open them.</summary>
    public NativeWebAccordionMarkup HiddenUntilFound(bool value)
    {
        Markup.Boolean("hidden-until-found", value);
        return this;
    }

    /// <summary>Logs every change to the console, with its reason and what caused it.</summary>
    public NativeWebAccordionMarkup Debug(bool value)
    {
        Markup.Boolean("debug", value);
        return this;
    }

    /// <summary>Appends a ui-accordion-item in the documented composition.</summary>
    public NativeWebAccordionMarkup Item(Action<NativeWebAccordionItemMarkup> configure)
    {
        var part = new NativeWebAccordionItemMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }
}

/// <summary>Binds to the heading inside it. Without one, the element is the heading.</summary>
public sealed partial class NativeWebAccordionHeader : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-accordion-header element.</summary>
public sealed partial class NativeWebAccordionHeaderMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-accordion-header");

    internal NativeWebAccordionHeaderMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebAccordionHeaderMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebAccordionHeaderMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebAccordionHeaderMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-accordion&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebAccordionHeaderMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }
}

/// <summary>Fires `openchange` and `openchangecomplete` with the item's open state.</summary>
public sealed partial class NativeWebAccordionItem : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>Stops the item from opening or closing. Its trigger stays focusable.</summary>
    public Property<bool> Disabled => Property<bool>(name: "disabled");

    /// <summary>Identifies the item. The accordion's value lists the open items' values. Defaults to a generated id.</summary>
    public Property<string?> Value => Property<string?>(name: "value");

    /// <summary>Runs before the item opens or closes, before the accordion's `valuechange`. `event.preventDefault()` stops it.</summary>
    public Event<OpenChangeEventArgs> OpenChange => Event<OpenChangeEventArgs>("openchange");

    /// <summary>Runs once the item's panel has finished opening or closing, after any animation.</summary>
    public Event<OpenChangeCompleteEventArgs> OpenChangeComplete => Event<OpenChangeCompleteEventArgs>("openchangecomplete");

    /// <summary>The values UI SDK accepts for OpenchangeEventDetailReason.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<OpenchangeEventDetailReasonChoice>))]
    public enum OpenchangeEventDetailReasonChoice
    {
        /// <summary>find-in-page</summary>
        [JsonStringEnumMemberName("find-in-page")]
        FindInPage,

        /// <summary>imperative</summary>
        [JsonStringEnumMemberName("imperative")]
        Imperative,

        /// <summary>trigger-press</summary>
        [JsonStringEnumMemberName("trigger-press")]
        TriggerPress,
    }

    /// <summary>The Event | MouseEvent | KeyboardEvent | TouchEvent object.</summary>
    public sealed class OpenchangeEventDetailEventObject : JsObject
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

    /// <summary>The values UI SDK accepts for OpenchangeEventDetailSource.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<OpenchangeEventDetailSourceChoice>))]
    public enum OpenchangeEventDetailSourceChoice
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

    /// <summary>The UiChangeDetail&lt;boolean, ChangeDetails&lt;AccordionValueChangeReason&gt;&gt; object.</summary>
    public sealed class OpenChangeDetail : JsObject
    {
        /// <summary>Why it changed, like `"escape-key"`.</summary>
        public Property<OpenchangeEventDetailReasonChoice> Reason => Property<OpenchangeEventDetailReasonChoice>(name: "reason");

        /// <summary>The DOM event behind it, typed by `reason`. Undefined for controllers and cascades.</summary>
        public OpenchangeEventDetailEventObject EventValue => LiveObject<OpenchangeEventDetailEventObject>(name: "event", optional: true, nullable: true);

        /// <summary>The DOM event behind it, typed by `reason`. Undefined for controllers and cascades.</summary>
        public Property<OpenchangeEventDetailEventObject?> EventValueReference => Property<OpenchangeEventDetailEventObject?>(name: "event", optional: true);

        /// <summary>How the user caused it: `"mouse"`, `"touch"`, `"pen"`, `"keyboard"`, `"virtual"` (a click with no pointer or key behind it, which may be assistive technology), `"agent"` (an AI agent's call through `@ui-sdk/core/agent`) or `"programmatic"`. For analytics and focus choices, never for behavior.</summary>
        public Property<OpenchangeEventDetailSourceChoice> Source => Property<OpenchangeEventDetailSourceChoice>(name: "source");

        /// <summary>Accesses value.</summary>
        public Property<bool> Value => Property<bool>(name: "value");
    }

    /// <summary>The values UI SDK accepts for OpenchangeEventDetailValueReason.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<OpenchangeEventDetailValueReasonChoice>))]
    public enum OpenchangeEventDetailValueReasonChoice
    {
        /// <summary>trigger-press</summary>
        [JsonStringEnumMemberName("trigger-press")]
        TriggerPress,
    }

    /// <summary>The CustomEvent&lt;UiChangeDetail&lt;boolean, ChangeDetails&lt;AccordionValueChangeReason&gt;&gt;&gt; object.</summary>
    public sealed class OpenChangeEventArgs : JsObject
    {
        /// <summary>The read-only **`detail`** property of the CustomEvent interface returns any data passed when initializing the event.</summary>
        public OpenChangeDetail Detail => LiveObject<OpenChangeDetail>(name: "detail");

        /// <summary>The read-only **`detail`** property of the CustomEvent interface returns any data passed when initializing the event.</summary>
        public ReadOnly<OpenChangeDetail> DetailReference => ReadOnly<OpenChangeDetail>(name: "detail");

        /// <summary>The **`defaultPrevented`** read-only property of the Event interface returns a boolean value indicating whether or not the call to Event.preventDefault() canceled the event.</summary>
        public ReadOnly<bool> DefaultPrevented => ReadOnly<bool>(name: "defaultPrevented");

        /// <summary>The **`type`** read-only property of the Event interface returns a string containing the event's type. It is set when the event is constructed and is the name commonly used to refer to the specific event, such as click, load, or error.</summary>
        public ReadOnly<string> Type => ReadOnly<string>(name: "type");

        /// <summary>The **`preventDefault()`** method of the Event interface tells the user agent that the event is being explicitly handled, so its default action, such as page scrolling, link navigation, or pasting text, should not be taken.</summary>
        public void PreventDefault() => Method(name: "preventDefault");

        /// <summary>The **`stopPropagation()`** method of the Event interface prevents further propagation of the current event in the capturing and bubbling phases. It does not, however, prevent any default behaviors from occurring; for instance, clicks on links are still processed. If you want to stop those behaviors, see the preventDefault() method. It also does not prevent propagation to other event-handlers of the current element. If you want to stop those, see stopImmediatePropagation().</summary>
        public void StopPropagation() => Method(name: "stopPropagation");
    }

    /// <summary>The { value: boolean; } object.</summary>
    public sealed class OpenChangeCompleteDetail : JsObject
    {
        /// <summary>Accesses value.</summary>
        public Property<bool> Value => Property<bool>(name: "value");
    }

    /// <summary>Data accepted by OpenchangecompleteEventDetail.</summary>
    public sealed record OpenchangecompleteEventDetailValueData
    {
        /// <summary>value</summary>
        [JsonPropertyName("value")]
        public required bool Value { get; init; }
    }

    /// <summary>The CustomEvent&lt;{ value: boolean; }&gt; object.</summary>
    public sealed class OpenChangeCompleteEventArgs : JsObject
    {
        /// <summary>The read-only **`detail`** property of the CustomEvent interface returns any data passed when initializing the event.</summary>
        public OpenChangeCompleteDetail Detail => LiveObject<OpenChangeCompleteDetail>(name: "detail");

        /// <summary>The read-only **`detail`** property of the CustomEvent interface returns any data passed when initializing the event.</summary>
        public ReadOnly<OpenChangeCompleteDetail> DetailReference => ReadOnly<OpenChangeCompleteDetail>(name: "detail");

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

/// <summary>Builds the server-rendered ui-accordion-item element.</summary>
public sealed partial class NativeWebAccordionItemMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-accordion-item");

    internal NativeWebAccordionItemMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebAccordionItemMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebAccordionItemMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebAccordionItemMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>Identifies the item. The accordion's value lists the open items' values. Defaults to a generated id.</summary>
    public NativeWebAccordionItemMarkup Value(string value)
    {
        Markup.Set("value", value);
        return this;
    }

    /// <summary>Stops the item from opening or closing. Its trigger stays focusable.</summary>
    public NativeWebAccordionItemMarkup Disabled(bool value)
    {
        Markup.Presence("disabled", value);
        return this;
    }

    /// <summary>The id of the &lt;ui-accordion&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebAccordionItemMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebAccordionItemMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }

    /// <summary>Appends a ui-accordion-header in the documented composition.</summary>
    public NativeWebAccordionItemMarkup Header(Action<NativeWebAccordionHeaderMarkup> configure)
    {
        var part = new NativeWebAccordionHeaderMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }

    /// <summary>Appends a ui-accordion-panel in the documented composition.</summary>
    public NativeWebAccordionItemMarkup Panel(Action<NativeWebAccordionPanelMarkup> configure)
    {
        var part = new NativeWebAccordionPanelMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }
}

/// <summary>Part of `&lt;ui-accordion&gt;`.</summary>
public sealed partial class NativeWebAccordionPanel : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>Whether the panel stays findable with `hidden="until-found"` while closed. Overrides the accordion's.</summary>
    public Property<bool> HiddenUntilFound => Property<bool>(name: "hiddenUntilFound");

    /// <summary>Whether the panel stays in the page, hidden, while closed. Overrides the accordion's.</summary>
    public Property<bool> KeepMounted => Property<bool>(name: "keepMounted");
}

/// <summary>Builds the server-rendered ui-accordion-panel element.</summary>
public sealed partial class NativeWebAccordionPanelMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-accordion-panel");

    internal NativeWebAccordionPanelMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebAccordionPanelMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebAccordionPanelMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebAccordionPanelMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>Whether the panel stays in the page, hidden, while closed. Overrides the accordion's.</summary>
    public NativeWebAccordionPanelMarkup KeepMounted(bool value)
    {
        Markup.Boolean("keep-mounted", value);
        return this;
    }

    /// <summary>Whether the panel stays findable with `hidden="until-found"` while closed. Overrides the accordion's.</summary>
    public NativeWebAccordionPanelMarkup HiddenUntilFound(bool value)
    {
        Markup.Boolean("hidden-until-found", value);
        return this;
    }

    /// <summary>The id of the &lt;ui-accordion&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebAccordionPanelMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebAccordionPanelMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }
}

/// <summary>A wrapper, so the trigger stays a real button with its built-in behavior.</summary>
public sealed partial class NativeWebAccordionTrigger : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>Stops this trigger from opening or closing the item. It stays focusable.</summary>
    public Property<bool> Disabled => Property<bool>(name: "disabled");
}

/// <summary>Builds the server-rendered ui-accordion-trigger element.</summary>
public sealed partial class NativeWebAccordionTriggerMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-accordion-trigger");

    internal NativeWebAccordionTriggerMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebAccordionTriggerMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebAccordionTriggerMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebAccordionTriggerMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>Stops this trigger from opening or closing the item. It stays focusable.</summary>
    public NativeWebAccordionTriggerMarkup Disabled(bool value)
    {
        Markup.Presence("disabled", value);
        return this;
    }

    /// <summary>The id of the &lt;ui-accordion&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebAccordionTriggerMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }
}
