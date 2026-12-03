using System;
using System.Text.Json.Serialization;
using Alis.Reactive.Declarations;
using Alis.Reactive.ValuesAndSources;
using Alis.Reactive.Vendors;

namespace Alis.Reactive.NativeWebComponents.Components;

/// <summary>Switch between related panels with one tab selected at a time.</summary>
public sealed partial class NativeWebTabs : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>`"automatic"` selects a tab as soon as arrow keys focus it. `"manual"` waits for Enter or Space.</summary>
    public Property<ActivationChoice?> Activation => Property<ActivationChoice?>(name: "activation");

    /// <summary>The controller's methods, undefined until the element connects. `getValue()`: The selected tab's value, or null when nothing is selected. `setValue()`: Selects a tab, or nothing with `null`. Disabled tabs never select. Returns false when canceled. `select()`: Selects a tab, the same as `setValue`. `focus()`: Moves focus to the selected tab, or the tab that holds the tab stop.</summary>
    public TabsControllerObject Api => LiveObject<TabsControllerObject>(name: "api");

    /// <summary>The controller's methods, undefined until the element connects. `getValue()`: The selected tab's value, or null when nothing is selected. `setValue()`: Selects a tab, or nothing with `null`. Disabled tabs never select. Returns false when canceled. `select()`: Selects a tab, the same as `setValue`. `focus()`: Moves focus to the selected tab, or the tab that holds the tab stop.</summary>
    public ReadOnly<TabsControllerObject> ApiReference => ReadOnly<TabsControllerObject>(name: "api");

    /// <summary>Selects tabs from anywhere. Create one with `createTabsController()`.</summary>
    public ControllerObject Controller => LiveObject<ControllerObject>(name: "controller");

    /// <summary>Selects tabs from anywhere. Create one with `createTabsController()`.</summary>
    public Property<ControllerObject> ControllerReference => Property<ControllerObject>(name: "controller");

    /// <summary>Logs every change to the console, with its reason and what caused it.</summary>
    public Property<bool> Debug => Property<bool>(name: "debug");

    /// <summary>The tab selected at first, when uncontrolled. Defaults to the first enabled tab, which never calls `valuechange`.</summary>
    public Property<string?> DefaultValue => Property<string?>(name: "defaultValue");

    /// <summary>Keeps hidden panels in the page as `hidden="until-found"`, so the browser's find in page can match their text and select their tab. Implies `keepMounted`.</summary>
    public Property<bool> HiddenUntilFound => Property<bool>(name: "hiddenUntilFound");

    /// <summary>Whether arrow keys wrap from the last tab to the first.</summary>
    public Property<bool> Loop => Property<bool>(name: "loop");

    /// <summary>Which arrow keys move between tabs: left and right, or up and down.</summary>
    public Property<OrientationChoice?> Orientation => Property<OrientationChoice?>(name: "orientation");

    /// <summary>The selected tab's value. Pass it to control the tabs. `null` selects nothing.</summary>
    public Property<string?> Value => Property<string?>(name: "value");

    /// <summary>Runs when the selection wants to change. `event.detail.reason` says why, and `event.preventDefault()` stops it.</summary>
    public Event<ValueChangeEventArgs> ValueChange => Event<ValueChangeEventArgs>("valuechange");

    /// <summary>The values UI SDK accepts for Activation.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<ActivationChoice>))]
    public enum ActivationChoice
    {
        /// <summary>automatic</summary>
        [JsonStringEnumMemberName("automatic")]
        Automatic,

        /// <summary>manual</summary>
        [JsonStringEnumMemberName("manual")]
        Manual,
    }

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

        /// <summary>item-press</summary>
        [JsonStringEnumMemberName("item-press")]
        ItemPress,

        /// <summary>item-removed</summary>
        [JsonStringEnumMemberName("item-removed")]
        ItemRemoved,

        /// <summary>list-navigation</summary>
        [JsonStringEnumMemberName("list-navigation")]
        ListNavigation,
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

    /// <summary>The TabsChangeOptions object.</summary>
    public sealed class TabsChangeOptionsObject : JsObject
    {
        /// <summary>The reason passed to the change callback.</summary>
        public Property<ApiSetValueOptionsReasonChoice?> Reason => Property<ApiSetValueOptionsReasonChoice?>(name: "reason", optional: true);

        /// <summary>The event behind the change, if any, passed to the change callback.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event", optional: true, nullable: true);

        /// <summary>The event behind the change, if any, passed to the change callback.</summary>
        public Property<EventObject?> EventValueReference => Property<EventObject?>(name: "event", optional: true);
    }

    /// <summary>The TabsController object.</summary>
    public sealed class TabsControllerObject : JsObject
    {
        /// <summary>The selected tab's value, or null when nothing is selected.</summary>
        public MethodResult<string?> GetValue() => Method<string?>(name: "getValue");

        /// <summary>Selects a tab, or nothing with `null`. Disabled tabs never select. Returns false when canceled.</summary>
        public MethodResult<bool> SetValue(Arg<string?> @value) => Method<bool>([@value], name: "setValue");

        /// <summary>Selects a tab, or nothing with `null`. Disabled tabs never select. Returns false when canceled.</summary>
        public MethodResult<bool> SetValue(Arg<string?> @value, TypedSource<TabsChangeOptionsObject> @options) => Method<bool>([@value, (Arg<TabsChangeOptionsObject>)@options], name: "setValue");

        /// <summary>Selects a tab, the same as `setValue`.</summary>
        public MethodResult<bool> Select(Arg<string> @value) => Method<bool>([@value], name: "select");

        /// <summary>Selects a tab, the same as `setValue`.</summary>
        public MethodResult<bool> Select(Arg<string> @value, TypedSource<TabsChangeOptionsObject> @options) => Method<bool>([@value, (Arg<TabsChangeOptionsObject>)@options], name: "select");

        /// <summary>Moves focus to the selected tab, or the tab that holds the tab stop.</summary>
        public void Focus() => Method(name: "focus");
    }

    /// <summary>The AlisCatalogType163 object.</summary>
    public sealed class ControllerObject : JsObject
    {
        /// <summary>Accesses getValue.</summary>
        public MethodResult<string?> GetValue() => Method<string?>(name: "getValue");

        /// <summary>Accesses setValue.</summary>
        public MethodResult<bool> SetValue(Arg<string?> @value) => Method<bool>([@value], name: "setValue");

        /// <summary>Accesses setValue.</summary>
        public MethodResult<bool> SetValue<TOptions>(Arg<string?> @value, Arg<TOptions> @options) => Method<bool>([@value, @options], name: "setValue");

        /// <summary>Accesses select.</summary>
        public MethodResult<bool> Select(Arg<string> @value) => Method<bool>([@value], name: "select");

        /// <summary>Accesses select.</summary>
        public MethodResult<bool> Select<TOptions>(Arg<string> @value, Arg<TOptions> @options) => Method<bool>([@value, @options], name: "select");

        /// <summary>Accesses focus.</summary>
        public void Focus() => Method(name: "focus");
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

    /// <summary>The UiChangeDetail&lt;string | null, { reason: "imperative"; event?: undefined; source: ChangeSource; cancel: () =&gt; void; readonly canceled: boolean; } | { reason: "find-in-page"; event?: Event | undefined; source: ChangeSource; cancel: () =&gt; void; readonly canceled: boolean; } | { ...; } | { ...; } | { ...; }&gt; object.</summary>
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
        /// <summary>item-press</summary>
        [JsonStringEnumMemberName("item-press")]
        ItemPress,
    }

    /// <summary>The UiChangeEvent&lt;string | null, TabsValueChangeReason&gt; object.</summary>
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

