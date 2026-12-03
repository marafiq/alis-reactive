using System;
using System.Text.Json.Serialization;
using Alis.Reactive.Declarations;
using Alis.Reactive.ValuesAndSources;
using Alis.Reactive.Vendors;

namespace Alis.Reactive.NativeWebComponents.Components;

/// <summary>Show a trace or a page's requests as bars on a shared time axis, with spans that expand to show what they started.</summary>
public sealed partial class NativeWebWaterfall : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>The controller's methods, undefined until the element connects. `getValue()`: The selected span's value, or `null`. `setValue()`: Selects a span, or nothing with `null`. Returns false when canceled. `getExpanded()`: The values of the expanded spans. `setExpanded()`: Expands exactly these spans. Returns false when canceled. `isExpanded()`: Whether a span is expanded. `expand()`: Expands a span. `collapse()`: Collapses a span. Focus inside it moves to its row. `toggle()`: Expands a collapsed span, or collapses an expanded one. `expandAll()`: Expands every span with children. `collapseAll()`: Collapses every span. `reveal()`: Expands a span's ancestors and focuses its row, through `highlight` when it isn't rendered. `focus()`: Focuses a span's row, or the row with the tab stop.</summary>
    public ApiObject Api => LiveObject<ApiObject>(name: "api");

    /// <summary>The controller's methods, undefined until the element connects. `getValue()`: The selected span's value, or `null`. `setValue()`: Selects a span, or nothing with `null`. Returns false when canceled. `getExpanded()`: The values of the expanded spans. `setExpanded()`: Expands exactly these spans. Returns false when canceled. `isExpanded()`: Whether a span is expanded. `expand()`: Expands a span. `collapse()`: Collapses a span. Focus inside it moves to its row. `toggle()`: Expands a collapsed span, or collapses an expanded one. `expandAll()`: Expands every span with children. `collapseAll()`: Collapses every span. `reveal()`: Expands a span's ancestors and focuses its row, through `highlight` when it isn't rendered. `focus()`: Focuses a span's row, or the row with the tab stop.</summary>
    public ReadOnly<ApiObject> ApiReference => ReadOnly<ApiObject>(name: "api");

    /// <summary>Drives the waterfall from anywhere. Create one with `createWaterfallController()`.</summary>
    public ApiObject Controller => LiveObject<ApiObject>(name: "controller", optional: true, nullable: true);

    /// <summary>Drives the waterfall from anywhere. Create one with `createWaterfallController()`.</summary>
    public Property<ApiObject?> ControllerReference => Property<ApiObject?>(name: "controller", optional: true);

    /// <summary>Logs every change to the console, with its reason and what caused it.</summary>
    public Property<bool> Debug => Property<bool>(name: "debug");

    /// <summary>The spans expanded at first, when uncontrolled.</summary>
    public Property<string[]?> DefaultExpanded => Property<string[]?>(name: "defaultExpanded");

    /// <summary>The span selected at first, when uncontrolled.</summary>
    public Property<string?> DefaultValue => Property<string?>(name: "defaultValue");

    /// <summary>The expanded spans' values.</summary>
    public Property<string[]> Expanded => Property<string[]>(name: "expanded");

    /// <summary>How times read: `Intl.NumberFormat` options for milliseconds, or a function of them.</summary>
    public NumberFormatOptionsObject FormatNumberFormatOptionsObject => LiveObject<NumberFormatOptionsObject>(name: "format", optional: true, nullable: true);

    /// <summary>How times read: `Intl.NumberFormat` options for milliseconds, or a function of them.</summary>
    public Property<NumberFormatOptionsObject?> FormatNumberFormatOptionsObjectReference => Property<NumberFormatOptionsObject?>(name: "format", optional: true);

    /// <summary>How times read: `Intl.NumberFormat` options for milliseconds, or a function of them.</summary>
    public Callback<FormatCallbackArguments, string> FormatCallback => Callback<FormatCallbackArguments, string>(name: "format", optional: true);

    /// <summary>What screen readers hear for a span's bar.</summary>
    public Callback<GetBarLabelArguments, string> GetBarLabel => Callback<GetBarLabelArguments, string>(name: "getBarLabel", optional: true);

    /// <summary>The spans. Without rows of its own, the waterfall renders a row for each.</summary>
    public LiveObjects<WaterfallDataItemObject> Items => LiveObjects<WaterfallDataItemObject>(name: "items");

    /// <summary>The spans. Without rows of its own, the waterfall renders a row for each.</summary>
    public Property<WaterfallDataItemData[]> ItemsData => Property<WaterfallDataItemData[]>(name: "items");

    /// <summary>The spans. Without rows of its own, the waterfall renders a row for each.</summary>
    public Property<WaterfallDataItemObject[]> ItemsReference => Property<WaterfallDataItemObject[]>(name: "items");

    /// <summary>The locale times are formatted in. Defaults to the page's `lang`, or the browser's language without one, once the page is interactive. Server markup uses English until then, so it never disagrees with the client.</summary>
    public Property<string?> Locale => Property<string?>(name: "locale");

    /// <summary>The stretch of time the axis shows, as `[start, end]` in milliseconds.</summary>
    public RangeObject Range => LiveObject<RangeObject>(name: "range", optional: true, nullable: true);

    /// <summary>The stretch of time the axis shows, as `[start, end]` in milliseconds.</summary>
    public Property<NativeWebPair<double, double>?> RangeData => Property<NativeWebPair<double, double>?>(name: "range", optional: true);

    /// <summary>The stretch of time the axis shows, as `[start, end]` in milliseconds.</summary>
    public Property<RangeObject?> RangeReference => Property<RangeObject?>(name: "range", optional: true);

    /// <summary>The selected span's value, or `null`.</summary>
    public Property<string?> Value => Property<string?>(name: "value");

    /// <summary>Runs when spans want to expand or collapse. `event.detail.reason` says why, and `event.preventDefault()` stops it.</summary>
    public Event<ExpandedChangeEventArgs> ExpandedChange => Event<ExpandedChangeEventArgs>("expandedchange");

    /// <summary>Runs when the keyboard moves focus to a row, with its place among the rows that show, from 0. A waterfall that renders only the rows in view scrolls that row into view here, so it can take focus once it renders.</summary>
    public Event<HighlightEventArgs> Highlight => Event<HighlightEventArgs>("highlight");

    /// <summary>Runs when the selection wants to change. `event.detail.reason` says why, and `event.preventDefault()` stops it.</summary>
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

    /// <summary>The WaterfallChangeOptions&lt;WaterfallValueChangeReason&gt; object.</summary>
    public sealed class WaterfallChangeOptionsObject : JsObject
    {
        /// <summary>The reason passed to the change callback.</summary>
        public Property<ApiSetValueOptionsReasonChoice?> Reason => Property<ApiSetValueOptionsReasonChoice?>(name: "reason", optional: true);

        /// <summary>The event behind the change, if any, passed to the change callback.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event", optional: true, nullable: true);

        /// <summary>The event behind the change, if any, passed to the change callback.</summary>
        public Property<EventObject?> EventValueReference => Property<EventObject?>(name: "event", optional: true);
    }

    /// <summary>The values UI SDK accepts for ApiSetExpandedOptionsReason.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<ApiSetExpandedOptionsReasonChoice>))]
    public enum ApiSetExpandedOptionsReasonChoice
    {
        /// <summary>imperative</summary>
        [JsonStringEnumMemberName("imperative")]
        Imperative,

        /// <summary>list-navigation</summary>
        [JsonStringEnumMemberName("list-navigation")]
        ListNavigation,

        /// <summary>trigger-press</summary>
        [JsonStringEnumMemberName("trigger-press")]
        TriggerPress,
    }

    /// <summary>The WaterfallChangeOptions&lt;WaterfallExpandedChangeReason&gt; object.</summary>
    public sealed class WaterfallChangeOptionsObjectType : JsObject
    {
        /// <summary>The reason passed to the change callback.</summary>
        public Property<ApiSetExpandedOptionsReasonChoice?> Reason => Property<ApiSetExpandedOptionsReasonChoice?>(name: "reason", optional: true);

        /// <summary>The event behind the change, if any, passed to the change callback.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event", optional: true, nullable: true);

        /// <summary>The event behind the change, if any, passed to the change callback.</summary>
        public Property<EventObject?> EventValueReference => Property<EventObject?>(name: "event", optional: true);
    }

    /// <summary>The { getValue: () =&gt; string | null; setValue: (value: string | null, options?: WaterfallChangeOptions&lt;WaterfallValueChangeReason&gt; | undefined) =&gt; boolean; ... 9 more ...; focus: (value?: string | undefined) =&gt; void; } object.</summary>
    public sealed class ApiObject : JsObject
    {
        /// <summary>The selected span's value, or `null`.</summary>
        public MethodResult<string?> GetValue() => Method<string?>(name: "getValue");

        /// <summary>Selects a span, or nothing with `null`. Returns false when canceled.</summary>
        public MethodResult<bool> SetValue(Arg<string?> @value) => Method<bool>([@value], name: "setValue");

        /// <summary>Selects a span, or nothing with `null`. Returns false when canceled.</summary>
        public MethodResult<bool> SetValue(Arg<string?> @value, TypedSource<WaterfallChangeOptionsObject> @options) => Method<bool>([@value, (Arg<WaterfallChangeOptionsObject>)@options], name: "setValue");

        /// <summary>The values of the expanded spans.</summary>
        public MethodResult<string[]> GetExpanded() => Method<string[]>(name: "getExpanded");

        /// <summary>Expands exactly these spans. Returns false when canceled.</summary>
        public MethodResult<bool> SetExpanded(Arg<string[]> @expanded) => Method<bool>([@expanded], name: "setExpanded");

        /// <summary>Expands exactly these spans. Returns false when canceled.</summary>
        public MethodResult<bool> SetExpanded(Arg<string[]> @expanded, TypedSource<WaterfallChangeOptionsObjectType> @options) => Method<bool>([@expanded, (Arg<WaterfallChangeOptionsObjectType>)@options], name: "setExpanded");

        /// <summary>Whether a span is expanded.</summary>
        public MethodResult<bool> IsExpanded(Arg<string> @value) => Method<bool>([@value], name: "isExpanded");

        /// <summary>Expands a span.</summary>
        public MethodResult<bool> Expand(Arg<string> @value) => Method<bool>([@value], name: "expand");

        /// <summary>Expands a span.</summary>
        public MethodResult<bool> Expand(Arg<string> @value, TypedSource<WaterfallChangeOptionsObjectType> @options) => Method<bool>([@value, (Arg<WaterfallChangeOptionsObjectType>)@options], name: "expand");

        /// <summary>Collapses a span. Focus inside it moves to its row.</summary>
        public MethodResult<bool> Collapse(Arg<string> @value) => Method<bool>([@value], name: "collapse");

        /// <summary>Collapses a span. Focus inside it moves to its row.</summary>
        public MethodResult<bool> Collapse(Arg<string> @value, TypedSource<WaterfallChangeOptionsObjectType> @options) => Method<bool>([@value, (Arg<WaterfallChangeOptionsObjectType>)@options], name: "collapse");

        /// <summary>Expands a collapsed span, or collapses an expanded one.</summary>
        public MethodResult<bool> Toggle(Arg<string> @value) => Method<bool>([@value], name: "toggle");

        /// <summary>Expands a collapsed span, or collapses an expanded one.</summary>
        public MethodResult<bool> Toggle(Arg<string> @value, TypedSource<WaterfallChangeOptionsObjectType> @options) => Method<bool>([@value, (Arg<WaterfallChangeOptionsObjectType>)@options], name: "toggle");

        /// <summary>Expands every span with children.</summary>
        public MethodResult<bool> ExpandAll() => Method<bool>(name: "expandAll");

        /// <summary>Expands every span with children.</summary>
        public MethodResult<bool> ExpandAll(TypedSource<WaterfallChangeOptionsObjectType> @options) => Method<bool>([(Arg<WaterfallChangeOptionsObjectType>)@options], name: "expandAll");

        /// <summary>Collapses every span.</summary>
        public MethodResult<bool> CollapseAll() => Method<bool>(name: "collapseAll");

        /// <summary>Collapses every span.</summary>
        public MethodResult<bool> CollapseAll(TypedSource<WaterfallChangeOptionsObjectType> @options) => Method<bool>([(Arg<WaterfallChangeOptionsObjectType>)@options], name: "collapseAll");

        /// <summary>Expands a span's ancestors and focuses its row, through `onHighlight` when it isn't rendered.</summary>
        public void Reveal(Arg<string> @value) => Method([@value], name: "reveal");

        /// <summary>Focuses a span's row, or the row with the tab stop.</summary>
        public void Focus() => Method(name: "focus");

        /// <summary>Focuses a span's row, or the row with the tab stop.</summary>
        public void Focus(Arg<string> @value) => Method([@value], name: "focus");
    }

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

    /// <summary>Data accepted by GetBarLabelItemChildrenEntry.</summary>
    public sealed record WaterfallDataItemData
    {
        /// <summary>Identifies the span. Unique in the waterfall.</summary>
        [JsonPropertyName("value")]
        public required string Value { get; init; }

        /// <summary>What its row shows, and what typeahead matches.</summary>
        [JsonPropertyName("label")]
        public required string Label { get; init; }

        /// <summary>When it starts, in milliseconds, on the same clock as every other span.</summary>
        [JsonPropertyName("start")]
        public required double Start { get; init; }

        /// <summary>How long it lasts, in milliseconds.</summary>
        [JsonPropertyName("duration")]
        public required double Duration { get; init; }

        /// <summary>The spans it started. Leave it out for a span with none.</summary>
        [JsonPropertyName("children")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public WaterfallDataItemData[]? Children { get; init; }
    }

    /// <summary>The WaterfallDataItem object.</summary>
    public sealed class WaterfallDataItemObject : JsObject
    {
        /// <summary>Identifies the span. Unique in the waterfall.</summary>
        public Property<string> Value => Property<string>(name: "value");

        /// <summary>What its row shows, and what typeahead matches.</summary>
        public Property<string> Label => Property<string>(name: "label");

        /// <summary>When it starts, in milliseconds, on the same clock as every other span.</summary>
        public Property<double> Start => Property<double>(name: "start");

        /// <summary>How long it lasts, in milliseconds.</summary>
        public Property<double> Duration => Property<double>(name: "duration");

        /// <summary>The spans it started. Leave it out for a span with none.</summary>
        public LiveObjects<WaterfallDataItemObject> Children => LiveObjects<WaterfallDataItemObject>(name: "children", optional: true, nullable: true);

        /// <summary>The spans it started. Leave it out for a span with none.</summary>
        public Property<WaterfallDataItemData[]?> ChildrenData => Property<WaterfallDataItemData[]?>(name: "children", optional: true);

        /// <summary>The spans it started. Leave it out for a span with none.</summary>
        public Property<WaterfallDataItemObject[]?> ChildrenReference => Property<WaterfallDataItemObject[]?>(name: "children", optional: true);
    }

    /// <summary>The { start: string; duration: string; } object.</summary>
    public sealed class GetBarLabelDetailsStartDurationObject : JsObject
    {
        /// <summary>Accesses start.</summary>
        public Property<string> Start => Property<string>(name: "start");

        /// <summary>Accesses duration.</summary>
        public Property<string> Duration => Property<string>(name: "duration");
    }

    /// <summary>Arguments passed to getBarLabel.</summary>
    public sealed class GetBarLabelArguments : JsObject
    {
        /// <summary>item</summary>
        public ReadOnly<WaterfallDataItemObject> Item => Argument<WaterfallDataItemObject>(0);

        /// <summary>details</summary>
        public ReadOnly<GetBarLabelDetailsStartDurationObject> Details => Argument<GetBarLabelDetailsStartDurationObject>(1);
    }

    /// <summary>The [number, number] object.</summary>
    public sealed class RangeObject : JsObject
    {
        /// <summary>Accesses length.</summary>
        public Property<double> Length => Property<double>(name: "length");
    }

    /// <summary>The MouseEvent | KeyboardEvent | TouchEvent object.</summary>
    public sealed class ExpandedchangeEventDetailEventObject : JsObject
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

    /// <summary>The values UI SDK accepts for ExpandedchangeEventDetailSource.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<ExpandedchangeEventDetailSourceChoice>))]
    public enum ExpandedchangeEventDetailSourceChoice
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

    /// <summary>The UiChangeDetail&lt;string[], { reason: "trigger-press"; event?: MouseEvent | KeyboardEvent | TouchEvent | undefined; source: ChangeSource; cancel: () =&gt; void; readonly canceled: boolean; } | { ...; } | { ...; }&gt; object.</summary>
    public sealed class ExpandedChangeDetail : JsObject
    {
        /// <summary>Why it changed, like `"escape-key"`.</summary>
        public Property<ApiSetExpandedOptionsReasonChoice> Reason => Property<ApiSetExpandedOptionsReasonChoice>(name: "reason");

        /// <summary>The DOM event behind it, typed by `reason`. Undefined for controllers and cascades.</summary>
        public ExpandedchangeEventDetailEventObject EventValue => LiveObject<ExpandedchangeEventDetailEventObject>(name: "event", optional: true, nullable: true);

        /// <summary>The DOM event behind it, typed by `reason`. Undefined for controllers and cascades.</summary>
        public Property<ExpandedchangeEventDetailEventObject?> EventValueReference => Property<ExpandedchangeEventDetailEventObject?>(name: "event", optional: true);

        /// <summary>How the user caused it: `"mouse"`, `"touch"`, `"pen"`, `"keyboard"`, `"virtual"` (a click with no pointer or key behind it, which may be assistive technology), `"agent"` (an AI agent's call through `@ui-sdk/core/agent`) or `"programmatic"`. For analytics and focus choices, never for behavior.</summary>
        public Property<ExpandedchangeEventDetailSourceChoice> Source => Property<ExpandedchangeEventDetailSourceChoice>(name: "source");

        /// <summary>Accesses value.</summary>
        public Property<string[]> Value => Property<string[]>(name: "value");
    }

    /// <summary>The values UI SDK accepts for ExpandedchangeEventDetailValueReason.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<ExpandedchangeEventDetailValueReasonChoice>))]
    public enum ExpandedchangeEventDetailValueReasonChoice
    {
        /// <summary>trigger-press</summary>
        [JsonStringEnumMemberName("trigger-press")]
        TriggerPress,
    }

    /// <summary>The UiChangeEvent&lt;string[], WaterfallExpandedChangeReason&gt; object.</summary>
    public sealed class ExpandedChangeEventArgs : JsObject
    {
        /// <summary>The read-only **`detail`** property of the CustomEvent interface returns any data passed when initializing the event.</summary>
        public ExpandedChangeDetail Detail => LiveObject<ExpandedChangeDetail>(name: "detail");

        /// <summary>The read-only **`detail`** property of the CustomEvent interface returns any data passed when initializing the event.</summary>
        public ReadOnly<ExpandedChangeDetail> DetailReference => ReadOnly<ExpandedChangeDetail>(name: "detail");

        /// <summary>The **`defaultPrevented`** read-only property of the Event interface returns a boolean value indicating whether or not the call to Event.preventDefault() canceled the event.</summary>
        public ReadOnly<bool> DefaultPrevented => ReadOnly<bool>(name: "defaultPrevented");

        /// <summary>The **`type`** read-only property of the Event interface returns a string containing the event's type. It is set when the event is constructed and is the name commonly used to refer to the specific event, such as click, load, or error.</summary>
        public ReadOnly<string> Type => ReadOnly<string>(name: "type");

        /// <summary>The **`preventDefault()`** method of the Event interface tells the user agent that the event is being explicitly handled, so its default action, such as page scrolling, link navigation, or pasting text, should not be taken.</summary>
        public void PreventDefault() => Method(name: "preventDefault");

        /// <summary>The **`stopPropagation()`** method of the Event interface prevents further propagation of the current event in the capturing and bubbling phases. It does not, however, prevent any default behaviors from occurring; for instance, clicks on links are still processed. If you want to stop those behaviors, see the preventDefault() method. It also does not prevent propagation to other event-handlers of the current element. If you want to stop those, see stopImmediatePropagation().</summary>
        public void StopPropagation() => Method(name: "stopPropagation");
    }

    /// <summary>The { value: string; index: number; event?: Event | undefined; } object.</summary>
    public sealed class HighlightDetail : JsObject
    {
        /// <summary>Accesses value.</summary>
        public Property<string> Value => Property<string>(name: "value");

        /// <summary>Accesses index.</summary>
        public Property<double> Index => Property<double>(name: "index");

        /// <summary>Accesses event.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event", optional: true, nullable: true);

        /// <summary>Accesses event.</summary>
        public Property<EventObject?> EventValueReference => Property<EventObject?>(name: "event", optional: true);
    }

    /// <summary>The CustomEvent&lt;{ value: string; index: number; event?: Event | undefined; }&gt; object.</summary>
    public sealed class HighlightEventArgs : JsObject
    {
        /// <summary>The read-only **`detail`** property of the CustomEvent interface returns any data passed when initializing the event.</summary>
        public HighlightDetail Detail => LiveObject<HighlightDetail>(name: "detail");

        /// <summary>The read-only **`detail`** property of the CustomEvent interface returns any data passed when initializing the event.</summary>
        public ReadOnly<HighlightDetail> DetailReference => ReadOnly<HighlightDetail>(name: "detail");

        /// <summary>The **`defaultPrevented`** read-only property of the Event interface returns a boolean value indicating whether or not the call to Event.preventDefault() canceled the event.</summary>
        public ReadOnly<bool> DefaultPrevented => ReadOnly<bool>(name: "defaultPrevented");

        /// <summary>The **`type`** read-only property of the Event interface returns a string containing the event's type. It is set when the event is constructed and is the name commonly used to refer to the specific event, such as click, load, or error.</summary>
        public ReadOnly<string> Type => ReadOnly<string>(name: "type");

        /// <summary>The **`preventDefault()`** method of the Event interface tells the user agent that the event is being explicitly handled, so its default action, such as page scrolling, link navigation, or pasting text, should not be taken.</summary>
        public void PreventDefault() => Method(name: "preventDefault");

        /// <summary>The **`stopPropagation()`** method of the Event interface prevents further propagation of the current event in the capturing and bubbling phases. It does not, however, prevent any default behaviors from occurring; for instance, clicks on links are still processed. If you want to stop those behaviors, see the preventDefault() method. It also does not prevent propagation to other event-handlers of the current element. If you want to stop those, see stopImmediatePropagation().</summary>
        public void StopPropagation() => Method(name: "stopPropagation");
    }

    /// <summary>The MouseEvent | KeyboardEvent object.</summary>
    public sealed class ValuechangeEventDetailEventObject : JsObject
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

    /// <summary>The UiChangeDetail&lt;string | null, { reason: "imperative"; event?: undefined; source: ChangeSource; cancel: () =&gt; void; readonly canceled: boolean; } | { reason: "item-press"; event?: MouseEvent | KeyboardEvent | undefined; source: ChangeSource; cancel: () =&gt; void; readonly canceled: boolean; }&gt; object.</summary>
    public sealed class ValueChangeDetail : JsObject
    {
        /// <summary>Why it changed, like `"escape-key"`.</summary>
        public Property<ApiSetValueOptionsReasonChoice> Reason => Property<ApiSetValueOptionsReasonChoice>(name: "reason");

        /// <summary>The DOM event behind it, typed by `reason`. Undefined for controllers and cascades.</summary>
        public ValuechangeEventDetailEventObject EventValue => LiveObject<ValuechangeEventDetailEventObject>(name: "event", optional: true, nullable: true);

        /// <summary>The DOM event behind it, typed by `reason`. Undefined for controllers and cascades.</summary>
        public Property<ValuechangeEventDetailEventObject?> EventValueReference => Property<ValuechangeEventDetailEventObject?>(name: "event", optional: true);

        /// <summary>How the user caused it: `"mouse"`, `"touch"`, `"pen"`, `"keyboard"`, `"virtual"` (a click with no pointer or key behind it, which may be assistive technology), `"agent"` (an AI agent's call through `@ui-sdk/core/agent`) or `"programmatic"`. For analytics and focus choices, never for behavior.</summary>
        public Property<ExpandedchangeEventDetailSourceChoice> Source => Property<ExpandedchangeEventDetailSourceChoice>(name: "source");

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

    /// <summary>The UiChangeEvent&lt;string | null, WaterfallValueChangeReason&gt; object.</summary>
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

/// <summary>Builds the server-rendered ui-waterfall element.</summary>
public sealed partial class NativeWebWaterfallMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-waterfall");

    internal NativeWebWaterfallMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebWaterfallMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebWaterfallMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebWaterfallMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The selected span's value. Pass it to control the selection. `null` selects nothing.</summary>
    public NativeWebWaterfallMarkup Value(string value)
    {
        Markup.Set("value", value);
        return this;
    }

    /// <summary>The span selected at first, when uncontrolled.</summary>
    public NativeWebWaterfallMarkup DefaultValue(string value)
    {
        Markup.Set("default-value", value);
        return this;
    }

    /// <summary>The expanded spans' values. Pass it to control which spans show their children. In the attribute, separate values with commas.</summary>
    public NativeWebWaterfallMarkup Expanded(string value)
    {
        Markup.Set("expanded", value);
        return this;
    }

    /// <summary>The spans expanded at first, when uncontrolled. In the attribute, separate values with commas.</summary>
    public NativeWebWaterfallMarkup DefaultExpanded(string value)
    {
        Markup.Set("default-expanded", value);
        return this;
    }

    /// <summary>The locale times are formatted in. Defaults to the page's `lang`, or the browser's language without one, once the page is interactive. Server markup uses English until then, so it never disagrees with the client.</summary>
    public NativeWebWaterfallMarkup Locale(string value)
    {
        Markup.Set("locale", value);
        return this;
    }

    /// <summary>Logs every change to the console, with its reason and what caused it.</summary>
    public NativeWebWaterfallMarkup Debug(bool value)
    {
        Markup.Boolean("debug", value);
        return this;
    }

    /// <summary>Appends a ui-waterfall-header-row in the documented composition.</summary>
    public NativeWebWaterfallMarkup HeaderRow(Action<NativeWebWaterfallHeaderRowMarkup> configure)
    {
        var part = new NativeWebWaterfallHeaderRowMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }

    /// <summary>Appends a ui-waterfall-row in the documented composition.</summary>
    public NativeWebWaterfallMarkup Row(Action<NativeWebWaterfallRowMarkup> configure)
    {
        var part = new NativeWebWaterfallRowMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }
}

/// <summary>Part of `&lt;ui-waterfall&gt;`.</summary>
public sealed partial class NativeWebWaterfallAxis : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>The most ticks the axis shows. Ticks fall on round times, so it may show fewer.</summary>
    public Property<double?> MaxTicks => Property<double?>(name: "maxTicks");
}

