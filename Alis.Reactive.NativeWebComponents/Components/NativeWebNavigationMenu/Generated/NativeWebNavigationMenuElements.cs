using System;
using System.Text.Json.Serialization;
using Alis.Reactive.Declarations;
using Alis.Reactive.ValuesAndSources;
using Alis.Reactive.Vendors;

namespace Alis.Reactive.NativeWebComponents.Components;

/// <summary>Groups site links into panels that open from a row of triggers.</summary>
public sealed partial class NativeWebNavigationMenu : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>The controller's methods, undefined until the element connects. `getValue()`: The open item's value, or null when every panel is closed. `setValue()`: Opens an item's panel, or closes the open one with `null`. Returns false when canceled. `isOpen()`: Whether a panel is open. `close()`: Closes the open panel. Returns false when canceled or already closed. `focus()`: Moves focus to an item's trigger: the open one, or the first one, without a value.</summary>
    public NavigationMenuControllerObject Api => LiveObject<NavigationMenuControllerObject>(name: "api");

    /// <summary>The controller's methods, undefined until the element connects. `getValue()`: The open item's value, or null when every panel is closed. `setValue()`: Opens an item's panel, or closes the open one with `null`. Returns false when canceled. `isOpen()`: Whether a panel is open. `close()`: Closes the open panel. Returns false when canceled or already closed. `focus()`: Moves focus to an item's trigger: the open one, or the first one, without a value.</summary>
    public ReadOnly<NavigationMenuControllerObject> ApiReference => ReadOnly<NavigationMenuControllerObject>(name: "api");

    /// <summary>Milliseconds before the open panel closes once the pointer leaves its trigger and the panel.</summary>
    public Property<double?> CloseDelay => Property<double?>(name: "closeDelay");

    /// <summary>Whether pressing a link closes the menu, like after a client-side route change. A link's own `closeOnSelect` wins. A press with a modifier key, which opens a new tab, never closes it.</summary>
    public Property<bool> CloseOnSelect => Property<bool>(name: "closeOnSelect");

    /// <summary>Renders the popup into this element instead of in place, like a container inside a shadow root or an iframe. On web components, a CSS selector. Nested popups stay inside their parent.</summary>
    public ContainerObject Container => LiveObject<ContainerObject>(name: "container", nullable: true);

    /// <summary>Renders the popup into this element instead of in place, like a container inside a shadow root or an iframe. On web components, a CSS selector. Nested popups stay inside their parent.</summary>
    public Property<ContainerObject?> ContainerReference => Property<ContainerObject?>(name: "container");

    /// <summary>Opens and closes panels from anywhere. Create one with `createNavigationMenuController()`.</summary>
    public NavigationMenuControllerObject Controller => LiveObject<NavigationMenuControllerObject>(name: "controller", optional: true, nullable: true);

    /// <summary>Opens and closes panels from anywhere. Create one with `createNavigationMenuController()`.</summary>
    public Property<NavigationMenuControllerObject?> ControllerReference => Property<NavigationMenuControllerObject?>(name: "controller", optional: true);

    /// <summary>Logs every change to the console, with its reason and what caused it.</summary>
    public Property<bool> Debug => Property<bool>(name: "debug");

    /// <summary>The item open at first, when uncontrolled.</summary>
    public Property<string?> DefaultValue => Property<string?>(name: "defaultValue");

    /// <summary>Milliseconds the pointer rests on a trigger before its panel opens. Moving to another trigger while one is open switches at once.</summary>
    public Property<double?> Delay => Property<double?>(name: "delay");

    /// <summary>Whether resting the pointer on a trigger opens its panel. Pressing a trigger always does, so `false` makes a click-only menu.</summary>
    public Property<bool> OpenOnHover => Property<bool>(name: "openOnHover");

    /// <summary>Which arrow keys move between the top-level items, and the side panels open on: below a horizontal menu, beside a vertical one.</summary>
    public Property<OrientationChoice?> Orientation => Property<OrientationChoice?>(name: "orientation");

    /// <summary>The open item's value. Pass it to control the menu. `null` closes every panel.</summary>
    public Property<string?> Value => Property<string?>(name: "value");

    /// <summary>Runs once the menu has finished opening or closing, after any animation. Switching items doesn't count.</summary>
    public Event<OpenChangeCompleteEventArgs> OpenChangeComplete => Event<OpenChangeCompleteEventArgs>("openchangecomplete");

    /// <summary>Runs when an item wants to open or the open one to close. `event.detail.reason` says why, and `event.preventDefault()` stops it.</summary>
    public Event<ValueChangeEventArgs> ValueChange => Event<ValueChangeEventArgs>("valuechange");

    /// <summary>The values UI SDK accepts for ApiSetValueOptionsReason.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<ApiSetValueOptionsReasonChoice>))]
    public enum ApiSetValueOptionsReasonChoice
    {
        /// <summary>close-press</summary>
        [JsonStringEnumMemberName("close-press")]
        ClosePress,

        /// <summary>escape-key</summary>
        [JsonStringEnumMemberName("escape-key")]
        EscapeKey,

        /// <summary>find-in-page</summary>
        [JsonStringEnumMemberName("find-in-page")]
        FindInPage,

        /// <summary>focus-out</summary>
        [JsonStringEnumMemberName("focus-out")]
        FocusOut,

        /// <summary>imperative</summary>
        [JsonStringEnumMemberName("imperative")]
        Imperative,

        /// <summary>link-press</summary>
        [JsonStringEnumMemberName("link-press")]
        LinkPress,

        /// <summary>outside-press</summary>
        [JsonStringEnumMemberName("outside-press")]
        OutsidePress,

        /// <summary>parent-close</summary>
        [JsonStringEnumMemberName("parent-close")]
        ParentClose,

        /// <summary>trigger-hover</summary>
        [JsonStringEnumMemberName("trigger-hover")]
        TriggerHover,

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

    /// <summary>The NavigationMenuChangeOptions object.</summary>
    public sealed class NavigationMenuChangeOptionsObject : JsObject
    {
        /// <summary>The reason passed to the change callback.</summary>
        public Property<ApiSetValueOptionsReasonChoice?> Reason => Property<ApiSetValueOptionsReasonChoice?>(name: "reason", optional: true);

        /// <summary>The event behind the change, if any, passed to the change callback.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event", optional: true, nullable: true);

        /// <summary>The event behind the change, if any, passed to the change callback.</summary>
        public Property<EventObject?> EventValueReference => Property<EventObject?>(name: "event", optional: true);
    }

    /// <summary>The NavigationMenuController object.</summary>
    public sealed class NavigationMenuControllerObject : JsObject
    {
        /// <summary>The open item's value, or null when every panel is closed.</summary>
        public MethodResult<string?> GetValue() => Method<string?>(name: "getValue");

        /// <summary>Opens an item's panel, or closes the open one with `null`. Returns false when canceled.</summary>
        public MethodResult<bool> SetValue(Arg<string?> @value) => Method<bool>([@value], name: "setValue");

        /// <summary>Opens an item's panel, or closes the open one with `null`. Returns false when canceled.</summary>
        public MethodResult<bool> SetValue(Arg<string?> @value, TypedSource<NavigationMenuChangeOptionsObject> @options) => Method<bool>([@value, (Arg<NavigationMenuChangeOptionsObject>)@options], name: "setValue");

        /// <summary>Whether a panel is open.</summary>
        public MethodResult<bool> IsOpen() => Method<bool>(name: "isOpen");

        /// <summary>Closes the open panel. Returns false when canceled or already closed.</summary>
        public MethodResult<bool> Close() => Method<bool>(name: "close");

        /// <summary>Closes the open panel. Returns false when canceled or already closed.</summary>
        public MethodResult<bool> Close(TypedSource<NavigationMenuChangeOptionsObject> @options) => Method<bool>([(Arg<NavigationMenuChangeOptionsObject>)@options], name: "close");

        /// <summary>Moves focus to an item's trigger: the open one, or the first one, without a value.</summary>
        public void Focus() => Method(name: "focus");

        /// <summary>Moves focus to an item's trigger: the open one, or the first one, without a value.</summary>
        public void Focus(Arg<string> @value) => Method([@value], name: "focus");
    }

    /// <summary>The Element | DocumentFragment object.</summary>
    public sealed class ContainerObject : JsObject
    {
        /// <summary>[MDN Reference](https://developer.mozilla.org/docs/Web/API/Node/textContent)</summary>
        public Property<string> TextContent => Property<string>(name: "textContent");

        /// <summary>The **`id`** property of the Element interface represents the element's identifier, reflecting the id global attribute.</summary>
        public Property<string> Id => Property<string>(name: "id", optional: true);

        /// <summary>The **`tagName`** read-only property of the Element interface returns the tag name of the element on which it's called.</summary>
        public ReadOnly<string> TagName => ReadOnly<string>(name: "tagName", optional: true);

        /// <summary>The **`getAttribute()`** method of the Element interface returns the value of a specified attribute on the element.</summary>
        public MethodResult<string?> GetAttribute(Arg<string> @qualifiedName) => Method<string?>([@qualifiedName], name: "getAttribute", optional: true);

        /// <summary>The **`Element.hasAttribute()`** method returns a Boolean value indicating whether the specified element has the specified attribute or not.</summary>
        public MethodResult<bool> HasAttribute(Arg<string> @qualifiedName) => Method<bool>([@qualifiedName], name: "hasAttribute", optional: true);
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

    /// <summary>The Event | PointerEvent | MouseEvent | FocusEvent | KeyboardEvent | SubmitEvent | TouchEvent object.</summary>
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

        /// <summary>The **`height`** read-only property of the PointerEvent interface represents the height of the pointer's contact geometry, along the y-axis (in CSS pixels). Depending on the source of the pointer device (for example a finger), for a given pointer, each event may produce a different value.</summary>
        public ReadOnly<double> Height => ReadOnly<double>(name: "height", optional: true);

        /// <summary>The **`width`** read-only property of the PointerEvent interface represents the width of the pointer's contact geometry along the x-axis, measured in CSS pixels. Depending on the source of the pointer device (such as a finger), for a given pointer, each event may produce a different value.</summary>
        public ReadOnly<double> Width => ReadOnly<double>(name: "width", optional: true);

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

    /// <summary>The UiChangeDetail&lt;string | null, { reason: "trigger-press"; event?: MouseEvent | KeyboardEvent | TouchEvent | undefined; source: ChangeSource; cancel: () =&gt; void; readonly canceled: boolean; } | ... 8 more ... | { ...; }&gt; object.</summary>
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
        public Property<string?> Value => Property<string?>(name: "value");
    }

    /// <summary>The values UI SDK accepts for ValuechangeEventDetailValueReason.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<ValuechangeEventDetailValueReasonChoice>))]
    public enum ValuechangeEventDetailValueReasonChoice
    {
        /// <summary>escape-key</summary>
        [JsonStringEnumMemberName("escape-key")]
        EscapeKey,
    }

    /// <summary>The UiChangeEvent&lt;string | null, NavigationMenuValueChangeReason&gt; object.</summary>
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

/// <summary>Builds the server-rendered ui-navigation-menu element.</summary>
public sealed partial class NativeWebNavigationMenuMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-navigation-menu");

    internal NativeWebNavigationMenuMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebNavigationMenuMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebNavigationMenuMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebNavigationMenuMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>Renders the popup into this element instead of in place, like a container inside a shadow root or an iframe. On web components, a CSS selector. Nested popups stay inside their parent.</summary>
    public NativeWebNavigationMenuMarkup Container(string value)
    {
        Markup.Set("container", value);
        return this;
    }

    /// <summary>The open item's value. Pass it to control the menu. `null` closes every panel.</summary>
    public NativeWebNavigationMenuMarkup Value(string value)
    {
        Markup.Set("value", value);
        return this;
    }

    /// <summary>The item open at first, when uncontrolled.</summary>
    public NativeWebNavigationMenuMarkup DefaultValue(string value)
    {
        Markup.Set("default-value", value);
        return this;
    }

    /// <summary>Milliseconds the pointer rests on a trigger before its panel opens. Moving to another trigger while one is open switches at once.</summary>
    public NativeWebNavigationMenuMarkup Delay(double value)
    {
        Markup.Number("delay", value);
        return this;
    }

    /// <summary>Milliseconds before the open panel closes once the pointer leaves its trigger and the panel.</summary>
    public NativeWebNavigationMenuMarkup CloseDelay(double value)
    {
        Markup.Number("close-delay", value);
        return this;
    }

    /// <summary>Whether resting the pointer on a trigger opens its panel. Pressing a trigger always does, so `false` makes a click-only menu.</summary>
    public NativeWebNavigationMenuMarkup OpenOnHover(bool value)
    {
        Markup.Boolean("open-on-hover", value);
        return this;
    }

    /// <summary>Whether pressing a link closes the menu, like after a client-side route change. A link's own `closeOnSelect` wins. A press with a modifier key, which opens a new tab, never closes it.</summary>
    public NativeWebNavigationMenuMarkup CloseOnSelect(bool value)
    {
        Markup.Boolean("close-on-select", value);
        return this;
    }

    /// <summary>Which arrow keys move between the top-level items, and the side panels open on: below a horizontal menu, beside a vertical one.</summary>
    public NativeWebNavigationMenuMarkup Orientation(NativeWebNavigationMenuOrientationOption value)
    {
        Markup.Set("orientation", value switch
        {
            NativeWebNavigationMenuOrientationOption.Horizontal => "horizontal",
            NativeWebNavigationMenuOrientationOption.Vertical => "vertical",
            _ => throw new ArgumentOutOfRangeException(nameof(value))
        });
        return this;
    }

    /// <summary>Logs every change to the console, with its reason and what caused it.</summary>
    public NativeWebNavigationMenuMarkup Debug(bool value)
    {
        Markup.Boolean("debug", value);
        return this;
    }

    /// <summary>Appends a ui-navigation-menu-list in the documented composition.</summary>
    public NativeWebNavigationMenuMarkup List(Action<NativeWebNavigationMenuListMarkup> configure)
    {
        var part = new NativeWebNavigationMenuListMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }

    /// <summary>Appends a ui-navigation-menu-viewport in the documented composition.</summary>
    public NativeWebNavigationMenuMarkup Viewport(Action<NativeWebNavigationMenuViewportMarkup> configure)
    {
        var part = new NativeWebNavigationMenuViewportMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }
}

