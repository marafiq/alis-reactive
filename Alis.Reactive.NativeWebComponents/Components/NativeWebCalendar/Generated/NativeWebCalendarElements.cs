using System;
using System.Text.Json.Serialization;
using Alis.Reactive.Declarations;
using Alis.Reactive.ValuesAndSources;
using Alis.Reactive.Vendors;

namespace Alis.Reactive.NativeWebComponents.Components;

/// <summary>Choose one date, several dates, or a range from a month grid.</summary>
public sealed partial class NativeWebCalendar : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>Whether a range may hold unavailable dates, like a stay over a booked night.</summary>
    public Property<bool> AllowUnavailable => Property<bool>(name: "allowUnavailable");

    /// <summary>The controller's methods, undefined until the element connects. `getValue()`: The selected value: an ISO date, a list of them, or a `[start, end]` range. `setValue()`: Selects a value. Returns false when canceled, unchanged, disabled, read-only, or holding a date people can't pick, like one past `max`. `getMonth()`: The first month shown, like `"2026-10"`. `setMonth()`: Shows a month first. Returns false when canceled or unchanged. `previous()`: Shows the months before, as the Previous part does. `next()`: Shows the months after, as the Next part does. `focus()`: Focuses a date, turning the months to show it, or the date with the tab stop.</summary>
    public ApiObject Api => LiveObject<ApiObject>(name: "api");

    /// <summary>The controller's methods, undefined until the element connects. `getValue()`: The selected value: an ISO date, a list of them, or a `[start, end]` range. `setValue()`: Selects a value. Returns false when canceled, unchanged, disabled, read-only, or holding a date people can't pick, like one past `max`. `getMonth()`: The first month shown, like `"2026-10"`. `setMonth()`: Shows a month first. Returns false when canceled or unchanged. `previous()`: Shows the months before, as the Previous part does. `next()`: Shows the months after, as the Next part does. `focus()`: Focuses a date, turning the months to show it, or the date with the tab stop.</summary>
    public ReadOnly<ApiObject> ApiReference => ReadOnly<ApiObject>(name: "api");

    /// <summary>Drives it from anywhere. Create one with `createCalendarController()`.</summary>
    public ApiObject Controller => LiveObject<ApiObject>(name: "controller", optional: true, nullable: true);

    /// <summary>Drives it from anywhere. Create one with `createCalendarController()`.</summary>
    public Property<ApiObject?> ControllerReference => Property<ApiObject?>(name: "controller", optional: true);

    /// <summary>Logs every change to the console, with its reason and what caused it.</summary>
    public Property<bool> Debug => Property<bool>(name: "debug");

    /// <summary>The first month it shows, when uncontrolled. Defaults to the selected date's month, else today's.</summary>
    public Property<string?> DefaultMonth => Property<string?>(name: "defaultMonth");

    /// <summary>The value it starts with, when uncontrolled.</summary>
    public Property<NativeWebChoice<string, NativeWebChoice<string[], NativeWebPair<string, string>>>?> DefaultValue => Property<NativeWebChoice<string, NativeWebChoice<string[], NativeWebPair<string, string>>>?>(name: "defaultValue");

    /// <summary>Whether pressing the selected date again clears it, in `"single"` mode.</summary>
    public Property<bool> Deselectable => Property<bool>(name: "deselectable");

    /// <summary>Whether nothing can be picked or focused.</summary>
    public Property<bool> Disabled => Property<bool>(name: "disabled");

    /// <summary>Whether every month shows six weeks, so the calendar doesn't change height.</summary>
    public Property<bool> FixedWeeks => Property<bool>(name: "fixedWeeks");

    /// <summary>The language of the names and labels. Defaults to the page's `lang`, then the browser's.</summary>
    public Property<string?> Locale => Property<string?>(name: "locale");

    /// <summary>The latest date that can be picked.</summary>
    public Property<string?> Max => Property<string?>(name: "max");

    /// <summary>The most days a range can span, counting both ends.</summary>
    public Property<double?> MaxDays => Property<double?>(name: "maxDays");

    /// <summary>The earliest date that can be picked. Keys stop there, and Previous stops at its month.</summary>
    public Property<string?> Min => Property<string?>(name: "min");

    /// <summary>The fewest days a range can span, counting both ends.</summary>
    public Property<double?> MinDays => Property<double?>(name: "minDays");

    /// <summary>How many dates it selects: one, any number, or a range from a start to an end.</summary>
    public Property<ModeChoice?> Mode => Property<ModeChoice?>(name: "mode");

    /// <summary>The first month shown, like `"2026-10"`. Pass it to control the calendar.</summary>
    public Property<string> Month => Property<string>(name: "month");

    /// <summary>How month names are written, in the heading and the month select.</summary>
    public Property<MonthFormatChoice?> MonthFormat => Property<MonthFormatChoice?>(name: "monthFormat");

    /// <summary>How many months show side by side, each in its own grid.</summary>
    public Property<double?> Months => Property<double?>(name: "months");

    /// <summary>Whether Previous, Next and keys turn one month, or all the months shown.</summary>
    public Property<PageByChoice?> PageBy => Property<PageByChoice?>(name: "pageBy");

    /// <summary>Whether dates can be focused but not picked.</summary>
    public Property<bool> ReadOnlyValue => Property<bool>(name: "readOnly");

    /// <summary>Whether the days of the months before and after show at the edges.</summary>
    public Property<bool> ShowOutsideDays => Property<bool>(name: "showOutsideDays");

    /// <summary>The time zone that says what day today is, like `"America/New_York"`. Defaults to the browser's.</summary>
    public Property<string?> TimeZone => Property<string?>(name: "timeZone");

    /// <summary>Today's date, for `aria-current` and the starting month. Defaults to today in `timeZone`, read on the client.</summary>
    public Property<string?> Today => Property<string?>(name: "today");

    /// <summary>Dates that can't be picked, as any matcher, like `{ weekday: [0, 6] }`. The attribute takes a list of dates.</summary>
    public Property<string?> UnavailableText => Property<string?>(name: "unavailable", optional: true);

    /// <summary>Dates that can't be picked, as any matcher, like `{ weekday: [0, 6] }`. The attribute takes a list of dates.</summary>
    public Property<UnavailableValueFromToData?> UnavailableValue => Property<UnavailableValueFromToData?>(name: "unavailable", optional: true);

    /// <summary>Dates that can't be picked, as any matcher, like `{ weekday: [0, 6] }`. The attribute takes a list of dates.</summary>
    public Callback<UnavailableCallbackArguments, bool> UnavailableCallback => Callback<UnavailableCallbackArguments, bool>(name: "unavailable", optional: true);

    /// <summary>The selected value: an ISO date for `"single"`, a list for `"multiple"`, `[start, end]` for `"range"`, or `null`. Pass it to control the calendar.</summary>
    public Property<NativeWebChoice<string, NativeWebChoice<string[], NativeWebPair<string, string>>>?> Value => Property<NativeWebChoice<string, NativeWebChoice<string[], NativeWebPair<string, string>>>?>(name: "value");

    /// <summary>The first day of the week, 0 for Sunday. Defaults to the locale's.</summary>
    public Property<double?> WeekStartsOn => Property<double?>(name: "weekStartsOn");

    /// <summary>How weekday headers are written.</summary>
    public Property<MonthFormatChoice?> WeekdayFormat => Property<MonthFormatChoice?>(name: "weekdayFormat");

    /// <summary>Runs before a press starts a range, or ends it or Escape drops it, with `null`. Canceling keeps the start as it was.</summary>
    public Event<AnchorChangeEventArgs> AnchorChange => Event<AnchorChangeEventArgs>("anchorchange");

    /// <summary>Runs before keys, a press or `focus()` move focus to another day. Canceling keeps focus where it was.</summary>
    public Event<FocusedChangeEventArgs> FocusedChange => Event<FocusedChangeEventArgs>("focusedchange");

    /// <summary>Runs when the months shown want to change: Previous or Next, a key moving focus to another month, a press on a day of another month, or a controller.</summary>
    public Event<MonthChangeEventArgs> MonthChange => Event<MonthChangeEventArgs>("monthchange");

    /// <summary>Runs when a date is pressed (`"item-press"`), with Enter or Space too, or a controller sets the value (`"imperative"`). A range changes once both ends are picked. `event.preventDefault()` keeps the value.</summary>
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

    /// <summary>The CalendarChangeOptions&lt;CalendarValueChangeReason&gt; object.</summary>
    public sealed class CalendarChangeOptionsObject : JsObject
    {
        /// <summary>The reason passed to the change callback.</summary>
        public Property<ApiSetValueOptionsReasonChoice?> Reason => Property<ApiSetValueOptionsReasonChoice?>(name: "reason", optional: true);

        /// <summary>The event behind the change, if any, passed to the change callback.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event", optional: true, nullable: true);

        /// <summary>The event behind the change, if any, passed to the change callback.</summary>
        public Property<EventObject?> EventValueReference => Property<EventObject?>(name: "event", optional: true);
    }

    /// <summary>The values UI SDK accepts for ApiSetMonthOptionsReason.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<ApiSetMonthOptionsReasonChoice>))]
    public enum ApiSetMonthOptionsReasonChoice
    {
        /// <summary>imperative</summary>
        [JsonStringEnumMemberName("imperative")]
        Imperative,

        /// <summary>item-press</summary>
        [JsonStringEnumMemberName("item-press")]
        ItemPress,

        /// <summary>list-navigation</summary>
        [JsonStringEnumMemberName("list-navigation")]
        ListNavigation,

        /// <summary>next-press</summary>
        [JsonStringEnumMemberName("next-press")]
        NextPress,

        /// <summary>previous-press</summary>
        [JsonStringEnumMemberName("previous-press")]
        PreviousPress,

        /// <summary>select-change</summary>
        [JsonStringEnumMemberName("select-change")]
        SelectChange,
    }

    /// <summary>The CalendarChangeOptions&lt;CalendarMonthChangeReason&gt; object.</summary>
    public sealed class CalendarChangeOptionsObjectType : JsObject
    {
        /// <summary>The reason passed to the change callback.</summary>
        public Property<ApiSetMonthOptionsReasonChoice?> Reason => Property<ApiSetMonthOptionsReasonChoice?>(name: "reason", optional: true);

        /// <summary>The event behind the change, if any, passed to the change callback.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event", optional: true, nullable: true);

        /// <summary>The event behind the change, if any, passed to the change callback.</summary>
        public Property<EventObject?> EventValueReference => Property<EventObject?>(name: "event", optional: true);
    }

    /// <summary>The { getValue: () =&gt; CalendarValue; setValue: (value: CalendarValue, options?: CalendarChangeOptions&lt;CalendarValueChangeReason&gt; | undefined) =&gt; boolean; ... 4 more ...; focus: (date?: string | undefined) =&gt; void; } object.</summary>
    public sealed class ApiObject : JsObject
    {
        /// <summary>The selected value: an ISO date, a list of them, or a `[start, end]` range.</summary>
        public MethodResult<NativeWebChoice<string, NativeWebChoice<string[], NativeWebPair<string, string>>>?> GetValue() => Method<NativeWebChoice<string, NativeWebChoice<string[], NativeWebPair<string, string>>>?>(name: "getValue");

        /// <summary>Selects a value. Returns false when canceled, unchanged, disabled, read-only, or holding a date people can't pick, like one past `max`.</summary>
        public MethodResult<bool> SetValue(Arg<NativeWebChoice<string, NativeWebChoice<string[], NativeWebPair<string, string>>>?> @value) => Method<bool>([@value], name: "setValue");

        /// <summary>Selects a value. Returns false when canceled, unchanged, disabled, read-only, or holding a date people can't pick, like one past `max`.</summary>
        public MethodResult<bool> SetValue(Arg<NativeWebChoice<string, NativeWebChoice<string[], NativeWebPair<string, string>>>?> @value, TypedSource<CalendarChangeOptionsObject> @options) => Method<bool>([@value, (Arg<CalendarChangeOptionsObject>)@options], name: "setValue");

        /// <summary>The first month shown, like `"2026-10"`.</summary>
        public MethodResult<string> GetMonth() => Method<string>(name: "getMonth");

        /// <summary>Shows a month first. Returns false when canceled or unchanged.</summary>
        public MethodResult<bool> SetMonth(Arg<string> @month) => Method<bool>([@month], name: "setMonth");

        /// <summary>Shows a month first. Returns false when canceled or unchanged.</summary>
        public MethodResult<bool> SetMonth(Arg<string> @month, TypedSource<CalendarChangeOptionsObjectType> @options) => Method<bool>([@month, (Arg<CalendarChangeOptionsObjectType>)@options], name: "setMonth");

        /// <summary>Shows the months before, as the Previous part does.</summary>
        public MethodResult<bool> Previous() => Method<bool>(name: "previous");

        /// <summary>Shows the months before, as the Previous part does.</summary>
        public MethodResult<bool> Previous(TypedSource<CalendarChangeOptionsObjectType> @options) => Method<bool>([(Arg<CalendarChangeOptionsObjectType>)@options], name: "previous");

        /// <summary>Shows the months after, as the Next part does.</summary>
        public MethodResult<bool> Next() => Method<bool>(name: "next");

        /// <summary>Shows the months after, as the Next part does.</summary>
        public MethodResult<bool> Next(TypedSource<CalendarChangeOptionsObjectType> @options) => Method<bool>([(Arg<CalendarChangeOptionsObjectType>)@options], name: "next");

        /// <summary>Focuses a date, turning the months to show it, or the date with the tab stop.</summary>
        public void Focus() => Method(name: "focus");

        /// <summary>Focuses a date, turning the months to show it, or the date with the tab stop.</summary>
        public void Focus(Arg<string> @date) => Method([@date], name: "focus");
    }

    /// <summary>The values UI SDK accepts for Mode.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<ModeChoice>))]
    public enum ModeChoice
    {
        /// <summary>multiple</summary>
        [JsonStringEnumMemberName("multiple")]
        Multiple,

        /// <summary>range</summary>
        [JsonStringEnumMemberName("range")]
        Range,

        /// <summary>single</summary>
        [JsonStringEnumMemberName("single")]
        Single,
    }

    /// <summary>The values UI SDK accepts for MonthFormat.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<MonthFormatChoice>))]
    public enum MonthFormatChoice
    {
        /// <summary>long</summary>
        [JsonStringEnumMemberName("long")]
        Long,

        /// <summary>narrow</summary>
        [JsonStringEnumMemberName("narrow")]
        Narrow,

        /// <summary>short</summary>
        [JsonStringEnumMemberName("short")]
        Short,
    }

    /// <summary>The values UI SDK accepts for PageBy.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<PageByChoice>))]
    public enum PageByChoice
    {
        /// <summary>month</summary>
        [JsonStringEnumMemberName("month")]
        Month,

        /// <summary>page</summary>
        [JsonStringEnumMemberName("page")]
        Page,
    }

    /// <summary>Data accepted by UnavailableValue.</summary>
    public sealed record UnavailableValueFromToData
    {
        /// <summary>from</summary>
        [JsonPropertyName("from")]
        public required string From { get; init; }

        /// <summary>to</summary>
        [JsonPropertyName("to")]
        public required string To { get; init; }
    }

    /// <summary>Data accepted by UnavailableValue.</summary>
    public sealed record UnavailableValueWeekdayData
    {
        /// <summary>weekday</summary>
        [JsonPropertyName("weekday")]
        public required double[] Weekday { get; init; }
    }

    /// <summary>Data accepted by UnavailableValue.</summary>
    public sealed record UnavailableValueBeforeData
    {
        /// <summary>before</summary>
        [JsonPropertyName("before")]
        public required string Before { get; init; }
    }

    /// <summary>Data accepted by UnavailableValue.</summary>
    public sealed record UnavailableValueAfterData
    {
        /// <summary>after</summary>
        [JsonPropertyName("after")]
        public required string After { get; init; }
    }

    /// <summary>The { from: string; to: string; } object.</summary>
    public sealed class UnavailableVariantFromToObject : JsObject
    {
        /// <summary>Accesses from.</summary>
        public Property<string> From => Property<string>(name: "from");

        /// <summary>Accesses to.</summary>
        public Property<string> To => Property<string>(name: "to");
    }

    /// <summary>The { weekday: readonly number[]; } object.</summary>
    public sealed class UnavailableVariantWeekdayObject : JsObject
    {
        /// <summary>Accesses weekday.</summary>
        public Property<double[]> Weekday => Property<double[]>(name: "weekday");
    }

    /// <summary>The { before: string; } object.</summary>
    public sealed class UnavailableVariantBeforeObject : JsObject
    {
        /// <summary>Accesses before.</summary>
        public Property<string> Before => Property<string>(name: "before");
    }

    /// <summary>The { after: string; } object.</summary>
    public sealed class UnavailableVariantAfterObject : JsObject
    {
        /// <summary>Accesses after.</summary>
        public Property<string> After => Property<string>(name: "after");
    }

    /// <summary>Arguments passed to unavailable.</summary>
    public sealed class UnavailableCallbackArguments : JsObject
    {
        /// <summary>date</summary>
        public ReadOnly<string> Date => Argument<string>(0);
    }

    /// <summary>The values UI SDK accepts for AnchorchangeEventDetailReason.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<AnchorchangeEventDetailReasonChoice>))]
    public enum AnchorchangeEventDetailReasonChoice
    {
        /// <summary>escape-key</summary>
        [JsonStringEnumMemberName("escape-key")]
        EscapeKey,

        /// <summary>item-press</summary>
        [JsonStringEnumMemberName("item-press")]
        ItemPress,
    }

    /// <summary>The MouseEvent | KeyboardEvent object.</summary>
    public sealed class AnchorchangeEventDetailEventObject : JsObject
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

    /// <summary>The values UI SDK accepts for AnchorchangeEventDetailSource.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<AnchorchangeEventDetailSourceChoice>))]
    public enum AnchorchangeEventDetailSourceChoice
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

    /// <summary>The UiChangeDetail&lt;string | null, { reason: "escape-key"; event?: KeyboardEvent | undefined; source: ChangeSource; cancel: () =&gt; void; readonly canceled: boolean; } | { ...; }&gt; object.</summary>
    public sealed class AnchorChangeDetail : JsObject
    {
        /// <summary>Why it changed, like `"escape-key"`.</summary>
        public Property<AnchorchangeEventDetailReasonChoice> Reason => Property<AnchorchangeEventDetailReasonChoice>(name: "reason");

        /// <summary>The DOM event behind it, typed by `reason`. Undefined for controllers and cascades.</summary>
        public AnchorchangeEventDetailEventObject EventValue => LiveObject<AnchorchangeEventDetailEventObject>(name: "event", optional: true, nullable: true);

        /// <summary>The DOM event behind it, typed by `reason`. Undefined for controllers and cascades.</summary>
        public Property<AnchorchangeEventDetailEventObject?> EventValueReference => Property<AnchorchangeEventDetailEventObject?>(name: "event", optional: true);

        /// <summary>How the user caused it: `"mouse"`, `"touch"`, `"pen"`, `"keyboard"`, `"virtual"` (a click with no pointer or key behind it, which may be assistive technology), `"agent"` (an AI agent's call through `@ui-sdk/core/agent`) or `"programmatic"`. For analytics and focus choices, never for behavior.</summary>
        public Property<AnchorchangeEventDetailSourceChoice> Source => Property<AnchorchangeEventDetailSourceChoice>(name: "source");

        /// <summary>Accesses value.</summary>
        public Property<string?> Value => Property<string?>(name: "value");
    }

    /// <summary>The values UI SDK accepts for AnchorchangeEventDetailValueReason.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<AnchorchangeEventDetailValueReasonChoice>))]
    public enum AnchorchangeEventDetailValueReasonChoice
    {
        /// <summary>escape-key</summary>
        [JsonStringEnumMemberName("escape-key")]
        EscapeKey,
    }

    /// <summary>The UiChangeEvent&lt;string | null, CalendarAnchorChangeReason&gt; object.</summary>
    public sealed class AnchorChangeEventArgs : JsObject
    {
        /// <summary>The read-only **`detail`** property of the CustomEvent interface returns any data passed when initializing the event.</summary>
        public AnchorChangeDetail Detail => LiveObject<AnchorChangeDetail>(name: "detail");

        /// <summary>The read-only **`detail`** property of the CustomEvent interface returns any data passed when initializing the event.</summary>
        public ReadOnly<AnchorChangeDetail> DetailReference => ReadOnly<AnchorChangeDetail>(name: "detail");

        /// <summary>The **`defaultPrevented`** read-only property of the Event interface returns a boolean value indicating whether or not the call to Event.preventDefault() canceled the event.</summary>
        public ReadOnly<bool> DefaultPrevented => ReadOnly<bool>(name: "defaultPrevented");

        /// <summary>The **`type`** read-only property of the Event interface returns a string containing the event's type. It is set when the event is constructed and is the name commonly used to refer to the specific event, such as click, load, or error.</summary>
        public ReadOnly<string> Type => ReadOnly<string>(name: "type");

        /// <summary>The **`preventDefault()`** method of the Event interface tells the user agent that the event is being explicitly handled, so its default action, such as page scrolling, link navigation, or pasting text, should not be taken.</summary>
        public void PreventDefault() => Method(name: "preventDefault");

        /// <summary>The **`stopPropagation()`** method of the Event interface prevents further propagation of the current event in the capturing and bubbling phases. It does not, however, prevent any default behaviors from occurring; for instance, clicks on links are still processed. If you want to stop those behaviors, see the preventDefault() method. It also does not prevent propagation to other event-handlers of the current element. If you want to stop those, see stopImmediatePropagation().</summary>
        public void StopPropagation() => Method(name: "stopPropagation");
    }

    /// <summary>The values UI SDK accepts for FocusedchangeEventDetailReason.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<FocusedchangeEventDetailReasonChoice>))]
    public enum FocusedchangeEventDetailReasonChoice
    {
        /// <summary>focus-in</summary>
        [JsonStringEnumMemberName("focus-in")]
        FocusIn,

        /// <summary>imperative</summary>
        [JsonStringEnumMemberName("imperative")]
        Imperative,

        /// <summary>item-press</summary>
        [JsonStringEnumMemberName("item-press")]
        ItemPress,

        /// <summary>list-navigation</summary>
        [JsonStringEnumMemberName("list-navigation")]
        ListNavigation,
    }

    /// <summary>The MouseEvent | FocusEvent | KeyboardEvent object.</summary>
    public sealed class FocusedchangeEventDetailEventObject : JsObject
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

    /// <summary>The UiChangeDetail&lt;string, { reason: "imperative"; event?: undefined; source: ChangeSource; cancel: () =&gt; void; readonly canceled: boolean; } | { reason: "item-press"; event?: MouseEvent | KeyboardEvent | undefined; source: ChangeSource; cancel: () =&gt; void; readonly canceled: boolean; } | { ...; } | { ...; }&gt; object.</summary>
    public sealed class FocusedChangeDetail : JsObject
    {
        /// <summary>Why it changed, like `"escape-key"`.</summary>
        public Property<FocusedchangeEventDetailReasonChoice> Reason => Property<FocusedchangeEventDetailReasonChoice>(name: "reason");

        /// <summary>The DOM event behind it, typed by `reason`. Undefined for controllers and cascades.</summary>
        public FocusedchangeEventDetailEventObject EventValue => LiveObject<FocusedchangeEventDetailEventObject>(name: "event", optional: true, nullable: true);

        /// <summary>The DOM event behind it, typed by `reason`. Undefined for controllers and cascades.</summary>
        public Property<FocusedchangeEventDetailEventObject?> EventValueReference => Property<FocusedchangeEventDetailEventObject?>(name: "event", optional: true);

        /// <summary>How the user caused it: `"mouse"`, `"touch"`, `"pen"`, `"keyboard"`, `"virtual"` (a click with no pointer or key behind it, which may be assistive technology), `"agent"` (an AI agent's call through `@ui-sdk/core/agent`) or `"programmatic"`. For analytics and focus choices, never for behavior.</summary>
        public Property<AnchorchangeEventDetailSourceChoice> Source => Property<AnchorchangeEventDetailSourceChoice>(name: "source");

        /// <summary>Accesses value.</summary>
        public Property<string> Value => Property<string>(name: "value");
    }

    /// <summary>The values UI SDK accepts for FocusedchangeEventDetailValueReason.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<FocusedchangeEventDetailValueReasonChoice>))]
    public enum FocusedchangeEventDetailValueReasonChoice
    {
        /// <summary>imperative</summary>
        [JsonStringEnumMemberName("imperative")]
        Imperative,
    }

    /// <summary>The UiChangeEvent&lt;string, CalendarFocusedChangeReason&gt; object.</summary>
    public sealed class FocusedChangeEventArgs : JsObject
    {
        /// <summary>The read-only **`detail`** property of the CustomEvent interface returns any data passed when initializing the event.</summary>
        public FocusedChangeDetail Detail => LiveObject<FocusedChangeDetail>(name: "detail");

        /// <summary>The read-only **`detail`** property of the CustomEvent interface returns any data passed when initializing the event.</summary>
        public ReadOnly<FocusedChangeDetail> DetailReference => ReadOnly<FocusedChangeDetail>(name: "detail");

        /// <summary>The **`defaultPrevented`** read-only property of the Event interface returns a boolean value indicating whether or not the call to Event.preventDefault() canceled the event.</summary>
        public ReadOnly<bool> DefaultPrevented => ReadOnly<bool>(name: "defaultPrevented");

        /// <summary>The **`type`** read-only property of the Event interface returns a string containing the event's type. It is set when the event is constructed and is the name commonly used to refer to the specific event, such as click, load, or error.</summary>
        public ReadOnly<string> Type => ReadOnly<string>(name: "type");

        /// <summary>The **`preventDefault()`** method of the Event interface tells the user agent that the event is being explicitly handled, so its default action, such as page scrolling, link navigation, or pasting text, should not be taken.</summary>
        public void PreventDefault() => Method(name: "preventDefault");

        /// <summary>The **`stopPropagation()`** method of the Event interface prevents further propagation of the current event in the capturing and bubbling phases. It does not, however, prevent any default behaviors from occurring; for instance, clicks on links are still processed. If you want to stop those behaviors, see the preventDefault() method. It also does not prevent propagation to other event-handlers of the current element. If you want to stop those, see stopImmediatePropagation().</summary>
        public void StopPropagation() => Method(name: "stopPropagation");
    }

    /// <summary>The Event | MouseEvent | KeyboardEvent object.</summary>
    public sealed class MonthchangeEventDetailEventObject : JsObject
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

    /// <summary>The UiChangeDetail&lt;string, { reason: "imperative"; event?: undefined; source: ChangeSource; cancel: () =&gt; void; readonly canceled: boolean; } | { reason: "item-press"; event?: MouseEvent | KeyboardEvent | undefined; source: ChangeSource; cancel: () =&gt; void; readonly canceled: boolean; } | { ...; } | { ...; } | { ...; } ... object.</summary>
    public sealed class MonthChangeDetail : JsObject
    {
        /// <summary>Why it changed, like `"escape-key"`.</summary>
        public Property<ApiSetMonthOptionsReasonChoice> Reason => Property<ApiSetMonthOptionsReasonChoice>(name: "reason");

        /// <summary>The DOM event behind it, typed by `reason`. Undefined for controllers and cascades.</summary>
        public MonthchangeEventDetailEventObject EventValue => LiveObject<MonthchangeEventDetailEventObject>(name: "event", optional: true, nullable: true);

        /// <summary>The DOM event behind it, typed by `reason`. Undefined for controllers and cascades.</summary>
        public Property<MonthchangeEventDetailEventObject?> EventValueReference => Property<MonthchangeEventDetailEventObject?>(name: "event", optional: true);

        /// <summary>How the user caused it: `"mouse"`, `"touch"`, `"pen"`, `"keyboard"`, `"virtual"` (a click with no pointer or key behind it, which may be assistive technology), `"agent"` (an AI agent's call through `@ui-sdk/core/agent`) or `"programmatic"`. For analytics and focus choices, never for behavior.</summary>
        public Property<AnchorchangeEventDetailSourceChoice> Source => Property<AnchorchangeEventDetailSourceChoice>(name: "source");

        /// <summary>Accesses value.</summary>
        public Property<string> Value => Property<string>(name: "value");
    }

    /// <summary>The UiChangeEvent&lt;string, CalendarMonthChangeReason&gt; object.</summary>
    public sealed class MonthChangeEventArgs : JsObject
    {
        /// <summary>The read-only **`detail`** property of the CustomEvent interface returns any data passed when initializing the event.</summary>
        public MonthChangeDetail Detail => LiveObject<MonthChangeDetail>(name: "detail");

        /// <summary>The read-only **`detail`** property of the CustomEvent interface returns any data passed when initializing the event.</summary>
        public ReadOnly<MonthChangeDetail> DetailReference => ReadOnly<MonthChangeDetail>(name: "detail");

        /// <summary>The **`defaultPrevented`** read-only property of the Event interface returns a boolean value indicating whether or not the call to Event.preventDefault() canceled the event.</summary>
        public ReadOnly<bool> DefaultPrevented => ReadOnly<bool>(name: "defaultPrevented");

        /// <summary>The **`type`** read-only property of the Event interface returns a string containing the event's type. It is set when the event is constructed and is the name commonly used to refer to the specific event, such as click, load, or error.</summary>
        public ReadOnly<string> Type => ReadOnly<string>(name: "type");

        /// <summary>The **`preventDefault()`** method of the Event interface tells the user agent that the event is being explicitly handled, so its default action, such as page scrolling, link navigation, or pasting text, should not be taken.</summary>
        public void PreventDefault() => Method(name: "preventDefault");

        /// <summary>The **`stopPropagation()`** method of the Event interface prevents further propagation of the current event in the capturing and bubbling phases. It does not, however, prevent any default behaviors from occurring; for instance, clicks on links are still processed. If you want to stop those behaviors, see the preventDefault() method. It also does not prevent propagation to other event-handlers of the current element. If you want to stop those, see stopImmediatePropagation().</summary>
        public void StopPropagation() => Method(name: "stopPropagation");
    }

    /// <summary>The UiChangeDetail&lt;CalendarValue, { reason: "imperative"; event?: undefined; source: ChangeSource; cancel: () =&gt; void; readonly canceled: boolean; } | { reason: "item-press"; event?: MouseEvent | ... 1 more ... | undefined; source: ChangeSource; cancel: () =&gt; void; readonly canceled: boolean; }&gt; object.</summary>
    public sealed class ValueChangeDetail : JsObject
    {
        /// <summary>Why it changed, like `"escape-key"`.</summary>
        public Property<ApiSetValueOptionsReasonChoice> Reason => Property<ApiSetValueOptionsReasonChoice>(name: "reason");

        /// <summary>The DOM event behind it, typed by `reason`. Undefined for controllers and cascades.</summary>
        public AnchorchangeEventDetailEventObject EventValue => LiveObject<AnchorchangeEventDetailEventObject>(name: "event", optional: true, nullable: true);

        /// <summary>The DOM event behind it, typed by `reason`. Undefined for controllers and cascades.</summary>
        public Property<AnchorchangeEventDetailEventObject?> EventValueReference => Property<AnchorchangeEventDetailEventObject?>(name: "event", optional: true);

        /// <summary>How the user caused it: `"mouse"`, `"touch"`, `"pen"`, `"keyboard"`, `"virtual"` (a click with no pointer or key behind it, which may be assistive technology), `"agent"` (an AI agent's call through `@ui-sdk/core/agent`) or `"programmatic"`. For analytics and focus choices, never for behavior.</summary>
        public Property<AnchorchangeEventDetailSourceChoice> Source => Property<AnchorchangeEventDetailSourceChoice>(name: "source");

        /// <summary>Accesses value.</summary>
        public Property<NativeWebChoice<string, NativeWebChoice<string[], NativeWebPair<string, string>>>?> Value => Property<NativeWebChoice<string, NativeWebChoice<string[], NativeWebPair<string, string>>>?>(name: "value");
    }

    /// <summary>The UiChangeEvent&lt;CalendarValue, CalendarValueChangeReason&gt; object.</summary>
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