/// <summary>Builds the server-rendered ui-tabs element.</summary>
public sealed partial class NativeWebTabsMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-tabs");

    internal NativeWebTabsMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebTabsMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebTabsMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebTabsMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The selected tab's value. Pass it to control the tabs. `null` selects nothing.</summary>
    public NativeWebTabsMarkup Value(string value)
    {
        Markup.Set("value", value);
        return this;
    }

    /// <summary>The tab selected at first, when uncontrolled. Defaults to the first enabled tab, which never calls `valuechange`.</summary>
    public NativeWebTabsMarkup DefaultValue(string value)
    {
        Markup.Set("default-value", value);
        return this;
    }

    /// <summary>Which arrow keys move between tabs: left and right, or up and down.</summary>
    public NativeWebTabsMarkup Orientation(NativeWebTabsOrientationOption value)
    {
        Markup.Set("orientation", value switch
        {
            NativeWebTabsOrientationOption.Horizontal => "horizontal",
            NativeWebTabsOrientationOption.Vertical => "vertical",
            _ => throw new ArgumentOutOfRangeException(nameof(value))
        });
        return this;
    }

    /// <summary>`"automatic"` selects a tab as soon as arrow keys focus it. `"manual"` waits for Enter or Space.</summary>
    public NativeWebTabsMarkup Activation(NativeWebTabsActivationOption value)
    {
        Markup.Set("activation", value switch
        {
            NativeWebTabsActivationOption.Automatic => "automatic",
            NativeWebTabsActivationOption.Manual => "manual",
            _ => throw new ArgumentOutOfRangeException(nameof(value))
        });
        return this;
    }

    /// <summary>Whether arrow keys wrap from the last tab to the first.</summary>
    public NativeWebTabsMarkup Loop(bool value)
    {
        Markup.Boolean("loop", value);
        return this;
    }

    /// <summary>Keeps hidden panels in the page as `hidden="until-found"`, so the browser's find in page can match their text and select their tab. Implies `keepMounted`.</summary>
    public NativeWebTabsMarkup HiddenUntilFound(bool value)
    {
        Markup.Boolean("hidden-until-found", value);
        return this;
    }

    /// <summary>Logs every change to the console, with its reason and what caused it.</summary>
    public NativeWebTabsMarkup Debug(bool value)
    {
        Markup.Boolean("debug", value);
        return this;
    }

    /// <summary>Appends a ui-tabs-list in the documented composition.</summary>
    public NativeWebTabsMarkup List(Action<NativeWebTabsListMarkup> configure)
    {
        var part = new NativeWebTabsListMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }

    /// <summary>Appends a ui-tabs-panel in the documented composition.</summary>
    public NativeWebTabsMarkup Panel(Action<NativeWebTabsPanelMarkup> configure)
    {
        var part = new NativeWebTabsPanelMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }
}