/// <summary>Builds the server-rendered ui-waterfall-axis element.</summary>
public sealed partial class NativeWebWaterfallAxisMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-waterfall-axis");

    internal NativeWebWaterfallAxisMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebWaterfallAxisMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebWaterfallAxisMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebWaterfallAxisMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The most ticks the axis shows. Ticks fall on round times, so it may show fewer.</summary>
    public NativeWebWaterfallAxisMarkup MaxTicks(double value)
    {
        Markup.Number("max-ticks", value);
        return this;
    }

    /// <summary>The id of the &lt;ui-waterfall&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebWaterfallAxisMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebWaterfallAxisMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }

    /// <summary>Appends a ui-waterfall-tick in the documented composition.</summary>
    public NativeWebWaterfallAxisMarkup Tick(Action<NativeWebWaterfallTickMarkup> configure)
    {
        var part = new NativeWebWaterfallTickMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }
}

/// <summary>Part of `&lt;ui-waterfall&gt;`.</summary>
public sealed partial class NativeWebWaterfallBar : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-waterfall-bar element.</summary>
public sealed partial class NativeWebWaterfallBarMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-waterfall-bar");

    internal NativeWebWaterfallBarMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebWaterfallBarMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebWaterfallBarMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebWaterfallBarMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-waterfall&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebWaterfallBarMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebWaterfallBarMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }
}