/// <summary>Builds the server-rendered ui-calendar element.</summary>
public sealed partial class NativeWebCalendarMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-calendar");

    internal NativeWebCalendarMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebCalendarMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebCalendarMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebCalendarMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>How many dates it selects: one, any number, or a range from a start to an end.</summary>
    public NativeWebCalendarMarkup Mode(NativeWebCalendarModeOption value)
    {
        Markup.Set("mode", value switch
        {
            NativeWebCalendarModeOption.Multiple => "multiple",
            NativeWebCalendarModeOption.Single => "single",
            NativeWebCalendarModeOption.Range => "range",
            _ => throw new ArgumentOutOfRangeException(nameof(value))
        });
        return this;
    }

    /// <summary>The selected value: an ISO date for `"single"`, a list for `"multiple"`, `[start, end]` for `"range"`, or `null`. Pass it to control the calendar. In the attribute, separate values with commas.</summary>
    public NativeWebCalendarMarkup Value(string value)
    {
        Markup.Set("value", value);
        return this;
    }

    /// <summary>The value it starts with, when uncontrolled. In the attribute, separate values with commas.</summary>
    public NativeWebCalendarMarkup DefaultValue(string value)
    {
        Markup.Set("default-value", value);
        return this;
    }

    /// <summary>The first month shown, like `"2026-10"`. Pass it to control the calendar.</summary>
    public NativeWebCalendarMarkup Month(string value)
    {
        Markup.Set("month", value);
        return this;
    }

    /// <summary>The first month it shows, when uncontrolled. Defaults to the selected date's month, else today's.</summary>
    public NativeWebCalendarMarkup DefaultMonth(string value)
    {
        Markup.Set("default-month", value);
        return this;
    }

    /// <summary>The earliest date that can be picked. Keys stop there, and Previous stops at its month.</summary>
    public NativeWebCalendarMarkup Min(string value)
    {
        Markup.Set("min", value);
        return this;
    }

    /// <summary>The latest date that can be picked.</summary>
    public NativeWebCalendarMarkup Max(string value)
    {
        Markup.Set("max", value);
        return this;
    }

    /// <summary>Dates that can't be picked, like booked days, as data: ISO dates, `{ from, to }`, `{ weekday: [0, 6] }` for weekends, `{ before }`, `{ after }`, or a function. They stay focusable, so keyboard users hear them. In the attribute, separate values with commas.</summary>
    public NativeWebCalendarMarkup Unavailable(string value)
    {
        Markup.Set("unavailable", value);
        return this;
    }

    /// <summary>Whether nothing can be picked or focused.</summary>
    public NativeWebCalendarMarkup Disabled(bool value)
    {
        Markup.Presence("disabled", value);
        return this;
    }

    /// <summary>Whether dates can be focused but not picked.</summary>
    public NativeWebCalendarMarkup ReadOnly(bool value)
    {
        Markup.Boolean("read-only", value);
        return this;
    }

    /// <summary>Whether pressing the selected date again clears it, in `"single"` mode.</summary>
    public NativeWebCalendarMarkup Deselectable(bool value)
    {
        Markup.Boolean("deselectable", value);
        return this;
    }

    /// <summary>How many months show side by side, each in its own grid.</summary>
    public NativeWebCalendarMarkup Months(double value)
    {
        Markup.Number("months", value);
        return this;
    }

    /// <summary>Whether Previous, Next and keys turn one month, or all the months shown.</summary>
    public NativeWebCalendarMarkup PageBy(NativeWebCalendarPageByOption value)
    {
        Markup.Set("page-by", value switch
        {
            NativeWebCalendarPageByOption.Month => "month",
            NativeWebCalendarPageByOption.Page => "page",
            _ => throw new ArgumentOutOfRangeException(nameof(value))
        });
        return this;
    }

    /// <summary>The language of the names and labels. Defaults to the page's `lang`, then the browser's.</summary>
    public NativeWebCalendarMarkup Locale(string value)
    {
        Markup.Set("locale", value);
        return this;
    }

    /// <summary>The first day of the week, 0 for Sunday. Defaults to the locale's.</summary>
    public NativeWebCalendarMarkup WeekStartsOn(double value)
    {
        Markup.Number("week-starts-on", value);
        return this;
    }

    /// <summary>How weekday headers are written.</summary>
    public NativeWebCalendarMarkup WeekdayFormat(NativeWebCalendarWeekdayFormatOption value)
    {
        Markup.Set("weekday-format", value switch
        {
            NativeWebCalendarWeekdayFormatOption.Narrow => "narrow",
            NativeWebCalendarWeekdayFormatOption.Short => "short",
            NativeWebCalendarWeekdayFormatOption.Long => "long",
            _ => throw new ArgumentOutOfRangeException(nameof(value))
        });
        return this;
    }

    /// <summary>How month names are written, in the heading and the month select.</summary>
    public NativeWebCalendarMarkup MonthFormat(NativeWebCalendarMonthFormatOption value)
    {
        Markup.Set("month-format", value switch
        {
            NativeWebCalendarMonthFormatOption.Narrow => "narrow",
            NativeWebCalendarMonthFormatOption.Short => "short",
            NativeWebCalendarMonthFormatOption.Long => "long",
            _ => throw new ArgumentOutOfRangeException(nameof(value))
        });
        return this;
    }

    /// <summary>Whether every month shows six weeks, so the calendar doesn't change height.</summary>
    public NativeWebCalendarMarkup FixedWeeks(bool value)
    {
        Markup.Boolean("fixed-weeks", value);
        return this;
    }

    /// <summary>Whether the days of the months before and after show at the edges.</summary>
    public NativeWebCalendarMarkup ShowOutsideDays(bool value)
    {
        Markup.Boolean("show-outside-days", value);
        return this;
    }

    /// <summary>Today's date, for `aria-current` and the starting month. Defaults to today in `timeZone`, read on the client.</summary>
    public NativeWebCalendarMarkup Today(string value)
    {
        Markup.Set("today", value);
        return this;
    }

    /// <summary>The time zone that says what day today is, like `"America/New_York"`. Defaults to the browser's.</summary>
    public NativeWebCalendarMarkup TimeZone(string value)
    {
        Markup.Set("time-zone", value);
        return this;
    }

    /// <summary>The fewest days a range can span, counting both ends.</summary>
    public NativeWebCalendarMarkup MinDays(double value)
    {
        Markup.Number("min-days", value);
        return this;
    }

    /// <summary>The most days a range can span, counting both ends.</summary>
    public NativeWebCalendarMarkup MaxDays(double value)
    {
        Markup.Number("max-days", value);
        return this;
    }

    /// <summary>Whether a range may hold unavailable dates, like a stay over a booked night.</summary>
    public NativeWebCalendarMarkup AllowUnavailable(bool value)
    {
        Markup.Boolean("allow-unavailable", value);
        return this;
    }

    /// <summary>Logs every change to the console, with its reason and what caused it.</summary>
    public NativeWebCalendarMarkup Debug(bool value)
    {
        Markup.Boolean("debug", value);
        return this;
    }

    /// <summary>Appends a ui-calendar-grid in the documented composition.</summary>
    public NativeWebCalendarMarkup Grid(Action<NativeWebCalendarGridMarkup> configure)
    {
        var part = new NativeWebCalendarGridMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }

    /// <summary>Appends a ui-calendar-heading in the documented composition.</summary>
    public NativeWebCalendarMarkup Heading(Action<NativeWebCalendarHeadingMarkup> configure)
    {
        var part = new NativeWebCalendarHeadingMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }

    /// <summary>Appends a ui-calendar-next in the documented composition.</summary>
    public NativeWebCalendarMarkup Next(Action<NativeWebCalendarNextMarkup> configure)
    {
        var part = new NativeWebCalendarNextMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }

    /// <summary>Appends a ui-calendar-previous in the documented composition.</summary>
    public NativeWebCalendarMarkup Previous(Action<NativeWebCalendarPreviousMarkup> configure)
    {
        var part = new NativeWebCalendarPreviousMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }
}