/// <summary>Values for orientation.</summary>
public enum NativeWebNavigationMenuOrientationOption
{
    /// <summary>horizontal</summary>
    Horizontal,
    /// <summary>vertical</summary>
    Vertical
}

/// <summary>A block, so a closed content kept findable has a box for `hidden="until-found"` to hide; an inline one would show its links. Not shown, it's always `hidden`, which wins over any display.</summary>
public sealed partial class NativeWebNavigationMenuContent : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>How the popup lines up with the anchor along that side. `start` and `end` follow the reading direction. How it lines up with the trigger along that side.</summary>
    public Property<AlignChoice?> Align => Property<AlignChoice?>(name: "align");

    /// <summary>Shift along the anchor, in pixels. Shift along the trigger, in pixels.</summary>
    public Property<double?> AlignOffset => Property<double?>(name: "alignOffset");

    /// <summary>Positions the popup against this instead of its trigger: an element, a CSS selector, a point like `{ x, y }`, or anything with `getBoundingClientRect()`. It's read on every check, so it can move. A controller's `open({ anchor })` wins for that open.</summary>
    public Property<string?> Anchor => Property<string?>(name: "anchor");

    /// <summary>Space to keep between the arrow and the popup's corners, in pixels.</summary>
    public Property<double?> ArrowPadding => Property<double?>(name: "arrowPadding");

    /// <summary>Space to keep from the viewport edges, in pixels.</summary>
    public Property<double?> CollisionPadding => Property<double?>(name: "collisionPadding");

    /// <summary>Whether closed content stays findable with `hidden="until-found"`, so find in page opens its item. Implies `keepMounted`.</summary>
    public Property<bool> HiddenUntilFound => Property<bool>(name: "hiddenUntilFound");

    /// <summary>Whether the content stays in the page, hidden, while its item is closed, so crawlers and the server's HTML have it. Closed content stays in its item; it moves into the viewport when it opens.</summary>
    public Property<bool> KeepMounted => Property<bool>(name: "keepMounted");

    /// <summary>Which side of the anchor the popup opens on. Flips to the other side when there isn't room. Which side of the trigger it opens on: below a horizontal menu, at the inline end of a vertical one.</summary>
    public Property<SideChoice?> Side => Property<SideChoice?>(name: "side");

    /// <summary>Gap between the anchor and the popup, in pixels. Gap between the trigger and it, in pixels.</summary>
    public Property<double?> SideOffset => Property<double?>(name: "sideOffset");

    /// <summary>The values UI SDK accepts for Align.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<AlignChoice>))]
    public enum AlignChoice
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

    /// <summary>The values UI SDK accepts for Side.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<SideChoice>))]
    public enum SideChoice
    {
        /// <summary>bottom</summary>
        [JsonStringEnumMemberName("bottom")]
        Bottom,

        /// <summary>end</summary>
        [JsonStringEnumMemberName("end")]
        End,

        /// <summary>left</summary>
        [JsonStringEnumMemberName("left")]
        Left,

        /// <summary>right</summary>
        [JsonStringEnumMemberName("right")]
        Right,

        /// <summary>start</summary>
        [JsonStringEnumMemberName("start")]
        Start,

        /// <summary>top</summary>
        [JsonStringEnumMemberName("top")]
        Top,
    }
}