/// <summary>Part of `&lt;ui-waterfall&gt;`.</summary>
public sealed partial class NativeWebWaterfallCell : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-waterfall-cell element.</summary>
public sealed partial class NativeWebWaterfallCellMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-waterfall-cell");

    internal NativeWebWaterfallCellMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebWaterfallCellMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebWaterfallCellMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebWaterfallCellMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-waterfall&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebWaterfallCellMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebWaterfallCellMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }
}

/// <summary>Part of `&lt;ui-waterfall&gt;`.</summary>
public sealed partial class NativeWebWaterfallColumnHeader : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-waterfall-column-header element.</summary>
public sealed partial class NativeWebWaterfallColumnHeaderMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-waterfall-column-header");

    internal NativeWebWaterfallColumnHeaderMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebWaterfallColumnHeaderMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebWaterfallColumnHeaderMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebWaterfallColumnHeaderMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-waterfall&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebWaterfallColumnHeaderMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebWaterfallColumnHeaderMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }

    /// <summary>Appends a ui-waterfall-axis in the documented composition.</summary>
    public NativeWebWaterfallColumnHeaderMarkup Axis(Action<NativeWebWaterfallAxisMarkup> configure)
    {
        var part = new NativeWebWaterfallAxisMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }

    /// <summary>Appends a ui-waterfall-mark in the documented composition.</summary>
    public NativeWebWaterfallColumnHeaderMarkup Mark(Action<NativeWebWaterfallMarkMarkup> configure)
    {
        var part = new NativeWebWaterfallMarkMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }
}