/// <summary>Values for mode.</summary>
public enum NativeWebCalendarModeOption
{
    /// <summary>multiple</summary>
    Multiple,
    /// <summary>single</summary>
    Single,
    /// <summary>range</summary>
    Range
}

/// <summary>Values for page-by.</summary>
public enum NativeWebCalendarPageByOption
{
    /// <summary>month</summary>
    Month,
    /// <summary>page</summary>
    Page
}

/// <summary>Values for weekday-format.</summary>
public enum NativeWebCalendarWeekdayFormatOption
{
    /// <summary>narrow</summary>
    Narrow,
    /// <summary>short</summary>
    Short,
    /// <summary>long</summary>
    Long
}

/// <summary>Values for month-format.</summary>
public enum NativeWebCalendarMonthFormatOption
{
    /// <summary>narrow</summary>
    Narrow,
    /// <summary>short</summary>
    Short,
    /// <summary>long</summary>
    Long
}

/// <summary>Part of `&lt;ui-calendar&gt;` or `&lt;ui-date-picker&gt;`.</summary>
public sealed partial class NativeWebCalendarDay : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>Its ISO date.</summary>
    public Property<string?> Value => Property<string?>(name: "value");
}

/// <summary>Builds the server-rendered ui-calendar-day element.</summary>
public sealed partial class NativeWebCalendarDayMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-calendar-day");

    internal NativeWebCalendarDayMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebCalendarDayMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebCalendarDayMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebCalendarDayMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>Its ISO date.</summary>
    public NativeWebCalendarDayMarkup Value(string value)
    {
        Markup.Set("value", value);
        return this;
    }

    /// <summary>The id of the &lt;ui-calendar&gt; or &lt;ui-date-picker&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebCalendarDayMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebCalendarDayMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }
}