/// <summary>Builds the server-rendered ui-navigation-menu-content element.</summary>
public sealed partial class NativeWebNavigationMenuContentMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-navigation-menu-content");

    internal NativeWebNavigationMenuContentMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebNavigationMenuContentMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebNavigationMenuContentMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebNavigationMenuContentMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>Which side of the anchor the popup opens on. Flips to the other side when there isn't room. Which side of the trigger it opens on: below a horizontal menu, at the inline end of a vertical one.</summary>
    public NativeWebNavigationMenuContentMarkup Side(NativeWebNavigationMenuContentSideOption value)
    {
        Markup.Set("side", value switch
        {
            NativeWebNavigationMenuContentSideOption.Top => "top",
            NativeWebNavigationMenuContentSideOption.Bottom => "bottom",
            NativeWebNavigationMenuContentSideOption.Left => "left",
            NativeWebNavigationMenuContentSideOption.Right => "right",
            NativeWebNavigationMenuContentSideOption.Start => "start",
            NativeWebNavigationMenuContentSideOption.End => "end",
            _ => throw new ArgumentOutOfRangeException(nameof(value))
        });
        return this;
    }

    /// <summary>How the popup lines up with the anchor along that side. `start` and `end` follow the reading direction. How it lines up with the trigger along that side.</summary>
    public NativeWebNavigationMenuContentMarkup Align(NativeWebNavigationMenuContentAlignOption value)
    {
        Markup.Set("align", value switch
        {
            NativeWebNavigationMenuContentAlignOption.Center => "center",
            NativeWebNavigationMenuContentAlignOption.Start => "start",
            NativeWebNavigationMenuContentAlignOption.End => "end",
            _ => throw new ArgumentOutOfRangeException(nameof(value))
        });
        return this;
    }

    /// <summary>Gap between the anchor and the popup, in pixels. Gap between the trigger and it, in pixels.</summary>
    public NativeWebNavigationMenuContentMarkup SideOffset(double value)
    {
        Markup.Number("side-offset", value);
        return this;
    }

    /// <summary>Shift along the anchor, in pixels. Shift along the trigger, in pixels.</summary>
    public NativeWebNavigationMenuContentMarkup AlignOffset(double value)
    {
        Markup.Number("align-offset", value);
        return this;
    }

    /// <summary>Space to keep from the viewport edges, in pixels.</summary>
    public NativeWebNavigationMenuContentMarkup CollisionPadding(double value)
    {
        Markup.Number("collision-padding", value);
        return this;
    }

    /// <summary>Space to keep between the arrow and the popup's corners, in pixels.</summary>
    public NativeWebNavigationMenuContentMarkup ArrowPadding(double value)
    {
        Markup.Number("arrow-padding", value);
        return this;
    }

    /// <summary>Positions the popup against this instead of its trigger: an element, a CSS selector, a point like `{ x, y }`, or anything with `getBoundingClientRect()`. It's read on every check, so it can move. A controller's `open({ anchor })` wins for that open.</summary>
    public NativeWebNavigationMenuContentMarkup Anchor(string value)
    {
        Markup.Set("anchor", value);
        return this;
    }

    /// <summary>Whether the content stays in the page, hidden, while its item is closed, so crawlers and the server's HTML have it. Closed content stays in its item; it moves into the viewport when it opens.</summary>
    public NativeWebNavigationMenuContentMarkup KeepMounted(bool value)
    {
        Markup.Boolean("keep-mounted", value);
        return this;
    }

    /// <summary>Whether closed content stays findable with `hidden="until-found"`, so find in page opens its item. Implies `keepMounted`.</summary>
    public NativeWebNavigationMenuContentMarkup HiddenUntilFound(bool value)
    {
        Markup.Boolean("hidden-until-found", value);
        return this;
    }

    /// <summary>The id of the &lt;ui-navigation-menu&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebNavigationMenuContentMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebNavigationMenuContentMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }

    /// <summary>Appends a ui-navigation-menu-link in the documented composition.</summary>
    public NativeWebNavigationMenuContentMarkup Link(Action<NativeWebNavigationMenuLinkMarkup> configure)
    {
        var part = new NativeWebNavigationMenuLinkMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }
}

