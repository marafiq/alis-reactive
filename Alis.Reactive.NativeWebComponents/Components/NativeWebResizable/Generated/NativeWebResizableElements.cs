using System;
using System.Text.Json.Serialization;
using Alis.Reactive.Declarations;
using Alis.Reactive.ValuesAndSources;
using Alis.Reactive.Vendors;

namespace Alis.Reactive.NativeWebComponents.Components;

/// <summary>Resize, collapse, and save panel layouts with pointer and keyboard controls.</summary>
public sealed partial class NativeWebResizable : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>The controller's methods, undefined until the element connects. `getLayout()`: Each panel's size in percent, in order. `setLayout()`: Sets every panel's size at once, in percent. It's fitted to the panels' bounds and adds up to 100. Returns whether anything changed. `collapse()`: Collapses a collapsible panel, by its id or its index. Returns whether it collapsed. `expand()`: Expands a collapsed panel to the size it had before it collapsed, or its minimum. Returns whether it expanded. `resize()`: Resizes one panel, by its id or its index, like `resize("sidebar", "240px")`. Its neighbours give or take the difference. `isCollapsed()`: Whether a panel is collapsed.</summary>
    public ApiObject Api => LiveObject<ApiObject>(name: "api");

    /// <summary>The controller's methods, undefined until the element connects. `getLayout()`: Each panel's size in percent, in order. `setLayout()`: Sets every panel's size at once, in percent. It's fitted to the panels' bounds and adds up to 100. Returns whether anything changed. `collapse()`: Collapses a collapsible panel, by its id or its index. Returns whether it collapsed. `expand()`: Expands a collapsed panel to the size it had before it collapsed, or its minimum. Returns whether it expanded. `resize()`: Resizes one panel, by its id or its index, like `resize("sidebar", "240px")`. Its neighbours give or take the difference. `isCollapsed()`: Whether a panel is collapsed.</summary>
    public ReadOnly<ApiObject> ApiReference => ReadOnly<ApiObject>(name: "api");

    /// <summary>Saves the layout when an interaction completes and restores it on the next visit, under this key. Give panels an `id` so it survives changes elsewhere on the page.</summary>
    public Property<string?> AutoSaveId => Property<string?>(name: "autoSaveId");

    /// <summary>Resizes the group from anywhere. Create one with `createResizableController()`.</summary>
    public ApiObject Controller => LiveObject<ApiObject>(name: "controller", optional: true, nullable: true);

    /// <summary>Resizes the group from anywhere. Create one with `createResizableController()`.</summary>
    public Property<ApiObject?> ControllerReference => Property<ApiObject?>(name: "controller", optional: true);

    /// <summary>Logs every change to the console, with its reason and what caused it.</summary>
    public Property<bool> Debug => Property<bool>(name: "debug");

    /// <summary>The layout at first, when uncontrolled. Panels' own `defaultSize` is what a server renders, so prefer that with server rendering.</summary>
    public Property<double[]> DefaultLayout => Property<double[]>(name: "defaultLayout");

    /// <summary>Stops every handle: no drags, no keys, and handles leave the tab order.</summary>
    public Property<bool> Disabled => Property<bool>(name: "disabled");

    /// <summary>How far Shift with an arrow key moves a handle, in percent.</summary>
    public Property<double?> LargeStep => Property<double?>(name: "largeStep");

    /// <summary>Each panel's size in percent, in panel order, like `[25, 75]`. Pass it to control the group.</summary>
    public Property<double[]> Layout => Property<double[]>(name: "layout");

    /// <summary>The direction panels are laid out in. Horizontal panels sit side by side, vertical ones stack.</summary>
    public Property<OrientationChoice?> Orientation => Property<OrientationChoice?>(name: "orientation");

    /// <summary>How far an arrow key moves a handle, in percent.</summary>
    public Property<double?> Step => Property<double?>(name: "step");

    /// <summary>Where `auto-save-id` saves, instead of `localStorage`.</summary>
    public ResizableStorageObject Storage => LiveObject<ResizableStorageObject>(name: "storage", optional: true, nullable: true);

    /// <summary>Where `auto-save-id` saves, instead of `localStorage`.</summary>
    public Property<ResizableStorageObject?> StorageReference => Property<ResizableStorageObject?>(name: "storage", optional: true);

    /// <summary>Runs while the layout changes: on every frame of a drag and every key. `event.preventDefault()` keeps the layout.</summary>
    public Event<LayoutChangeEventArgs> LayoutChange => Event<LayoutChangeEventArgs>("layoutchange");

    /// <summary>Runs once an interaction that changed the layout ends: the pointer lifts, the key comes up, or a panel collapses. For saving.</summary>
    public Event<LayoutCommitEventArgs> LayoutCommit => Event<LayoutCommitEventArgs>("layoutcommit");

    /// <summary>The values UI SDK accepts for ApiSetLayoutOptionsReason.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<ApiSetLayoutOptionsReasonChoice>))]
    public enum ApiSetLayoutOptionsReasonChoice
    {
        /// <summary>collapse</summary>
        [JsonStringEnumMemberName("collapse")]
        Collapse,

        /// <summary>drag</summary>
        [JsonStringEnumMemberName("drag")]
        Drag,

        /// <summary>imperative</summary>
        [JsonStringEnumMemberName("imperative")]
        Imperative,

        /// <summary>resize</summary>
        [JsonStringEnumMemberName("resize")]
        Resize,

        /// <summary>step-key</summary>
        [JsonStringEnumMemberName("step-key")]
        StepKey,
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

    /// <summary>The ResizableChangeOptions object.</summary>
    public sealed class ResizableChangeOptionsObject : JsObject
    {
        /// <summary>The reason passed to the change callback.</summary>
        public Property<ApiSetLayoutOptionsReasonChoice?> Reason => Property<ApiSetLayoutOptionsReasonChoice?>(name: "reason", optional: true);

        /// <summary>The event behind the change, if any, passed to the change callback.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event", optional: true, nullable: true);

        /// <summary>The event behind the change, if any, passed to the change callback.</summary>
        public Property<EventObject?> EventValueReference => Property<EventObject?>(name: "event", optional: true);
    }

    /// <summary>The { getLayout: () =&gt; number[]; setLayout: (layout: number[], options?: ResizableChangeOptions | undefined) =&gt; boolean; collapse: (panel: string | number, options?: ResizableChangeOptions | undefined) =&gt; boolean; expand: (panel: string | number, options?: ResizableChangeOptions | undefined) =&gt; boolean; resize: (panel: ... object.</summary>
    public sealed class ApiObject : JsObject
    {
        /// <summary>Each panel's size in percent, in order.</summary>
        public MethodResult<double[]> GetLayout() => Method<double[]>(name: "getLayout");

        /// <summary>Sets every panel's size at once, in percent. It's fitted to the panels' bounds and adds up to 100. Returns whether anything changed.</summary>
        public MethodResult<bool> SetLayout(Arg<double[]> @layout) => Method<bool>([@layout], name: "setLayout");

        /// <summary>Sets every panel's size at once, in percent. It's fitted to the panels' bounds and adds up to 100. Returns whether anything changed.</summary>
        public MethodResult<bool> SetLayout(Arg<double[]> @layout, TypedSource<ResizableChangeOptionsObject> @options) => Method<bool>([@layout, (Arg<ResizableChangeOptionsObject>)@options], name: "setLayout");

        /// <summary>Collapses a collapsible panel, by its id or its index. Returns whether it collapsed.</summary>
        public MethodResult<bool> Collapse(Arg<NativeWebChoice<string, double>> @panel) => Method<bool>([@panel], name: "collapse");

        /// <summary>Collapses a collapsible panel, by its id or its index. Returns whether it collapsed.</summary>
        public MethodResult<bool> Collapse(Arg<NativeWebChoice<string, double>> @panel, TypedSource<ResizableChangeOptionsObject> @options) => Method<bool>([@panel, (Arg<ResizableChangeOptionsObject>)@options], name: "collapse");

        /// <summary>Expands a collapsed panel to the size it had before it collapsed, or its minimum. Returns whether it expanded.</summary>
        public MethodResult<bool> Expand(Arg<NativeWebChoice<string, double>> @panel) => Method<bool>([@panel], name: "expand");

        /// <summary>Expands a collapsed panel to the size it had before it collapsed, or its minimum. Returns whether it expanded.</summary>
        public MethodResult<bool> Expand(Arg<NativeWebChoice<string, double>> @panel, TypedSource<ResizableChangeOptionsObject> @options) => Method<bool>([@panel, (Arg<ResizableChangeOptionsObject>)@options], name: "expand");

        /// <summary>Resizes one panel, by its id or its index, like `resize("sidebar", "240px")`. Its neighbours give or take the difference.</summary>
        public MethodResult<bool> Resize(Arg<NativeWebChoice<string, double>> @panel, Arg<NativeWebChoice<double, string>> @size) => Method<bool>([@panel, @size], name: "resize");

        /// <summary>Resizes one panel, by its id or its index, like `resize("sidebar", "240px")`. Its neighbours give or take the difference.</summary>
        public MethodResult<bool> Resize(Arg<NativeWebChoice<string, double>> @panel, Arg<NativeWebChoice<double, string>> @size, TypedSource<ResizableChangeOptionsObject> @options) => Method<bool>([@panel, @size, (Arg<ResizableChangeOptionsObject>)@options], name: "resize");

        /// <summary>Whether a panel is collapsed.</summary>
        public MethodResult<bool> IsCollapsed(Arg<NativeWebChoice<string, double>> @panel) => Method<bool>([@panel], name: "isCollapsed");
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

    /// <summary>The ResizableStorage object.</summary>
    public sealed class ResizableStorageObject : JsObject
    {
        /// <summary>Accesses getItem.</summary>
        public MethodResult<string?> GetItem(Arg<string> @key) => Method<string?>([@key], name: "getItem");

        /// <summary>Accesses setItem.</summary>
        public void SetItem(Arg<string> @key, Arg<string> @value) => Method([@key, @value], name: "setItem");
    }

    /// <summary>The PointerEvent | MouseEvent | KeyboardEvent object.</summary>
    public sealed class LayoutchangeEventDetailEventObject : JsObject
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

        /// <summary>The KeyboardEvent interface's **`key`** read-only property returns the value of the key pressed by the user, taking into consideration the state of modifier keys such as Shift as well as the keyboard locale and layout.</summary>
        public ReadOnly<string> Key => ReadOnly<string>(name: "key", optional: true);
    }

    /// <summary>The values UI SDK accepts for LayoutchangeEventDetailSource.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<LayoutchangeEventDetailSourceChoice>))]
    public enum LayoutchangeEventDetailSourceChoice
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

    /// <summary>The UiChangeDetail&lt;number[], { reason: "imperative"; event?: undefined; source: ChangeSource; cancel: () =&gt; void; readonly canceled: boolean; } | { reason: "drag"; event?: PointerEvent | undefined; source: ChangeSource; cancel: () =&gt; void; readonly canceled: boolean; } | { ...; } | { ...; } | { ...; }&gt; object.</summary>
    public sealed class LayoutChangeDetail : JsObject
    {
        /// <summary>Why it changed, like `"escape-key"`.</summary>
        public Property<ApiSetLayoutOptionsReasonChoice> Reason => Property<ApiSetLayoutOptionsReasonChoice>(name: "reason");

        /// <summary>The DOM event behind it, typed by `reason`. Undefined for controllers and cascades.</summary>
        public LayoutchangeEventDetailEventObject EventValue => LiveObject<LayoutchangeEventDetailEventObject>(name: "event", optional: true, nullable: true);

        /// <summary>The DOM event behind it, typed by `reason`. Undefined for controllers and cascades.</summary>
        public Property<LayoutchangeEventDetailEventObject?> EventValueReference => Property<LayoutchangeEventDetailEventObject?>(name: "event", optional: true);

        /// <summary>How the user caused it: `"mouse"`, `"touch"`, `"pen"`, `"keyboard"`, `"virtual"` (a click with no pointer or key behind it, which may be assistive technology), `"agent"` (an AI agent's call through `@ui-sdk/core/agent`) or `"programmatic"`. For analytics and focus choices, never for behavior.</summary>
        public Property<LayoutchangeEventDetailSourceChoice> Source => Property<LayoutchangeEventDetailSourceChoice>(name: "source");

        /// <summary>Accesses value.</summary>
        public Property<double[]> Value => Property<double[]>(name: "value");
    }

    /// <summary>The values UI SDK accepts for LayoutchangeEventDetailValueReason.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<LayoutchangeEventDetailValueReasonChoice>))]
    public enum LayoutchangeEventDetailValueReasonChoice
    {
        /// <summary>imperative</summary>
        [JsonStringEnumMemberName("imperative")]
        Imperative,
    }

    /// <summary>The UiChangeEvent&lt;number[], ResizableLayoutChangeReason&gt; object.</summary>
    public sealed class LayoutChangeEventArgs : JsObject
    {
        /// <summary>The read-only **`detail`** property of the CustomEvent interface returns any data passed when initializing the event.</summary>
        public LayoutChangeDetail Detail => LiveObject<LayoutChangeDetail>(name: "detail");

        /// <summary>The read-only **`detail`** property of the CustomEvent interface returns any data passed when initializing the event.</summary>
        public ReadOnly<LayoutChangeDetail> DetailReference => ReadOnly<LayoutChangeDetail>(name: "detail");

        /// <summary>The **`defaultPrevented`** read-only property of the Event interface returns a boolean value indicating whether or not the call to Event.preventDefault() canceled the event.</summary>
        public ReadOnly<bool> DefaultPrevented => ReadOnly<bool>(name: "defaultPrevented");

        /// <summary>The **`type`** read-only property of the Event interface returns a string containing the event's type. It is set when the event is constructed and is the name commonly used to refer to the specific event, such as click, load, or error.</summary>
        public ReadOnly<string> Type => ReadOnly<string>(name: "type");

        /// <summary>The **`preventDefault()`** method of the Event interface tells the user agent that the event is being explicitly handled, so its default action, such as page scrolling, link navigation, or pasting text, should not be taken.</summary>
        public void PreventDefault() => Method(name: "preventDefault");

        /// <summary>The **`stopPropagation()`** method of the Event interface prevents further propagation of the current event in the capturing and bubbling phases. It does not, however, prevent any default behaviors from occurring; for instance, clicks on links are still processed. If you want to stop those behaviors, see the preventDefault() method. It also does not prevent propagation to other event-handlers of the current element. If you want to stop those, see stopImmediatePropagation().</summary>
        public void StopPropagation() => Method(name: "stopPropagation");
    }

    /// <summary>The UiChangeDetail&lt;number[], CommitDetails&lt;ResizableLayoutChangeReason&gt;&gt; object.</summary>
    public sealed class LayoutCommitDetail : JsObject
    {
        /// <summary>What changed the value, like `"drag"` or `"step-key"`.</summary>
        public Property<ApiSetLayoutOptionsReasonChoice> Reason => Property<ApiSetLayoutOptionsReasonChoice>(name: "reason");

        /// <summary>The DOM event that ended the interaction, or the one behind the last change when the end was another kind, like a blur after a wheel. Undefined for controllers.</summary>
        public LayoutchangeEventDetailEventObject EventValue => LiveObject<LayoutchangeEventDetailEventObject>(name: "event", optional: true, nullable: true);

        /// <summary>The DOM event that ended the interaction, or the one behind the last change when the end was another kind, like a blur after a wheel. Undefined for controllers.</summary>
        public Property<LayoutchangeEventDetailEventObject?> EventValueReference => Property<LayoutchangeEventDetailEventObject?>(name: "event", optional: true);

        /// <summary>How the user caused it, like `"mouse"` or `"keyboard"`.</summary>
        public Property<LayoutchangeEventDetailSourceChoice> Source => Property<LayoutchangeEventDetailSourceChoice>(name: "source");

        /// <summary>Accesses value.</summary>
        public Property<double[]> Value => Property<double[]>(name: "value");
    }

    /// <summary>The UiDetailedChangeEvent&lt;number[], CommitDetails&lt;ResizableLayoutChangeReason&gt;&gt; object.</summary>
    public sealed class LayoutCommitEventArgs : JsObject
    {
        /// <summary>The read-only **`detail`** property of the CustomEvent interface returns any data passed when initializing the event.</summary>
        public LayoutCommitDetail Detail => LiveObject<LayoutCommitDetail>(name: "detail");

        /// <summary>The read-only **`detail`** property of the CustomEvent interface returns any data passed when initializing the event.</summary>
        public ReadOnly<LayoutCommitDetail> DetailReference => ReadOnly<LayoutCommitDetail>(name: "detail");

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

/// <summary>Builds the server-rendered ui-resizable element.</summary>
public sealed partial class NativeWebResizableMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-resizable");

    internal NativeWebResizableMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebResizableMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebResizableMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebResizableMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>Each panel's size in percent, in panel order, like `[25, 75]`. Pass it to control the group.</summary>
    public NativeWebResizableMarkup Layout(string value)
    {
        Markup.Set("layout", value);
        return this;
    }

    /// <summary>The layout at first, when uncontrolled. Panels' own `defaultSize` is what a server renders, so prefer that with server rendering.</summary>
    public NativeWebResizableMarkup DefaultLayout(string value)
    {
        Markup.Set("default-layout", value);
        return this;
    }

    /// <summary>The direction panels are laid out in. Horizontal panels sit side by side, vertical ones stack.</summary>
    public NativeWebResizableMarkup Orientation(NativeWebResizableOrientationOption value)
    {
        Markup.Set("orientation", value switch
        {
            NativeWebResizableOrientationOption.Horizontal => "horizontal",
            NativeWebResizableOrientationOption.Vertical => "vertical",
            _ => throw new ArgumentOutOfRangeException(nameof(value))
        });
        return this;
    }

    /// <summary>Stops every handle: no drags, no keys, and handles leave the tab order.</summary>
    public NativeWebResizableMarkup Disabled(bool value)
    {
        Markup.Presence("disabled", value);
        return this;
    }

    /// <summary>How far an arrow key moves a handle, in percent.</summary>
    public NativeWebResizableMarkup Step(double value)
    {
        Markup.Number("step", value);
        return this;
    }

    /// <summary>How far Shift with an arrow key moves a handle, in percent.</summary>
    public NativeWebResizableMarkup LargeStep(double value)
    {
        Markup.Number("large-step", value);
        return this;
    }

    /// <summary>Saves the layout when an interaction completes and restores it on the next visit, under this key. Give panels an `id` so it survives changes elsewhere on the page.</summary>
    public NativeWebResizableMarkup AutoSaveId(string value)
    {
        Markup.Set("auto-save-id", value);
        return this;
    }

    /// <summary>Logs every change to the console, with its reason and what caused it.</summary>
    public NativeWebResizableMarkup Debug(bool value)
    {
        Markup.Boolean("debug", value);
        return this;
    }

    /// <summary>Appends a ui-resizable-handle in the documented composition.</summary>
    public NativeWebResizableMarkup Handle(Action<NativeWebResizableHandleMarkup> configure)
    {
        var part = new NativeWebResizableHandleMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }

    /// <summary>Appends a ui-resizable-panel in the documented composition.</summary>
    public NativeWebResizableMarkup Panel(Action<NativeWebResizablePanelMarkup> configure)
    {
        var part = new NativeWebResizablePanelMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }
}

/// <summary>Values for orientation.</summary>
public enum NativeWebResizableOrientationOption
{
    /// <summary>horizontal</summary>
    Horizontal,
    /// <summary>vertical</summary>
    Vertical
}

/// <summary>Part of `&lt;ui-resizable&gt;`.</summary>
public sealed partial class NativeWebResizableHandle : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>Stops this handle: no drags and no keys, and it leaves the tab order.</summary>
    public Property<bool> Disabled => Property<bool>(name: "disabled");
}