/// <summary>Part of `&lt;ui-calendar&gt;` or `&lt;ui-date-picker&gt;`.</summary>
public sealed partial class NativeWebCalendarGrid : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>Which of the months shown it is, from 0.</summary>
    public Property<double?> Offset => Property<double?>(name: "offset");
}

/// <summary>Builds the server-rendered ui-calendar-grid element.</summary>
public sealed partial class NativeWebCalendarGridMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-calendar-grid");

    internal NativeWebCalendarGridMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebCalendarGridMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebCalendarGridMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebCalendarGridMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>Which of the months shown it is, from 0.</summary>
    public NativeWebCalendarGridMarkup Offset(double value)
    {
        Markup.Number("offset", value);
        return this;
    }

    /// <summary>The id of the &lt;ui-calendar&gt; or &lt;ui-date-picker&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebCalendarGridMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebCalendarGridMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }

    /// <summary>Appends a ui-calendar-weekdays in the documented composition.</summary>
    public NativeWebCalendarGridMarkup Weekdays(Action<NativeWebCalendarWeekdaysMarkup> configure)
    {
        var part = new NativeWebCalendarWeekdaysMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }

    /// <summary>Appends a ui-calendar-weeks in the documented composition.</summary>
    public NativeWebCalendarGridMarkup Weeks(Action<NativeWebCalendarWeeksMarkup> configure)
    {
        var part = new NativeWebCalendarWeeksMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }
}