/// <summary>Values for side.</summary>
public enum NativeWebNavigationMenuContentSideOption
{
    /// <summary>top</summary>
    Top,
    /// <summary>bottom</summary>
    Bottom,
    /// <summary>left</summary>
    Left,
    /// <summary>right</summary>
    Right,
    /// <summary>start</summary>
    Start,
    /// <summary>end</summary>
    End
}

/// <summary>Values for align.</summary>
public enum NativeWebNavigationMenuContentAlignOption
{
    /// <summary>center</summary>
    Center,
    /// <summary>start</summary>
    Start,
    /// <summary>end</summary>
    End
}

/// <summary>Part of `&lt;ui-navigation-menu&gt;`.</summary>
public sealed partial class NativeWebNavigationMenuIndicator : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>Whether it follows the top-level trigger or link under the pointer, and goes back to the open or current one when the pointer leaves the list.</summary>
    public Property<bool> FollowHover => Property<bool>(name: "followHover");
}

/// <summary>Builds the server-rendered ui-navigation-menu-indicator element.</summary>
public sealed partial class NativeWebNavigationMenuIndicatorMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-navigation-menu-indicator");

    internal NativeWebNavigationMenuIndicatorMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebNavigationMenuIndicatorMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebNavigationMenuIndicatorMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebNavigationMenuIndicatorMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>Whether it follows the top-level trigger or link under the pointer, and goes back to the open or current one when the pointer leaves the list.</summary>
    public NativeWebNavigationMenuIndicatorMarkup FollowHover(bool value)
    {
        Markup.Boolean("follow-hover", value);
        return this;
    }

    /// <summary>The id of the &lt;ui-navigation-menu&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebNavigationMenuIndicatorMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebNavigationMenuIndicatorMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }
}