/// <summary>Builds the server-rendered ui-resizable-handle element.</summary>
public sealed partial class NativeWebResizableHandleMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-resizable-handle");

    internal NativeWebResizableHandleMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebResizableHandleMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebResizableHandleMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebResizableHandleMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>Stops this handle: no drags and no keys, and it leaves the tab order.</summary>
    public NativeWebResizableHandleMarkup Disabled(bool value)
    {
        Markup.Presence("disabled", value);
        return this;
    }

    /// <summary>The id of the &lt;ui-resizable&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebResizableHandleMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebResizableHandleMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }
}

/// <summary>Part of `&lt;ui-resizable&gt;`.</summary>
public sealed partial class NativeWebResizablePanel : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>The size a collapsible panel collapses to. At 0, its content leaves the tab order and the accessibility tree.</summary>
    public Property<NativeWebChoice<double, string>?> CollapsedSize => Property<NativeWebChoice<double, string>?>(name: "collapsedSize");

    /// <summary>Lets the panel collapse below its minimum to `collapsedSize`: by dragging past half the way there, with Enter or a double-click on its handle, or through the controller.</summary>
    public Property<bool> Collapsible => Property<bool>(name: "collapsible");

    /// <summary>Where the panel starts, in percent or with a unit, like `30` or `"240px"`. Without one, panels share what's left evenly. A server renders this size.</summary>
    public Property<NativeWebChoice<double, string>?> DefaultSize => Property<NativeWebChoice<double, string>?>(name: "defaultSize");

    /// <summary>Identifies the panel for the controller, `aria-controls` and saved layouts. It's the element's id. Generated when left out.</summary>
    public Property<string> Id => Property<string>(name: "id");

    /// <summary>The largest the panel gets.</summary>
    public Property<NativeWebChoice<double, string>?> MaxSize => Property<NativeWebChoice<double, string>?>(name: "maxSize");

    /// <summary>The smallest the panel gets while open.</summary>
    public Property<NativeWebChoice<double, string>?> MinSize => Property<NativeWebChoice<double, string>?>(name: "minSize");
}