/// <summary>Part of `&lt;ui-calendar&gt;` or `&lt;ui-date-picker&gt;`.</summary>
public sealed partial class NativeWebCalendarHeading : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-calendar-heading element.</summary>
public sealed partial class NativeWebCalendarHeadingMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-calendar-heading");

    internal NativeWebCalendarHeadingMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebCalendarHeadingMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebCalendarHeadingMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebCalendarHeadingMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-calendar&gt; or &lt;ui-date-picker&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebCalendarHeadingMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebCalendarHeadingMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }
}

/// <summary>Part of `&lt;ui-calendar&gt;` or `&lt;ui-date-picker&gt;`.</summary>
public sealed partial class NativeWebCalendarMonthSelect : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-calendar-month-select element.</summary>
public sealed partial class NativeWebCalendarMonthSelectMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-calendar-month-select");

    internal NativeWebCalendarMonthSelectMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebCalendarMonthSelectMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebCalendarMonthSelectMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebCalendarMonthSelectMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-calendar&gt; or &lt;ui-date-picker&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebCalendarMonthSelectMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }
}

/// <summary>Part of `&lt;ui-calendar&gt;` or `&lt;ui-date-picker&gt;`.</summary>
public sealed partial class NativeWebCalendarNext : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-calendar-next element.</summary>
public sealed partial class NativeWebCalendarNextMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-calendar-next");

    internal NativeWebCalendarNextMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebCalendarNextMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebCalendarNextMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebCalendarNextMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-calendar&gt; or &lt;ui-date-picker&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebCalendarNextMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }
}