/// <summary>Part of `&lt;ui-navigation-menu&gt;`.</summary>
public sealed partial class NativeWebNavigationMenuItem : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>Identifies the item, for `value` and `valuechange`. Generated when left out.</summary>
    public Property<string?> Value => Property<string?>(name: "value");
}

/// <summary>Builds the server-rendered ui-navigation-menu-item element.</summary>
public sealed partial class NativeWebNavigationMenuItemMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-navigation-menu-item");

    internal NativeWebNavigationMenuItemMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebNavigationMenuItemMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebNavigationMenuItemMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebNavigationMenuItemMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>Identifies the item, for `value` and `valuechange`. Generated when left out.</summary>
    public NativeWebNavigationMenuItemMarkup Value(string value)
    {
        Markup.Set("value", value);
        return this;
    }

    /// <summary>The id of the &lt;ui-navigation-menu&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebNavigationMenuItemMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebNavigationMenuItemMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }

    /// <summary>Appends a ui-navigation-menu-content in the documented composition.</summary>
    public NativeWebNavigationMenuItemMarkup Content(Action<NativeWebNavigationMenuContentMarkup> configure)
    {
        var part = new NativeWebNavigationMenuContentMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }

    /// <summary>Appends a ui-navigation-menu-trigger in the documented composition.</summary>
    public NativeWebNavigationMenuItemMarkup Trigger(Action<NativeWebNavigationMenuTriggerMarkup> configure)
    {
        var part = new NativeWebNavigationMenuTriggerMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }
}