/// <summary>Values for orientation.</summary>
public enum NativeWebTabsOrientationOption
{
    /// <summary>horizontal</summary>
    Horizontal,
    /// <summary>vertical</summary>
    Vertical
}

/// <summary>Values for activation.</summary>
public enum NativeWebTabsActivationOption
{
    /// <summary>automatic</summary>
    Automatic,
    /// <summary>manual</summary>
    Manual
}

/// <summary>Part of `&lt;ui-tabs&gt;`.</summary>
public sealed partial class NativeWebTabsIndicator : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>Whether it follows the tab under the pointer, and goes back to the selected one when the pointer leaves the list.</summary>
    public Property<bool> FollowHover => Property<bool>(name: "followHover");
}

/// <summary>Builds the server-rendered ui-tabs-indicator element.</summary>
public sealed partial class NativeWebTabsIndicatorMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-tabs-indicator");

    internal NativeWebTabsIndicatorMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebTabsIndicatorMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebTabsIndicatorMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebTabsIndicatorMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>Whether it follows the tab under the pointer, and goes back to the selected one when the pointer leaves the list.</summary>
    public NativeWebTabsIndicatorMarkup FollowHover(bool value)
    {
        Markup.Boolean("follow-hover", value);
        return this;
    }

    /// <summary>The id of the &lt;ui-tabs&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebTabsIndicatorMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebTabsIndicatorMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }
}

/// <summary>Part of `&lt;ui-tabs&gt;`.</summary>
public sealed partial class NativeWebTabsList : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-tabs-list element.</summary>
public sealed partial class NativeWebTabsListMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-tabs-list");

    internal NativeWebTabsListMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebTabsListMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebTabsListMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebTabsListMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-tabs&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebTabsListMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebTabsListMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }

    /// <summary>Appends a ui-tabs-tab in the documented composition.</summary>
    public NativeWebTabsListMarkup Tab(Action<NativeWebTabsTabMarkup> configure)
    {
        var part = new NativeWebTabsTabMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }
}