/// <summary>Part of `&lt;ui-waterfall&gt;`.</summary>
public sealed partial class NativeWebWaterfallHeaderRow : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-waterfall-header-row element.</summary>
public sealed partial class NativeWebWaterfallHeaderRowMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-waterfall-header-row");

    internal NativeWebWaterfallHeaderRowMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebWaterfallHeaderRowMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebWaterfallHeaderRowMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebWaterfallHeaderRowMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-waterfall&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebWaterfallHeaderRowMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebWaterfallHeaderRowMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }

    /// <summary>Appends a ui-waterfall-column-header in the documented composition.</summary>
    public NativeWebWaterfallHeaderRowMarkup ColumnHeader(Action<NativeWebWaterfallColumnHeaderMarkup> configure)
    {
        var part = new NativeWebWaterfallColumnHeaderMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }
}

/// <summary>Part of `&lt;ui-waterfall&gt;`.</summary>
public sealed partial class NativeWebWaterfallIndicator : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-waterfall-indicator element.</summary>
public sealed partial class NativeWebWaterfallIndicatorMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-waterfall-indicator");

    internal NativeWebWaterfallIndicatorMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebWaterfallIndicatorMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebWaterfallIndicatorMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebWaterfallIndicatorMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-waterfall&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebWaterfallIndicatorMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebWaterfallIndicatorMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }
}