/// <summary>A wrapper, so the link stays a real link, or any element with as-child.</summary>
public sealed partial class NativeWebNavigationMenuLink : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>Whether pressing the link closes the menu. Overrides the menu's `closeOnSelect`.</summary>
    public Property<bool> CloseOnSelect => Property<bool>(name: "closeOnSelect");

    /// <summary>Whether the link is the current page. Sets `aria-current="page"` and `data-current`.</summary>
    public Property<bool> Current => Property<bool>(name: "current");
}

/// <summary>Builds the server-rendered ui-navigation-menu-link element.</summary>
public sealed partial class NativeWebNavigationMenuLinkMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-navigation-menu-link");

    internal NativeWebNavigationMenuLinkMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebNavigationMenuLinkMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebNavigationMenuLinkMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebNavigationMenuLinkMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>Whether the link is the current page. Sets `aria-current="page"` and `data-current`.</summary>
    public NativeWebNavigationMenuLinkMarkup Current(bool value)
    {
        Markup.Boolean("current", value);
        return this;
    }

    /// <summary>Whether pressing the link closes the menu. Overrides the menu's `closeOnSelect`.</summary>
    public NativeWebNavigationMenuLinkMarkup CloseOnSelect(bool value)
    {
        Markup.Boolean("close-on-select", value);
        return this;
    }

    /// <summary>The id of the &lt;ui-navigation-menu&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebNavigationMenuLinkMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }
}

/// <summary>An icon inside a link. Screen readers skip it.</summary>
public sealed partial class NativeWebNavigationMenuLinkIcon : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>Flips the icon horizontally in right-to-left text, for icons that point a way, like arrows and chevrons. Icons that picture a thing, like a clock or a check, stay as they are.</summary>
    public Property<bool> Mirror => Property<bool>(name: "mirror");
}