/// <summary>Part of `&lt;ui-tabs&gt;`.</summary>
public sealed partial class NativeWebTabsPanel : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>Whether the panel stays findable with `hidden="until-found"` while its tab isn't selected. Overrides the tabs'.</summary>
    public Property<bool> HiddenUntilFound => Property<bool>(name: "hiddenUntilFound");

    /// <summary>Whether the panel stays in the page, hidden, while its tab isn't selected.</summary>
    public Property<bool> KeepMounted => Property<bool>(name: "keepMounted");

    /// <summary>The value of the tab this panel belongs to.</summary>
    public Property<string?> Value => Property<string?>(name: "value");
}

/// <summary>Builds the server-rendered ui-tabs-panel element.</summary>
public sealed partial class NativeWebTabsPanelMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-tabs-panel");

    internal NativeWebTabsPanelMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebTabsPanelMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebTabsPanelMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebTabsPanelMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The value of the tab this panel belongs to.</summary>
    public NativeWebTabsPanelMarkup Value(string value)
    {
        Markup.Set("value", value);
        return this;
    }

    /// <summary>Whether the panel stays in the page, hidden, while its tab isn't selected.</summary>
    public NativeWebTabsPanelMarkup KeepMounted(bool value)
    {
        Markup.Boolean("keep-mounted", value);
        return this;
    }

    /// <summary>Whether the panel stays findable with `hidden="until-found"` while its tab isn't selected. Overrides the tabs'.</summary>
    public NativeWebTabsPanelMarkup HiddenUntilFound(bool value)
    {
        Markup.Boolean("hidden-until-found", value);
        return this;
    }

    /// <summary>The id of the &lt;ui-tabs&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebTabsPanelMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebTabsPanelMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }
}

/// <summary>A wrapper, so the tab stays a real button with its built-in behavior. It has no role, so the tab list still sees its tabs as direct children.</summary>
public sealed partial class NativeWebTabsTab : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>Keeps the tab focusable but stops it from being selected, as the tabs pattern asks.</summary>
    public Property<bool> Disabled => Property<bool>(name: "disabled");

    /// <summary>Identifies the tab and pairs it with the panel of the same value.</summary>
    public Property<string?> Value => Property<string?>(name: "value");
}

/// <summary>Builds the server-rendered ui-tabs-tab element.</summary>
public sealed partial class NativeWebTabsTabMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-tabs-tab");

    internal NativeWebTabsTabMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebTabsTabMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebTabsTabMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebTabsTabMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>Identifies the tab and pairs it with the panel of the same value.</summary>
    public NativeWebTabsTabMarkup Value(string value)
    {
        Markup.Set("value", value);
        return this;
    }

    /// <summary>Keeps the tab focusable but stops it from being selected, as the tabs pattern asks.</summary>
    public NativeWebTabsTabMarkup Disabled(bool value)
    {
        Markup.Presence("disabled", value);
        return this;
    }

    /// <summary>The id of the &lt;ui-tabs&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebTabsTabMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }
}

/// <summary>An icon inside a tab's button. Screen readers skip it.</summary>
public sealed partial class NativeWebTabsTabIcon : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>Flips the icon horizontally in right-to-left text, for icons that point a way, like arrows and chevrons. Icons that picture a thing, like a clock or a check, stay as they are.</summary>
    public Property<bool> Mirror => Property<bool>(name: "mirror");
}

/// <summary>Builds the server-rendered ui-tabs-tab-icon element.</summary>
public sealed partial class NativeWebTabsTabIconMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-tabs-tab-icon");

    internal NativeWebTabsTabIconMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebTabsTabIconMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebTabsTabIconMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebTabsTabIconMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>Flips the icon horizontally in right-to-left text, for icons that point a way, like arrows and chevrons. Icons that picture a thing, like a clock or a check, stay as they are.</summary>
    public NativeWebTabsTabIconMarkup Mirror(bool value)
    {
        Markup.Boolean("mirror", value);
        return this;
    }

    /// <summary>The id of the &lt;ui-tabs&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebTabsTabIconMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebTabsTabIconMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }
}