/// <summary>Part of `&lt;ui-waterfall&gt;`.</summary>
public sealed partial class NativeWebWaterfallMark : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>The moment it marks, in milliseconds.</summary>
    public Property<double?> Time => Property<double?>(name: "time");
}

/// <summary>Builds the server-rendered ui-waterfall-mark element.</summary>
public sealed partial class NativeWebWaterfallMarkMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-waterfall-mark");

    internal NativeWebWaterfallMarkMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebWaterfallMarkMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebWaterfallMarkMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebWaterfallMarkMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The moment it marks, in milliseconds.</summary>
    public NativeWebWaterfallMarkMarkup Time(double value)
    {
        Markup.Number("time", value);
        return this;
    }

    /// <summary>The id of the &lt;ui-waterfall&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebWaterfallMarkMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebWaterfallMarkMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }
}

/// <summary>Part of `&lt;ui-waterfall&gt;`.</summary>
public sealed partial class NativeWebWaterfallRow : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>The value of the span the row shows.</summary>
    public Property<string?> Value => Property<string?>(name: "value");
}

/// <summary>Builds the server-rendered ui-waterfall-row element.</summary>
public sealed partial class NativeWebWaterfallRowMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-waterfall-row");

    internal NativeWebWaterfallRowMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebWaterfallRowMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebWaterfallRowMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebWaterfallRowMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The value of the span the row shows.</summary>
    public NativeWebWaterfallRowMarkup Value(string value)
    {
        Markup.Set("value", value);
        return this;
    }

    /// <summary>The id of the &lt;ui-waterfall&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebWaterfallRowMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebWaterfallRowMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }

    /// <summary>Appends a ui-waterfall-bar in the documented composition.</summary>
    public NativeWebWaterfallRowMarkup Bar(Action<NativeWebWaterfallBarMarkup> configure)
    {
        var part = new NativeWebWaterfallBarMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }

    /// <summary>Appends a ui-waterfall-cell in the documented composition.</summary>
    public NativeWebWaterfallRowMarkup Cell(Action<NativeWebWaterfallCellMarkup> configure)
    {
        var part = new NativeWebWaterfallCellMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }

    /// <summary>Appends a ui-waterfall-row-header in the documented composition.</summary>
    public NativeWebWaterfallRowMarkup RowHeader(Action<NativeWebWaterfallRowHeaderMarkup> configure)
    {
        var part = new NativeWebWaterfallRowHeaderMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }
}