/// <summary>Builds the server-rendered ui-navigation-menu-link-icon element.</summary>
public sealed partial class NativeWebNavigationMenuLinkIconMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-navigation-menu-link-icon");

    internal NativeWebNavigationMenuLinkIconMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebNavigationMenuLinkIconMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebNavigationMenuLinkIconMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebNavigationMenuLinkIconMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>Flips the icon horizontally in right-to-left text, for icons that point a way, like arrows and chevrons. Icons that picture a thing, like a clock or a check, stay as they are.</summary>
    public NativeWebNavigationMenuLinkIconMarkup Mirror(bool value)
    {
        Markup.Boolean("mirror", value);
        return this;
    }

    /// <summary>The id of the &lt;ui-navigation-menu&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebNavigationMenuLinkIconMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebNavigationMenuLinkIconMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }
}

/// <summary>Part of `&lt;ui-navigation-menu&gt;`.</summary>
public sealed partial class NativeWebNavigationMenuList : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-navigation-menu-list element.</summary>
public sealed partial class NativeWebNavigationMenuListMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-navigation-menu-list");

    internal NativeWebNavigationMenuListMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebNavigationMenuListMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebNavigationMenuListMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebNavigationMenuListMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-navigation-menu&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebNavigationMenuListMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebNavigationMenuListMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }

    /// <summary>Appends a ui-navigation-menu-item in the documented composition.</summary>
    public NativeWebNavigationMenuListMarkup Item(Action<NativeWebNavigationMenuItemMarkup> configure)
    {
        var part = new NativeWebNavigationMenuItemMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }
}

/// <summary>A wrapper, so the trigger stays a real button.</summary>
public sealed partial class NativeWebNavigationMenuTrigger : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>Stops the trigger from opening its panel. A native button can't be focused or pressed.</summary>
    public Property<bool> Disabled => Property<bool>(name: "disabled");
}

/// <summary>Builds the server-rendered ui-navigation-menu-trigger element.</summary>
public sealed partial class NativeWebNavigationMenuTriggerMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-navigation-menu-trigger");

    internal NativeWebNavigationMenuTriggerMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebNavigationMenuTriggerMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebNavigationMenuTriggerMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebNavigationMenuTriggerMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>Stops the trigger from opening its panel. A native button can't be focused or pressed.</summary>
    public NativeWebNavigationMenuTriggerMarkup Disabled(bool value)
    {
        Markup.Presence("disabled", value);
        return this;
    }

    /// <summary>The id of the &lt;ui-navigation-menu&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebNavigationMenuTriggerMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }
}

/// <summary>Part of `&lt;ui-navigation-menu&gt;`.</summary>
public sealed partial class NativeWebNavigationMenuViewport : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>How the popup lines up with the anchor along that side. `start` and `end` follow the reading direction. How it lines up with the trigger along that side.</summary>
    public Property<AlignChoice?> Align => Property<AlignChoice?>(name: "align");

    /// <summary>Shift along the anchor, in pixels. Shift along the trigger, in pixels.</summary>
    public Property<double?> AlignOffset => Property<double?>(name: "alignOffset");

    /// <summary>Positions the popup against this instead of its trigger: an element, a CSS selector, a point like `{ x, y }`, or anything with `getBoundingClientRect()`. It's read on every check, so it can move. A controller's `open({ anchor })` wins for that open.</summary>
    public Property<string?> Anchor => Property<string?>(name: "anchor");

    /// <summary>Space to keep between the arrow and the popup's corners, in pixels.</summary>
    public Property<double?> ArrowPadding => Property<double?>(name: "arrowPadding");

    /// <summary>Space to keep from the viewport edges, in pixels.</summary>
    public Property<double?> CollisionPadding => Property<double?>(name: "collisionPadding");

    /// <summary>Which side of the anchor the popup opens on. Flips to the other side when there isn't room. Which side of the trigger it opens on: below a horizontal menu, at the inline end of a vertical one.</summary>
    public Property<SideChoice?> Side => Property<SideChoice?>(name: "side");

    /// <summary>Gap between the anchor and the popup, in pixels. Gap between the trigger and it, in pixels.</summary>
    public Property<double?> SideOffset => Property<double?>(name: "sideOffset");

    /// <summary>The values UI SDK accepts for Align.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<AlignChoice>))]
    public enum AlignChoice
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

    /// <summary>The values UI SDK accepts for Side.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<SideChoice>))]
    public enum SideChoice
    {
        /// <summary>bottom</summary>
        [JsonStringEnumMemberName("bottom")]
        Bottom,

        /// <summary>end</summary>
        [JsonStringEnumMemberName("end")]
        End,

        /// <summary>left</summary>
        [JsonStringEnumMemberName("left")]
        Left,

        /// <summary>right</summary>
        [JsonStringEnumMemberName("right")]
        Right,

        /// <summary>start</summary>
        [JsonStringEnumMemberName("start")]
        Start,

        /// <summary>top</summary>
        [JsonStringEnumMemberName("top")]
        Top,
    }
}