/// <summary>Part of `&lt;ui-calendar&gt;` or `&lt;ui-date-picker&gt;`.</summary>
public sealed partial class NativeWebCalendarPrevious : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-calendar-previous element.</summary>
public sealed partial class NativeWebCalendarPreviousMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-calendar-previous");

    internal NativeWebCalendarPreviousMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebCalendarPreviousMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebCalendarPreviousMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebCalendarPreviousMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-calendar&gt; or &lt;ui-date-picker&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebCalendarPreviousMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }
}

/// <summary>Part of `&lt;ui-calendar&gt;` or `&lt;ui-date-picker&gt;`.</summary>
public sealed partial class NativeWebCalendarWeek : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-calendar-week element.</summary>
public sealed partial class NativeWebCalendarWeekMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-calendar-week");

    internal NativeWebCalendarWeekMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebCalendarWeekMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebCalendarWeekMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebCalendarWeekMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-calendar&gt; or &lt;ui-date-picker&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebCalendarWeekMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebCalendarWeekMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }
}

/// <summary>Part of `&lt;ui-calendar&gt;` or `&lt;ui-date-picker&gt;`.</summary>
public sealed partial class NativeWebCalendarWeekday : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>The column, from 0.</summary>
    public Property<double?> Index => Property<double?>(name: "index");
}