/// <summary>Part of `&lt;ui-waterfall&gt;`.</summary>
public sealed partial class NativeWebWaterfallRowHeader : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-waterfall-row-header element.</summary>
public sealed partial class NativeWebWaterfallRowHeaderMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-waterfall-row-header");

    internal NativeWebWaterfallRowHeaderMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebWaterfallRowHeaderMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebWaterfallRowHeaderMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebWaterfallRowHeaderMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-waterfall&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebWaterfallRowHeaderMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebWaterfallRowHeaderMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }

    /// <summary>Appends a ui-waterfall-indicator in the documented composition.</summary>
    public NativeWebWaterfallRowHeaderMarkup Indicator(Action<NativeWebWaterfallIndicatorMarkup> configure)
    {
        var part = new NativeWebWaterfallIndicatorMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }
}

/// <summary>Part of `&lt;ui-waterfall&gt;`.</summary>
public sealed partial class NativeWebWaterfallTick : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>The moment it marks, in milliseconds.</summary>
    public Property<double?> Time => Property<double?>(name: "time");
}

/// <summary>Builds the server-rendered ui-waterfall-tick element.</summary>
public sealed partial class NativeWebWaterfallTickMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-waterfall-tick");

    internal NativeWebWaterfallTickMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebWaterfallTickMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebWaterfallTickMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebWaterfallTickMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The moment it marks, in milliseconds.</summary>
    public NativeWebWaterfallTickMarkup Time(double value)
    {
        Markup.Number("time", value);
        return this;
    }

    /// <summary>The id of the &lt;ui-waterfall&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebWaterfallTickMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebWaterfallTickMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }
}