/// <summary>Builds the server-rendered ui-navigation-menu-viewport element.</summary>
public sealed partial class NativeWebNavigationMenuViewportMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-navigation-menu-viewport");

    internal NativeWebNavigationMenuViewportMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebNavigationMenuViewportMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebNavigationMenuViewportMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebNavigationMenuViewportMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>Which side of the anchor the popup opens on. Flips to the other side when there isn't room. Which side of the trigger it opens on: below a horizontal menu, at the inline end of a vertical one.</summary>
    public NativeWebNavigationMenuViewportMarkup Side(NativeWebNavigationMenuViewportSideOption value)
    {
        Markup.Set("side", value switch
        {
            NativeWebNavigationMenuViewportSideOption.Top => "top",
            NativeWebNavigationMenuViewportSideOption.Bottom => "bottom",
            NativeWebNavigationMenuViewportSideOption.Left => "left",
            NativeWebNavigationMenuViewportSideOption.Right => "right",
            NativeWebNavigationMenuViewportSideOption.Start => "start",
            NativeWebNavigationMenuViewportSideOption.End => "end",
            _ => throw new ArgumentOutOfRangeException(nameof(value))
        });
        return this;
    }

    /// <summary>How the popup lines up with the anchor along that side. `start` and `end` follow the reading direction. How it lines up with the trigger along that side.</summary>
    public NativeWebNavigationMenuViewportMarkup Align(NativeWebNavigationMenuViewportAlignOption value)
    {
        Markup.Set("align", value switch
        {
            NativeWebNavigationMenuViewportAlignOption.Center => "center",
            NativeWebNavigationMenuViewportAlignOption.Start => "start",
            NativeWebNavigationMenuViewportAlignOption.End => "end",
            _ => throw new ArgumentOutOfRangeException(nameof(value))
        });
        return this;
    }

    /// <summary>Gap between the anchor and the popup, in pixels. Gap between the trigger and it, in pixels.</summary>
    public NativeWebNavigationMenuViewportMarkup SideOffset(double value)
    {
        Markup.Number("side-offset", value);
        return this;
    }

    /// <summary>Shift along the anchor, in pixels. Shift along the trigger, in pixels.</summary>
    public NativeWebNavigationMenuViewportMarkup AlignOffset(double value)
    {
        Markup.Number("align-offset", value);
        return this;
    }

    /// <summary>Space to keep from the viewport edges, in pixels.</summary>
    public NativeWebNavigationMenuViewportMarkup CollisionPadding(double value)
    {
        Markup.Number("collision-padding", value);
        return this;
    }

    /// <summary>Space to keep between the arrow and the popup's corners, in pixels.</summary>
    public NativeWebNavigationMenuViewportMarkup ArrowPadding(double value)
    {
        Markup.Number("arrow-padding", value);
        return this;
    }

    /// <summary>Positions the popup against this instead of its trigger: an element, a CSS selector, a point like `{ x, y }`, or anything with `getBoundingClientRect()`. It's read on every check, so it can move. A controller's `open({ anchor })` wins for that open.</summary>
    public NativeWebNavigationMenuViewportMarkup Anchor(string value)
    {
        Markup.Set("anchor", value);
        return this;
    }

    /// <summary>The id of the &lt;ui-navigation-menu&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebNavigationMenuViewportMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebNavigationMenuViewportMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }
}

/// <summary>Values for side.</summary>
public enum NativeWebNavigationMenuViewportSideOption
{
    /// <summary>top</summary>
    Top,
    /// <summary>bottom</summary>
    Bottom,
    /// <summary>left</summary>
    Left,
    /// <summary>right</summary>
    Right,
    /// <summary>start</summary>
    Start,
    /// <summary>end</summary>
    End
}

/// <summary>Values for align.</summary>
public enum NativeWebNavigationMenuViewportAlignOption
{
    /// <summary>center</summary>
    Center,
    /// <summary>start</summary>
    Start,
    /// <summary>end</summary>
    End
}