/// <summary>Builds the server-rendered ui-resizable-panel element.</summary>
public sealed partial class NativeWebResizablePanelMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-resizable-panel");

    internal NativeWebResizablePanelMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebResizablePanelMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebResizablePanelMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebResizablePanelMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>Identifies the panel for the controller, `aria-controls` and saved layouts. It's the element's id. Generated when left out.</summary>
    public NativeWebResizablePanelMarkup Id(string value)
    {
        Markup.Set("id", value);
        return this;
    }

    /// <summary>Where the panel starts, in percent or with a unit, like `30` or `"240px"`. Without one, panels share what's left evenly. A server renders this size.</summary>
    public NativeWebResizablePanelMarkup DefaultSize(double value)
    {
        Markup.Number("default-size", value);
        return this;
    }

    /// <summary>Where the panel starts, in percent or with a unit, like `30` or `"240px"`. Without one, panels share what's left evenly. A server renders this size.</summary>
    public NativeWebResizablePanelMarkup DefaultSizePx(double value)
    {
        Markup.Number("default-size", value, "px");
        return this;
    }

    /// <summary>Where the panel starts, in percent or with a unit, like `30` or `"240px"`. Without one, panels share what's left evenly. A server renders this size.</summary>
    public NativeWebResizablePanelMarkup DefaultSizeRem(double value)
    {
        Markup.Number("default-size", value, "rem");
        return this;
    }

    /// <summary>Where the panel starts, in percent or with a unit, like `30` or `"240px"`. Without one, panels share what's left evenly. A server renders this size.</summary>
    public NativeWebResizablePanelMarkup DefaultSizePercent(double value)
    {
        Markup.Number("default-size", value, "%");
        return this;
    }

    /// <summary>The smallest the panel gets while open.</summary>
    public NativeWebResizablePanelMarkup MinSize(double value)
    {
        Markup.Number("min-size", value);
        return this;
    }

    /// <summary>The smallest the panel gets while open.</summary>
    public NativeWebResizablePanelMarkup MinSizePx(double value)
    {
        Markup.Number("min-size", value, "px");
        return this;
    }

    /// <summary>The smallest the panel gets while open.</summary>
    public NativeWebResizablePanelMarkup MinSizeRem(double value)
    {
        Markup.Number("min-size", value, "rem");
        return this;
    }

    /// <summary>The smallest the panel gets while open.</summary>
    public NativeWebResizablePanelMarkup MinSizePercent(double value)
    {
        Markup.Number("min-size", value, "%");
        return this;
    }

    /// <summary>The largest the panel gets.</summary>
    public NativeWebResizablePanelMarkup MaxSize(double value)
    {
        Markup.Number("max-size", value);
        return this;
    }

    /// <summary>The largest the panel gets.</summary>
    public NativeWebResizablePanelMarkup MaxSizePx(double value)
    {
        Markup.Number("max-size", value, "px");
        return this;
    }

    /// <summary>The largest the panel gets.</summary>
    public NativeWebResizablePanelMarkup MaxSizeRem(double value)
    {
        Markup.Number("max-size", value, "rem");
        return this;
    }

    /// <summary>The largest the panel gets.</summary>
    public NativeWebResizablePanelMarkup MaxSizePercent(double value)
    {
        Markup.Number("max-size", value, "%");
        return this;
    }

    /// <summary>Lets the panel collapse below its minimum to `collapsedSize`: by dragging past half the way there, with Enter or a double-click on its handle, or through the controller.</summary>
    public NativeWebResizablePanelMarkup Collapsible(bool value)
    {
        Markup.Boolean("collapsible", value);
        return this;
    }

    /// <summary>The size a collapsible panel collapses to. At 0, its content leaves the tab order and the accessibility tree.</summary>
    public NativeWebResizablePanelMarkup CollapsedSize(double value)
    {
        Markup.Number("collapsed-size", value);
        return this;
    }

    /// <summary>The size a collapsible panel collapses to. At 0, its content leaves the tab order and the accessibility tree.</summary>
    public NativeWebResizablePanelMarkup CollapsedSizePx(double value)
    {
        Markup.Number("collapsed-size", value, "px");
        return this;
    }

    /// <summary>The size a collapsible panel collapses to. At 0, its content leaves the tab order and the accessibility tree.</summary>
    public NativeWebResizablePanelMarkup CollapsedSizeRem(double value)
    {
        Markup.Number("collapsed-size", value, "rem");
        return this;
    }

    /// <summary>The size a collapsible panel collapses to. At 0, its content leaves the tab order and the accessibility tree.</summary>
    public NativeWebResizablePanelMarkup CollapsedSizePercent(double value)
    {
        Markup.Number("collapsed-size", value, "%");
        return this;
    }

    /// <summary>The id of the &lt;ui-resizable&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebResizablePanelMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebResizablePanelMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }
}