/// <summary>Builds the server-rendered ui-calendar-weekday element.</summary>
public sealed partial class NativeWebCalendarWeekdayMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-calendar-weekday");

    internal NativeWebCalendarWeekdayMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebCalendarWeekdayMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebCalendarWeekdayMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebCalendarWeekdayMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The column, from 0.</summary>
    public NativeWebCalendarWeekdayMarkup Index(double value)
    {
        Markup.Number("index", value);
        return this;
    }

    /// <summary>The id of the &lt;ui-calendar&gt; or &lt;ui-date-picker&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebCalendarWeekdayMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebCalendarWeekdayMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }
}

/// <summary>The weekdays are a row group, like a &lt;thead&gt;, around the header row that fills the slot.</summary>
public sealed partial class NativeWebCalendarWeekdays : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-calendar-weekdays element.</summary>
public sealed partial class NativeWebCalendarWeekdaysMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-calendar-weekdays");

    internal NativeWebCalendarWeekdaysMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebCalendarWeekdaysMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebCalendarWeekdaysMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebCalendarWeekdaysMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-calendar&gt; or &lt;ui-date-picker&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebCalendarWeekdaysMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }
}

/// <summary>&lt;ui-calendar-weeks&gt; is a row group, like a &lt;tbody&gt;, of rows the calendar renders. The core has no slot for it, so it's a plain element. The header row and the empty cells the calendar renders get their display here too.</summary>
public sealed partial class NativeWebCalendarWeeks : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-calendar-weeks element.</summary>
public sealed partial class NativeWebCalendarWeeksMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-calendar-weeks");

    internal NativeWebCalendarWeeksMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebCalendarWeeksMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebCalendarWeeksMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebCalendarWeeksMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }
}

/// <summary>Part of `&lt;ui-calendar&gt;` or `&lt;ui-date-picker&gt;`.</summary>
public sealed partial class NativeWebCalendarYearSelect : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-calendar-year-select element.</summary>
public sealed partial class NativeWebCalendarYearSelectMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-calendar-year-select");

    internal NativeWebCalendarYearSelectMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebCalendarYearSelectMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebCalendarYearSelectMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebCalendarYearSelectMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-calendar&gt; or &lt;ui-date-picker&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebCalendarYearSelectMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }
}
