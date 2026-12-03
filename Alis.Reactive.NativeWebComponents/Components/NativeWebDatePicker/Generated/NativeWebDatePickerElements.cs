using System;
using System.Text.Json.Serialization;
using Alis.Reactive.Declarations;
using Alis.Reactive.ValuesAndSources;
using Alis.Reactive.Vendors;

namespace Alis.Reactive.NativeWebComponents.Components;

/// <summary>Type a date or choose one from a calendar, with support for ranges and forms.</summary>
public sealed partial class NativeWebDatePicker : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>Whether a range may hold unavailable dates, like a stay over a booked night.</summary>
    public Property<bool> AllowUnavailable => Property<bool>(name: "allowUnavailable");

    /// <summary>The controller's methods, undefined until the element connects. `getValue()`: The selected value: an ISO date, a `[start, end]` range, or `null`. `setValue()`: Selects a value. Returns false when canceled, unchanged, disabled, read-only, or holding a date people can't pick, like one past `max`. `clear()`: Selects nothing, as the Clear part does. Returns false when canceled or unchanged. `getMonth()`: The first month the calendar shows, like `"2026-10"`. `setMonth()`: Shows a month first. Returns false when canceled or unchanged. `previous()`: Shows the months before, as the Previous part does. `next()`: Shows the months after, as the Next part does. `focus()`: Focuses a date in the open calendar, turning the months to show it, or the date with the tab stop. `isOpen()`: Whether the popup is open. `setOpen()`: Opens or closes the popup. Returns false when the change was canceled or it was already open or closed. `open()`: Opens the popup, and resolves once it closes, with why and how. Resolves exactly once and never rejects: on the next close from any source, when `signal` aborts, or with reason `"unmount"` when the date picker leaves the page. `close()`: Closes the popup. Returns false when the close was canceled or it was already closed. `toggle()`: Opens the popup if it's closed, and closes it if it's open. Returns false when the change was canceled.</summary>
    public ApiObject Api => LiveObject<ApiObject>(name: "api");

    /// <summary>The controller's methods, undefined until the element connects. `getValue()`: The selected value: an ISO date, a `[start, end]` range, or `null`. `setValue()`: Selects a value. Returns false when canceled, unchanged, disabled, read-only, or holding a date people can't pick, like one past `max`. `clear()`: Selects nothing, as the Clear part does. Returns false when canceled or unchanged. `getMonth()`: The first month the calendar shows, like `"2026-10"`. `setMonth()`: Shows a month first. Returns false when canceled or unchanged. `previous()`: Shows the months before, as the Previous part does. `next()`: Shows the months after, as the Next part does. `focus()`: Focuses a date in the open calendar, turning the months to show it, or the date with the tab stop. `isOpen()`: Whether the popup is open. `setOpen()`: Opens or closes the popup. Returns false when the change was canceled or it was already open or closed. `open()`: Opens the popup, and resolves once it closes, with why and how. Resolves exactly once and never rejects: on the next close from any source, when `signal` aborts, or with reason `"unmount"` when the date picker leaves the page. `close()`: Closes the popup. Returns false when the close was canceled or it was already closed. `toggle()`: Opens the popup if it's closed, and closes it if it's open. Returns false when the change was canceled.</summary>
    public ReadOnly<ApiObject> ApiReference => ReadOnly<ApiObject>(name: "api");

    /// <summary>Whether its value is valid. When it isn't, fires `invalid` on it.</summary>
    public MethodResult<bool> CheckValidity() => Method<bool>(name: "checkValidity");

    /// <summary>Whether picking a date, or a range's end, or pressing a preset closes the popup.</summary>
    public Property<bool> CloseOnSelect => Property<bool>(name: "closeOnSelect");

    /// <summary>Renders the popup into this element instead of in place, like a container inside a shadow root or an iframe. On web components, a CSS selector. Nested popups stay inside their parent.</summary>
    public ContainerObject Container => LiveObject<ContainerObject>(name: "container", nullable: true);

    /// <summary>Renders the popup into this element instead of in place, like a container inside a shadow root or an iframe. On web components, a CSS selector. Nested popups stay inside their parent.</summary>
    public Property<ContainerObject?> ContainerReference => Property<ContainerObject?>(name: "container");

    /// <summary>Drives it from anywhere. Create one with `createDatePickerController()`.</summary>
    public ApiObject Controller => LiveObject<ApiObject>(name: "controller", optional: true, nullable: true);

    /// <summary>Drives it from anywhere. Create one with `createDatePickerController()`.</summary>
    public Property<ApiObject?> ControllerReference => Property<ApiObject?>(name: "controller", optional: true);

    /// <summary>Logs every change to the console, with its reason and what caused it.</summary>
    public Property<bool> Debug => Property<bool>(name: "debug");

    /// <summary>The first month it shows, when uncontrolled. Defaults to the selected date's month, else today's.</summary>
    public Property<string?> DefaultMonth => Property<string?>(name: "defaultMonth");

    /// <summary>Whether the popup starts open, when uncontrolled.</summary>
    public Property<bool> DefaultOpen => Property<bool>(name: "defaultOpen");

    /// <summary>The value it starts with, when uncontrolled, and goes back to when its form resets.</summary>
    public Property<NativeWebChoice<string, NativeWebPair<string, string>>?> DefaultValue => Property<NativeWebChoice<string, NativeWebPair<string, string>>?>(name: "defaultValue");

    /// <summary>Whether nothing can be picked or focused.</summary>
    public Property<bool> Disabled => Property<bool>(name: "disabled");

    /// <summary>Whether Escape, an outside press, focus or the window leaving, Android's back gesture and a sheet's swipe can close it. Triggers, Close parts and the controller always can. Pass `false` while it holds unsaved work, and ask in `dismissattempt`.</summary>
    public Property<bool> Dismissible => Property<bool>(name: "dismissible");

    /// <summary>The name a range's end submits under.</summary>
    public Property<string?> EndName => Property<string?>(name: "endName");

    /// <summary>Whether every month shows six weeks, so the calendar doesn't change height.</summary>
    public Property<bool> FixedWeeks => Property<bool>(name: "fixedWeeks");

    /// <summary>The form it belongs to, like a native input's.</summary>
    public HTMLFormElementObject Form => LiveObject<HTMLFormElementObject>(name: "form", nullable: true);

    /// <summary>The form it belongs to, like a native input's.</summary>
    public ReadOnly<HTMLFormElementObject?> FormReference => ReadOnly<HTMLFormElementObject?>(name: "form");

    /// <summary>The labels that name it, like a native input's.</summary>
    public NodeListObject Labels => LiveObject<NodeListObject>(name: "labels");

    /// <summary>The labels that name it, like a native input's.</summary>
    public ReadOnly<NodeListObject> LabelsReference => ReadOnly<NodeListObject>(name: "labels");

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

    /// <summary>How many dates it selects: one, or a range from a start to an end, with an input for each.</summary>
    public Property<ModeChoice?> Mode => Property<ModeChoice?>(name: "mode");

    /// <summary>The first month shown, like `"2026-10"`. Pass it to control the calendar.</summary>
    public Property<string> Month => Property<string>(name: "month");

    /// <summary>How month names are written, in the heading and the month select.</summary>
    public Property<MonthFormatChoice?> MonthFormat => Property<MonthFormatChoice?>(name: "monthFormat");

    /// <summary>How many months show side by side, each in its own grid.</summary>
    public Property<double?> Months => Property<double?>(name: "months");

    /// <summary>The name the date submits under, as an ISO date. In range mode, both ends submit under it unless `startName` and `endName` are set.</summary>
    public Property<string> Name => Property<string>(name: "name");

    /// <summary>Whether the popup is open. Pass it to control the popup.</summary>
    public Property<bool> Open => Property<bool>(name: "open");

    /// <summary>Whether Previous, Next and keys turn one month, or all the months shown.</summary>
    public Property<PageByChoice?> PageBy => Property<PageByChoice?>(name: "pageBy");

    /// <summary>How the popup presents. `"sheet"` slides it up from the bottom of the screen, and `"auto"` does that on small touch screens.</summary>
    public Property<PresentationChoice?> Presentation => Property<PresentationChoice?>(name: "presentation");

    /// <summary>Whether dates can be focused but not picked.</summary>
    public Property<bool> ReadOnlyValue => Property<bool>(name: "readOnly");

    /// <summary>Whether its value is valid. When it isn't, fires `invalid` on it and shows the browser's message.</summary>
    public MethodResult<bool> ReportValidity() => Method<bool>(name: "reportValidity");

    /// <summary>Whether a date must be entered before its form submits.</summary>
    public Property<bool> Required => Property<bool>(name: "required");

    /// <summary>Makes its value invalid with this message, or valid again with an empty string.</summary>
    public void SetCustomValidity(Arg<string> @message) => Method([@message], name: "setCustomValidity");

    /// <summary>Whether the days of the months before and after show at the edges.</summary>
    public Property<bool> ShowOutsideDays => Property<bool>(name: "showOutsideDays");

    /// <summary>The name a range's start submits under.</summary>
    public Property<string?> StartName => Property<string?>(name: "startName");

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

    /// <summary>The message the browser shows while its value isn't valid, else an empty string.</summary>
    public ReadOnly<string> ValidationMessage => ReadOnly<string>(name: "validationMessage");

    /// <summary>Whether its value is valid, and why not, like a native input's.</summary>
    public ValidityStateObject Validity => LiveObject<ValidityStateObject>(name: "validity");

    /// <summary>Whether its value is valid, and why not, like a native input's.</summary>
    public ReadOnly<ValidityStateObject> ValidityReference => ReadOnly<ValidityStateObject>(name: "validity");

    /// <summary>The selected value: an ISO date, `[start, end]` in range mode, or `null`. Pass it to control the date picker.</summary>
    public Property<NativeWebChoice<string, NativeWebPair<string, string>>?> Value => Property<NativeWebChoice<string, NativeWebPair<string, string>>?>(name: "value");

    /// <summary>The first day of the week, 0 for Sunday. Defaults to the locale's.</summary>
    public Property<double?> WeekStartsOn => Property<double?>(name: "weekStartsOn");

    /// <summary>How weekday headers are written.</summary>
    public Property<MonthFormatChoice?> WeekdayFormat => Property<MonthFormatChoice?>(name: "weekdayFormat");

    /// <summary>Whether its value is checked when its form submits: false while it's disabled or read-only.</summary>
    public ReadOnly<bool> WillValidate => ReadOnly<bool>(name: "willValidate");

    /// <summary>Runs when `dismissible` refused a dismissal made on purpose: Escape, an outside press, back or a swipe. Focus or the window leaving is refused without it. Ask "Discard changes?" here.</summary>
    public Event<DismissAttemptEventArgs> DismissAttempt => Event<DismissAttemptEventArgs>("dismissattempt");

    /// <summary>Runs when the months the calendar shows want to change, as in Calendar, or a typed date or a preset turns them.</summary>
    public Event<MonthChangeEventArgs> MonthChange => Event<MonthChangeEventArgs>("monthchange");

    /// <summary>Runs when the popup wants to open or close. `event.detail.reason` says why, and `event.preventDefault()` stops it.</summary>
    public Event<OpenChangeEventArgs> OpenChange => Event<OpenChangeEventArgs>("openchange");

    /// <summary>Runs once the popup has finished opening or closing, after any animation.</summary>
    public Event<OpenChangeCompleteEventArgs> OpenChangeComplete => Event<OpenChangeCompleteEventArgs>("openchangecomplete");

    /// <summary>Runs when a date is picked in the calendar (`"item-press"`), a typed date is committed on Enter or blur (`"input-commit"`), a preset or Clear is pressed, the form resets, or a controller sets it. A range changes once both ends are set. `event.preventDefault()` keeps the value.</summary>
    public Event<ValueChangeEventArgs> ValueChange => Event<ValueChangeEventArgs>("valuechange");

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

        /// <summary>input-commit</summary>
        [JsonStringEnumMemberName("input-commit")]
        InputCommit,

        /// <summary>item-press</summary>
        [JsonStringEnumMemberName("item-press")]
        ItemPress,

        /// <summary>preset-press</summary>
        [JsonStringEnumMemberName("preset-press")]
        PresetPress,

        /// <summary>reset</summary>
        [JsonStringEnumMemberName("reset")]
        Reset,

        /// <summary>restore</summary>
        [JsonStringEnumMemberName("restore")]
        Restore,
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

    /// <summary>The DatePickerChangeOptions&lt;DatePickerValueChangeReason&gt; object.</summary>
    public sealed class DatePickerChangeOptionsObject : JsObject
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

        /// <summary>input-commit</summary>
        [JsonStringEnumMemberName("input-commit")]
        InputCommit,

        /// <summary>item-press</summary>
        [JsonStringEnumMemberName("item-press")]
        ItemPress,

        /// <summary>list-navigation</summary>
        [JsonStringEnumMemberName("list-navigation")]
        ListNavigation,

        /// <summary>next-press</summary>
        [JsonStringEnumMemberName("next-press")]
        NextPress,

        /// <summary>preset-press</summary>
        [JsonStringEnumMemberName("preset-press")]
        PresetPress,

        /// <summary>previous-press</summary>
        [JsonStringEnumMemberName("previous-press")]
        PreviousPress,

        /// <summary>select-change</summary>
        [JsonStringEnumMemberName("select-change")]
        SelectChange,
    }

    /// <summary>The DatePickerChangeOptions&lt;DatePickerMonthChangeReason&gt; object.</summary>
    public sealed class DatePickerChangeOptionsObjectType : JsObject
    {
        /// <summary>The reason passed to the change callback.</summary>
        public Property<ApiSetMonthOptionsReasonChoice?> Reason => Property<ApiSetMonthOptionsReasonChoice?>(name: "reason", optional: true);

        /// <summary>The event behind the change, if any, passed to the change callback.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event", optional: true, nullable: true);

        /// <summary>The event behind the change, if any, passed to the change callback.</summary>
        public Property<EventObject?> EventValueReference => Property<EventObject?>(name: "event", optional: true);
    }

    /// <summary>The values UI SDK accepts for ApiSetOpenOptionsReason.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<ApiSetOpenOptionsReasonChoice>))]
    public enum ApiSetOpenOptionsReasonChoice
    {
        /// <summary>anchor-hidden</summary>
        [JsonStringEnumMemberName("anchor-hidden")]
        AnchorHidden,

        /// <summary>back</summary>
        [JsonStringEnumMemberName("back")]
        Back,

        /// <summary>close-press</summary>
        [JsonStringEnumMemberName("close-press")]
        ClosePress,

        /// <summary>escape-key</summary>
        [JsonStringEnumMemberName("escape-key")]
        EscapeKey,

        /// <summary>focus-out</summary>
        [JsonStringEnumMemberName("focus-out")]
        FocusOut,

        /// <summary>imperative</summary>
        [JsonStringEnumMemberName("imperative")]
        Imperative,

        /// <summary>item-press</summary>
        [JsonStringEnumMemberName("item-press")]
        ItemPress,

        /// <summary>outside-press</summary>
        [JsonStringEnumMemberName("outside-press")]
        OutsidePress,

        /// <summary>preset-press</summary>
        [JsonStringEnumMemberName("preset-press")]
        PresetPress,

        /// <summary>swipe</summary>
        [JsonStringEnumMemberName("swipe")]
        Swipe,

        /// <summary>trigger-press</summary>
        [JsonStringEnumMemberName("trigger-press")]
        TriggerPress,

        /// <summary>window-blur</summary>
        [JsonStringEnumMemberName("window-blur")]
        WindowBlur,
    }

    /// <summary>The DatePickerChangeOptions&lt;DatePickerOpenChangeReason&gt; object.</summary>
    public sealed class DatePickerChangeOptionsObjectTypeType : JsObject
    {
        /// <summary>The reason passed to the change callback.</summary>
        public Property<ApiSetOpenOptionsReasonChoice?> Reason => Property<ApiSetOpenOptionsReasonChoice?>(name: "reason", optional: true);

        /// <summary>The event behind the change, if any, passed to the change callback.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event", optional: true, nullable: true);

        /// <summary>The event behind the change, if any, passed to the change callback.</summary>
        public Property<EventObject?> EventValueReference => Property<EventObject?>(name: "event", optional: true);
    }

    /// <summary>The values UI SDK accepts for ApiOpenResultReason.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<ApiOpenResultReasonChoice>))]
    public enum ApiOpenResultReasonChoice
    {
        /// <summary>anchor-hidden</summary>
        [JsonStringEnumMemberName("anchor-hidden")]
        AnchorHidden,

        /// <summary>back</summary>
        [JsonStringEnumMemberName("back")]
        Back,

        /// <summary>close-press</summary>
        [JsonStringEnumMemberName("close-press")]
        ClosePress,

        /// <summary>escape-key</summary>
        [JsonStringEnumMemberName("escape-key")]
        EscapeKey,

        /// <summary>focus-out</summary>
        [JsonStringEnumMemberName("focus-out")]
        FocusOut,

        /// <summary>imperative</summary>
        [JsonStringEnumMemberName("imperative")]
        Imperative,

        /// <summary>item-press</summary>
        [JsonStringEnumMemberName("item-press")]
        ItemPress,

        /// <summary>outside-press</summary>
        [JsonStringEnumMemberName("outside-press")]
        OutsidePress,

        /// <summary>preset-press</summary>
        [JsonStringEnumMemberName("preset-press")]
        PresetPress,

        /// <summary>swipe</summary>
        [JsonStringEnumMemberName("swipe")]
        Swipe,

        /// <summary>trigger-press</summary>
        [JsonStringEnumMemberName("trigger-press")]
        TriggerPress,

        /// <summary>unmount</summary>
        [JsonStringEnumMemberName("unmount")]
        Unmount,

        /// <summary>window-blur</summary>
        [JsonStringEnumMemberName("window-blur")]
        WindowBlur,
    }

    /// <summary>The values UI SDK accepts for ApiOpenResultSource.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<ApiOpenResultSourceChoice>))]
    public enum ApiOpenResultSourceChoice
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

    /// <summary>The PopupResult&lt;DatePickerOpenChangeReason, never&gt; object.</summary>
    public sealed class PopupResultObject : JsObject
    {
        /// <summary>Why it closed, like `"escape-key"` or `"close-press"`. `"unmount"` when the component left the page while open, and `"imperative"` when the `signal` aborted.</summary>
        public Property<ApiOpenResultReasonChoice> Reason => Property<ApiOpenResultReasonChoice>(name: "reason");

        /// <summary>How the user closed it: `"mouse"`, `"touch"`, `"pen"`, `"keyboard"`, `"virtual"` or `"programmatic"`.</summary>
        public Property<ApiOpenResultSourceChoice> Source => Property<ApiOpenResultSourceChoice>(name: "source");
    }

    /// <summary>The AbortSignal object.</summary>
    public sealed class AbortSignalObject : JsObject
    {

    }

    /// <summary>The DatePickerChangeOptions&lt;DatePickerOpenChangeReason&gt; &amp; { signal?: AbortSignal | undefined; } object.</summary>
    public sealed class ApiOpenOptionsReasonEventSignalObject : JsObject
    {
        /// <summary>The reason passed to the change callback.</summary>
        public Property<ApiSetOpenOptionsReasonChoice?> Reason => Property<ApiSetOpenOptionsReasonChoice?>(name: "reason", optional: true);

        /// <summary>The event behind the change, if any, passed to the change callback.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event", optional: true, nullable: true);

        /// <summary>The event behind the change, if any, passed to the change callback.</summary>
        public Property<EventObject?> EventValueReference => Property<EventObject?>(name: "event", optional: true);

        /// <summary>Closes the popup, with reason `"imperative"`, when it aborts. An already aborted signal never opens it.</summary>
        public AbortSignalObject Signal => LiveObject<AbortSignalObject>(name: "signal", optional: true, nullable: true);

        /// <summary>Closes the popup, with reason `"imperative"`, when it aborts. An already aborted signal never opens it.</summary>
        public Property<AbortSignalObject?> SignalReference => Property<AbortSignalObject?>(name: "signal", optional: true);
    }

    /// <summary>The { getValue: () =&gt; DatePickerValue; setValue: (value: DatePickerValue, options?: DatePickerChangeOptions&lt;DatePickerValueChangeReason&gt; | undefined) =&gt; boolean; ... 10 more ...; toggle: (options?: DatePickerChangeOptions&lt;...&gt; | undefined) =&gt; boolean; } object.</summary>
    public sealed class ApiObject : JsObject
    {
        /// <summary>The selected value: an ISO date, a `[start, end]` range, or `null`.</summary>
        public MethodResult<NativeWebChoice<string, NativeWebPair<string, string>>?> GetValue() => Method<NativeWebChoice<string, NativeWebPair<string, string>>?>(name: "getValue");

        /// <summary>Selects a value. Returns false when canceled, unchanged, disabled, read-only, or holding a date people can't pick, like one past `max`.</summary>
        public MethodResult<bool> SetValue(Arg<NativeWebChoice<string, NativeWebPair<string, string>>?> @value) => Method<bool>([@value], name: "setValue");

        /// <summary>Selects a value. Returns false when canceled, unchanged, disabled, read-only, or holding a date people can't pick, like one past `max`.</summary>
        public MethodResult<bool> SetValue(Arg<NativeWebChoice<string, NativeWebPair<string, string>>?> @value, TypedSource<DatePickerChangeOptionsObject> @options) => Method<bool>([@value, (Arg<DatePickerChangeOptionsObject>)@options], name: "setValue");

        /// <summary>Selects nothing, as the Clear part does. Returns false when canceled or unchanged.</summary>
        public MethodResult<bool> Clear() => Method<bool>(name: "clear");

        /// <summary>Selects nothing, as the Clear part does. Returns false when canceled or unchanged.</summary>
        public MethodResult<bool> Clear(TypedSource<DatePickerChangeOptionsObject> @options) => Method<bool>([(Arg<DatePickerChangeOptionsObject>)@options], name: "clear");

        /// <summary>The first month the calendar shows, like `"2026-10"`.</summary>
        public MethodResult<string> GetMonth() => Method<string>(name: "getMonth");

        /// <summary>Shows a month first. Returns false when canceled or unchanged.</summary>
        public MethodResult<bool> SetMonth(Arg<string> @month) => Method<bool>([@month], name: "setMonth");

        /// <summary>Shows a month first. Returns false when canceled or unchanged.</summary>
        public MethodResult<bool> SetMonth(Arg<string> @month, TypedSource<DatePickerChangeOptionsObjectType> @options) => Method<bool>([@month, (Arg<DatePickerChangeOptionsObjectType>)@options], name: "setMonth");

        /// <summary>Shows the months before, as the Previous part does.</summary>
        public MethodResult<bool> Previous() => Method<bool>(name: "previous");

        /// <summary>Shows the months before, as the Previous part does.</summary>
        public MethodResult<bool> Previous(TypedSource<DatePickerChangeOptionsObjectType> @options) => Method<bool>([(Arg<DatePickerChangeOptionsObjectType>)@options], name: "previous");

        /// <summary>Shows the months after, as the Next part does.</summary>
        public MethodResult<bool> Next() => Method<bool>(name: "next");

        /// <summary>Shows the months after, as the Next part does.</summary>
        public MethodResult<bool> Next(TypedSource<DatePickerChangeOptionsObjectType> @options) => Method<bool>([(Arg<DatePickerChangeOptionsObjectType>)@options], name: "next");

        /// <summary>Focuses a date in the open calendar, turning the months to show it, or the date with the tab stop.</summary>
        public void Focus() => Method(name: "focus");

        /// <summary>Focuses a date in the open calendar, turning the months to show it, or the date with the tab stop.</summary>
        public void Focus(Arg<string> @date) => Method([@date], name: "focus");

        /// <summary>Whether the popup is open.</summary>
        public MethodResult<bool> IsOpen() => Method<bool>(name: "isOpen");

        /// <summary>Opens or closes the popup.</summary>
        public MethodResult<bool> SetOpen(Arg<bool> @open) => Method<bool>([@open], name: "setOpen");

        /// <summary>Opens or closes the popup.</summary>
        public MethodResult<bool> SetOpen(Arg<bool> @open, TypedSource<DatePickerChangeOptionsObjectTypeType> @options) => Method<bool>([@open, (Arg<DatePickerChangeOptionsObjectTypeType>)@options], name: "setOpen");

        /// <summary>Opens the popup, and resolves once it closes, with why and how. Resolves exactly once and never</summary>
        public MethodResult<PopupResultObject> Open() => MethodAsync<PopupResultObject>(name: "open");

        /// <summary>Opens the popup, and resolves once it closes, with why and how. Resolves exactly once and never</summary>
        public MethodResult<PopupResultObject> Open(TypedSource<ApiOpenOptionsReasonEventSignalObject> @options) => MethodAsync<PopupResultObject>([(Arg<ApiOpenOptionsReasonEventSignalObject>)@options], name: "open");

        /// <summary>Closes the popup. Returns false when the close was canceled or it was already closed.</summary>
        public MethodResult<bool> Close() => Method<bool>(name: "close");

        /// <summary>Closes the popup. Returns false when the close was canceled or it was already closed.</summary>
        public MethodResult<bool> Close(TypedSource<DatePickerChangeOptionsObjectTypeType> @options) => Method<bool>([(Arg<DatePickerChangeOptionsObjectTypeType>)@options], name: "close");

        /// <summary>Opens the popup if it's closed, and closes it if it's open.</summary>
        public MethodResult<bool> Toggle() => Method<bool>(name: "toggle");

        /// <summary>Opens the popup if it's closed, and closes it if it's open.</summary>
        public MethodResult<bool> Toggle(TypedSource<DatePickerChangeOptionsObjectTypeType> @options) => Method<bool>([(Arg<DatePickerChangeOptionsObjectTypeType>)@options], name: "toggle");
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

    /// <summary>The FocusOptions object.</summary>
    public sealed class FocusOptionsObject : JsObject
    {

    }

    /// <summary>The HTMLElement object.</summary>
    public sealed class HTMLElementObject : JsObject
    {
        /// <summary>The **`id`** property of the Element interface represents the element's identifier, reflecting the id global attribute.</summary>
        public Property<string> Id => Property<string>(name: "id");

        /// <summary>The **`tagName`** read-only property of the Element interface returns the tag name of the element on which it's called.</summary>
        public ReadOnly<string> TagName => ReadOnly<string>(name: "tagName");

        /// <summary>The **`getAttribute()`** method of the Element interface returns the value of a specified attribute on the element.</summary>
        public MethodResult<string?> GetAttribute(Arg<string> @qualifiedName) => Method<string?>([@qualifiedName], name: "getAttribute");

        /// <summary>The **`Element.hasAttribute()`** method returns a Boolean value indicating whether the specified element has the specified attribute or not.</summary>
        public MethodResult<bool> HasAttribute(Arg<string> @qualifiedName) => Method<bool>([@qualifiedName], name: "hasAttribute");

        /// <summary>[MDN Reference](https://developer.mozilla.org/docs/Web/API/Node/textContent)</summary>
        public Property<string> TextContent => Property<string>(name: "textContent");

        /// <summary>[MDN Reference](https://developer.mozilla.org/docs/Web/API/HTMLElement/focus)</summary>
        public void Focus() => Method(name: "focus");

        /// <summary>[MDN Reference](https://developer.mozilla.org/docs/Web/API/HTMLElement/focus)</summary>
        public void Focus(TypedSource<FocusOptionsObject> @options) => Method([(Arg<FocusOptionsObject>)@options], name: "focus");
    }

    /// <summary>The HTMLFormElement object.</summary>
    public sealed class HTMLFormElementObject : JsObject
    {
        /// <summary>The **`HTMLFormElement.length`** read-only property returns the number of controls in the &lt;form&gt; element.</summary>
        public ReadOnly<double> Length => ReadOnly<double>(name: "length");

        /// <summary>The **`HTMLFormElement.name`** property represents the name of the current &lt;form&gt; element as a string.</summary>
        public Property<string> Name => Property<string>(name: "name");

        /// <summary>The **`checkValidity()`** method of the HTMLFormElement interface returns a boolean value which indicates if all associated controls meet any constraint validation rules applied to them. The method also fires an invalid event on each invalid element, but not on the form element itself. Because there's no default browser behavior for checkValidity(), canceling this invalid event has no effect.</summary>
        public MethodResult<bool> CheckValidity() => Method<bool>(name: "checkValidity");

        /// <summary>The **`reportValidity()`** method of the HTMLFormElement interface performs the same validity checking steps as the checkValidity() method. In addition, for each invalid event that was fired and not canceled, the browser displays the problem to the user.</summary>
        public MethodResult<bool> ReportValidity() => Method<bool>(name: "reportValidity");

        /// <summary>The HTMLFormElement method **`requestSubmit()`** requests that the form be submitted using a specific submit button.</summary>
        public void RequestSubmit() => Method(name: "requestSubmit");

        /// <summary>The HTMLFormElement method **`requestSubmit()`** requests that the form be submitted using a specific submit button.</summary>
        public void RequestSubmit(TypedSource<HTMLElementObject> @submitter) => Method([(Arg<HTMLElementObject>)@submitter], name: "requestSubmit");

        /// <summary>The **`id`** property of the Element interface represents the element's identifier, reflecting the id global attribute.</summary>
        public Property<string> Id => Property<string>(name: "id");

        /// <summary>The **`tagName`** read-only property of the Element interface returns the tag name of the element on which it's called.</summary>
        public ReadOnly<string> TagName => ReadOnly<string>(name: "tagName");

        /// <summary>The **`getAttribute()`** method of the Element interface returns the value of a specified attribute on the element.</summary>
        public MethodResult<string?> GetAttribute(Arg<string> @qualifiedName) => Method<string?>([@qualifiedName], name: "getAttribute");

        /// <summary>The **`Element.hasAttribute()`** method returns a Boolean value indicating whether the specified element has the specified attribute or not.</summary>
        public MethodResult<bool> HasAttribute(Arg<string> @qualifiedName) => Method<bool>([@qualifiedName], name: "hasAttribute");

        /// <summary>[MDN Reference](https://developer.mozilla.org/docs/Web/API/Node/textContent)</summary>
        public Property<string> TextContent => Property<string>(name: "textContent");

        /// <summary>[MDN Reference](https://developer.mozilla.org/docs/Web/API/HTMLElement/focus)</summary>
        public void Focus() => Method(name: "focus");

        /// <summary>[MDN Reference](https://developer.mozilla.org/docs/Web/API/HTMLElement/focus)</summary>
        public void Focus(TypedSource<FocusOptionsObject> @options) => Method([(Arg<FocusOptionsObject>)@options], name: "focus");
    }

    /// <summary>The Node object.</summary>
    public sealed class NodeObject : JsObject
    {
        /// <summary>The **`textContent`** property of the Node interface represents the text content of the node and its descendants.</summary>
        public Property<string?> TextContent => Property<string?>(name: "textContent");
    }

    /// <summary>The NodeList object.</summary>
    public sealed class NodeListObject : JsObject
    {
        /// <summary>The **`NodeList.length`** property returns the number of items in a NodeList.</summary>
        public ReadOnly<double> Length => ReadOnly<double>(name: "length");

        /// <summary>Returns a node from a NodeList by index. This method doesn't throw exceptions as long as you provide arguments. A value of null is returned if the index is out of range, and a TypeError is thrown if no argument is provided.</summary>
        public NodeObject Item(Arg<double> @index) => ReturnedObject<NodeObject>([@index], name: "item", nullable: true);
    }

    /// <summary>The values UI SDK accepts for Mode.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<ModeChoice>))]
    public enum ModeChoice
    {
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

    /// <summary>The values UI SDK accepts for Presentation.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<PresentationChoice>))]
    public enum PresentationChoice
    {
        /// <summary>auto</summary>
        [JsonStringEnumMemberName("auto")]
        Auto,

        /// <summary>popover</summary>
        [JsonStringEnumMemberName("popover")]
        Popover,

        /// <summary>sheet</summary>
        [JsonStringEnumMemberName("sheet")]
        Sheet,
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

    /// <summary>The ValidityState object.</summary>
    public sealed class ValidityStateObject : JsObject
    {
        /// <summary>The read-only **`badInput`** property of the ValidityState interface indicates if the user has provided input that the browser is unable to convert. For example, if you have a number input element whose content is a string.</summary>
        public ReadOnly<bool> BadInput => ReadOnly<bool>(name: "badInput");

        /// <summary>The read-only **`customError`** property of the ValidityState interface returns true if an element doesn't meet the validation required in the custom validity set by the element's setCustomValidity() method.</summary>
        public ReadOnly<bool> CustomError => ReadOnly<bool>(name: "customError");

        /// <summary>The read-only **`patternMismatch`** property of the ValidityState interface indicates if the value of an &lt;input&gt;, after having been edited by the user, does not conform to the constraints set by the element's pattern attribute.</summary>
        public ReadOnly<bool> PatternMismatch => ReadOnly<bool>(name: "patternMismatch");

        /// <summary>The read-only **`rangeOverflow`** property of the ValidityState interface indicates if the value of an &lt;input&gt;, after having been edited by the user, does not conform to the constraints set by the element's max attribute.</summary>
        public ReadOnly<bool> RangeOverflow => ReadOnly<bool>(name: "rangeOverflow");

        /// <summary>The read-only **`rangeUnderflow`** property of the ValidityState interface indicates if the value of an &lt;input&gt;, after having been edited by the user, does not conform to the constraints set by the element's min attribute.</summary>
        public ReadOnly<bool> RangeUnderflow => ReadOnly<bool>(name: "rangeUnderflow");

        /// <summary>The read-only **`stepMismatch`** property of the ValidityState interface indicates if the value of an &lt;input&gt;, after having been edited by the user, does not conform to the constraints set by the element's step attribute.</summary>
        public ReadOnly<bool> StepMismatch => ReadOnly<bool>(name: "stepMismatch");

        /// <summary>The read-only **`tooLong`** property of the ValidityState interface indicates if the value of an &lt;input&gt; or &lt;textarea&gt;, after having been edited by the user, exceeds the maximum code-unit length established by the element's maxlength attribute.</summary>
        public ReadOnly<bool> TooLong => ReadOnly<bool>(name: "tooLong");

        /// <summary>The read-only **`tooShort`** property of the ValidityState interface indicates if the value of an &lt;input&gt;, &lt;button&gt;, &lt;select&gt;, &lt;output&gt;, &lt;fieldset&gt; or &lt;textarea&gt;, after having been edited by the user, is less than the minimum code-unit length established by the element's minlength attribute.</summary>
        public ReadOnly<bool> TooShort => ReadOnly<bool>(name: "tooShort");

        /// <summary>The read-only **`typeMismatch`** property of the ValidityState interface indicates if the value of an &lt;input&gt;, after having been edited by the user, does not conform to the constraints set by the element's type attribute.</summary>
        public ReadOnly<bool> TypeMismatch => ReadOnly<bool>(name: "typeMismatch");

        /// <summary>The read-only **`valid`** property of the ValidityState interface indicates if the value of an &lt;input&gt; element meets all its validation constraints, and is therefore considered to be valid.</summary>
        public ReadOnly<bool> Valid => ReadOnly<bool>(name: "valid");

        /// <summary>The read-only **`valueMissing`** property of the ValidityState interface indicates if a required control, such as an &lt;input&gt;, &lt;select&gt;, or &lt;textarea&gt;, has an empty value.</summary>
        public ReadOnly<bool> ValueMissing => ReadOnly<bool>(name: "valueMissing");
    }

    /// <summary>The values UI SDK accepts for DismissattemptEventDetailReason.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<DismissattemptEventDetailReasonChoice>))]
    public enum DismissattemptEventDetailReasonChoice
    {
        /// <summary>back</summary>
        [JsonStringEnumMemberName("back")]
        Back,

        /// <summary>escape-key</summary>
        [JsonStringEnumMemberName("escape-key")]
        EscapeKey,

        /// <summary>outside-press</summary>
        [JsonStringEnumMemberName("outside-press")]
        OutsidePress,

        /// <summary>swipe</summary>
        [JsonStringEnumMemberName("swipe")]
        Swipe,
    }

    /// <summary>The Event | PointerEvent | MouseEvent | KeyboardEvent | TouchEvent object.</summary>
    public sealed class DismissattemptEventDetailEventObject : JsObject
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

    /// <summary>The { reason: "outside-press"; event?: MouseEvent | undefined; } | { reason: "escape-key"; event?: KeyboardEvent | undefined; } | { reason: "back"; event?: Event | undefined; } | { ...; } object.</summary>
    public sealed class DismissAttemptDetail : JsObject
    {
        /// <summary>How the user tried to dismiss it, like `"escape-key"`.</summary>
        public Property<DismissattemptEventDetailReasonChoice> Reason => Property<DismissattemptEventDetailReasonChoice>(name: "reason");

        /// <summary>The DOM event behind it.</summary>
        public DismissattemptEventDetailEventObject EventValue => LiveObject<DismissattemptEventDetailEventObject>(name: "event", optional: true, nullable: true);

        /// <summary>The DOM event behind it.</summary>
        public Property<DismissattemptEventDetailEventObject?> EventValueReference => Property<DismissattemptEventDetailEventObject?>(name: "event", optional: true);
    }

    /// <summary>The values UI SDK accepts for DismissattemptEventDetailValueReason.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<DismissattemptEventDetailValueReasonChoice>))]
    public enum DismissattemptEventDetailValueReasonChoice
    {
        /// <summary>outside-press</summary>
        [JsonStringEnumMemberName("outside-press")]
        OutsidePress,
    }

    /// <summary>The UiDismissAttemptEvent&lt;DatePickerDismissReason&gt; object.</summary>
    public sealed class DismissAttemptEventArgs : JsObject
    {
        /// <summary>The read-only **`detail`** property of the CustomEvent interface returns any data passed when initializing the event.</summary>
        public DismissAttemptDetail Detail => LiveObject<DismissAttemptDetail>(name: "detail");

        /// <summary>The read-only **`detail`** property of the CustomEvent interface returns any data passed when initializing the event.</summary>
        public ReadOnly<DismissAttemptDetail> DetailReference => ReadOnly<DismissAttemptDetail>(name: "detail");

        /// <summary>The **`defaultPrevented`** read-only property of the Event interface returns a boolean value indicating whether or not the call to Event.preventDefault() canceled the event.</summary>
        public ReadOnly<bool> DefaultPrevented => ReadOnly<bool>(name: "defaultPrevented");

        /// <summary>The **`type`** read-only property of the Event interface returns a string containing the event's type. It is set when the event is constructed and is the name commonly used to refer to the specific event, such as click, load, or error.</summary>
        public ReadOnly<string> Type => ReadOnly<string>(name: "type");

        /// <summary>The **`preventDefault()`** method of the Event interface tells the user agent that the event is being explicitly handled, so its default action, such as page scrolling, link navigation, or pasting text, should not be taken.</summary>
        public void PreventDefault() => Method(name: "preventDefault");

        /// <summary>The **`stopPropagation()`** method of the Event interface prevents further propagation of the current event in the capturing and bubbling phases. It does not, however, prevent any default behaviors from occurring; for instance, clicks on links are still processed. If you want to stop those behaviors, see the preventDefault() method. It also does not prevent propagation to other event-handlers of the current element. If you want to stop those, see stopImmediatePropagation().</summary>
        public void StopPropagation() => Method(name: "stopPropagation");
    }

    /// <summary>The Event | MouseEvent | FocusEvent | KeyboardEvent object.</summary>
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

    /// <summary>The UiChangeDetail&lt;string, { reason: "imperative"; event?: undefined; source: ChangeSource; cancel: () =&gt; void; readonly canceled: boolean; } | { reason: "item-press"; event?: MouseEvent | KeyboardEvent | undefined; source: ChangeSource; cancel: () =&gt; void; readonly canceled: boolean; } | ... 5 more ... | { ...; }&gt; object.</summary>
    public sealed class MonthChangeDetail : JsObject
    {
        /// <summary>Why it changed, like `"escape-key"`.</summary>
        public Property<ApiSetMonthOptionsReasonChoice> Reason => Property<ApiSetMonthOptionsReasonChoice>(name: "reason");

        /// <summary>The DOM event behind it, typed by `reason`. Undefined for controllers and cascades.</summary>
        public MonthchangeEventDetailEventObject EventValue => LiveObject<MonthchangeEventDetailEventObject>(name: "event", optional: true, nullable: true);

        /// <summary>The DOM event behind it, typed by `reason`. Undefined for controllers and cascades.</summary>
        public Property<MonthchangeEventDetailEventObject?> EventValueReference => Property<MonthchangeEventDetailEventObject?>(name: "event", optional: true);

        /// <summary>How the user caused it: `"mouse"`, `"touch"`, `"pen"`, `"keyboard"`, `"virtual"` (a click with no pointer or key behind it, which may be assistive technology), `"agent"` (an AI agent's call through `@ui-sdk/core/agent`) or `"programmatic"`. For analytics and focus choices, never for behavior.</summary>
        public Property<ApiOpenResultSourceChoice> Source => Property<ApiOpenResultSourceChoice>(name: "source");

        /// <summary>Accesses value.</summary>
        public Property<string> Value => Property<string>(name: "value");
    }

    /// <summary>The values UI SDK accepts for MonthchangeEventDetailValueReason.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<MonthchangeEventDetailValueReasonChoice>))]
    public enum MonthchangeEventDetailValueReasonChoice
    {
        /// <summary>imperative</summary>
        [JsonStringEnumMemberName("imperative")]
        Imperative,
    }

    /// <summary>The UiChangeEvent&lt;string, DatePickerMonthChangeReason&gt; object.</summary>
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

    /// <summary>The Event | PointerEvent | MouseEvent | FocusEvent | KeyboardEvent | SubmitEvent | TouchEvent object.</summary>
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

    /// <summary>The UiChangeDetail&lt;boolean, { reason: "trigger-press"; event?: MouseEvent | KeyboardEvent | TouchEvent | undefined; source: ChangeSource; cancel: () =&gt; void; readonly canceled: boolean; } | ... 10 more ... | { ...; }&gt; object.</summary>
    public sealed class OpenChangeDetail : JsObject
    {
        /// <summary>Why it changed, like `"escape-key"`.</summary>
        public Property<ApiSetOpenOptionsReasonChoice> Reason => Property<ApiSetOpenOptionsReasonChoice>(name: "reason");

        /// <summary>The DOM event behind it, typed by `reason`. Undefined for controllers and cascades.</summary>
        public OpenchangeEventDetailEventObject EventValue => LiveObject<OpenchangeEventDetailEventObject>(name: "event", optional: true, nullable: true);

        /// <summary>The DOM event behind it, typed by `reason`. Undefined for controllers and cascades.</summary>
        public Property<OpenchangeEventDetailEventObject?> EventValueReference => Property<OpenchangeEventDetailEventObject?>(name: "event", optional: true);

        /// <summary>How the user caused it: `"mouse"`, `"touch"`, `"pen"`, `"keyboard"`, `"virtual"` (a click with no pointer or key behind it, which may be assistive technology), `"agent"` (an AI agent's call through `@ui-sdk/core/agent`) or `"programmatic"`. For analytics and focus choices, never for behavior.</summary>
        public Property<ApiOpenResultSourceChoice> Source => Property<ApiOpenResultSourceChoice>(name: "source");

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

    /// <summary>The UiChangeEvent&lt;boolean, DatePickerOpenChangeReason&gt; object.</summary>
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

    /// <summary>The UiChangeDetail&lt;DatePickerValue, { reason: "imperative"; event?: undefined; source: ChangeSource; cancel: () =&gt; void; readonly canceled: boolean; } | { reason: "item-press"; event?: MouseEvent | ... 1 more ... | undefined; source: ChangeSource; cancel: () =&gt; void; readonly canceled: boolean; } | ... 4 more ... | { ..... object.</summary>
    public sealed class ValueChangeDetail : JsObject
    {
        /// <summary>Why it changed, like `"escape-key"`.</summary>
        public Property<ApiSetValueOptionsReasonChoice> Reason => Property<ApiSetValueOptionsReasonChoice>(name: "reason");

        /// <summary>The DOM event behind it, typed by `reason`. Undefined for controllers and cascades.</summary>
        public MonthchangeEventDetailEventObject EventValue => LiveObject<MonthchangeEventDetailEventObject>(name: "event", optional: true, nullable: true);

        /// <summary>The DOM event behind it, typed by `reason`. Undefined for controllers and cascades.</summary>
        public Property<MonthchangeEventDetailEventObject?> EventValueReference => Property<MonthchangeEventDetailEventObject?>(name: "event", optional: true);

        /// <summary>How the user caused it: `"mouse"`, `"touch"`, `"pen"`, `"keyboard"`, `"virtual"` (a click with no pointer or key behind it, which may be assistive technology), `"agent"` (an AI agent's call through `@ui-sdk/core/agent`) or `"programmatic"`. For analytics and focus choices, never for behavior.</summary>
        public Property<ApiOpenResultSourceChoice> Source => Property<ApiOpenResultSourceChoice>(name: "source");

        /// <summary>Accesses value.</summary>
        public Property<NativeWebChoice<string, NativeWebPair<string, string>>?> Value => Property<NativeWebChoice<string, NativeWebPair<string, string>>?>(name: "value");
    }

    /// <summary>The UiChangeEvent&lt;DatePickerValue, DatePickerValueChangeReason&gt; object.</summary>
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

/// <summary>Builds the server-rendered ui-date-picker element.</summary>
public sealed partial class NativeWebDatePickerMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-date-picker");

    internal NativeWebDatePickerMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebDatePickerMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebDatePickerMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebDatePickerMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The first month shown, like `"2026-10"`. Pass it to control the calendar.</summary>
    public NativeWebDatePickerMarkup Month(string value)
    {
        Markup.Set("month", value);
        return this;
    }

    /// <summary>The first month it shows, when uncontrolled. Defaults to the selected date's month, else today's.</summary>
    public NativeWebDatePickerMarkup DefaultMonth(string value)
    {
        Markup.Set("default-month", value);
        return this;
    }

    /// <summary>The earliest date that can be picked. Keys stop there, and Previous stops at its month.</summary>
    public NativeWebDatePickerMarkup Min(string value)
    {
        Markup.Set("min", value);
        return this;
    }

    /// <summary>The latest date that can be picked.</summary>
    public NativeWebDatePickerMarkup Max(string value)
    {
        Markup.Set("max", value);
        return this;
    }

    /// <summary>Dates that can't be picked, like booked days, as data: ISO dates, `{ from, to }`, `{ weekday: [0, 6] }` for weekends, `{ before }`, `{ after }`, or a function. They stay focusable, so keyboard users hear them. In the attribute, separate values with commas.</summary>
    public NativeWebDatePickerMarkup Unavailable(string value)
    {
        Markup.Set("unavailable", value);
        return this;
    }

    /// <summary>Whether nothing can be picked or focused.</summary>
    public NativeWebDatePickerMarkup Disabled(bool value)
    {
        Markup.Presence("disabled", value);
        return this;
    }

    /// <summary>Whether dates can be focused but not picked.</summary>
    public NativeWebDatePickerMarkup ReadOnly(bool value)
    {
        Markup.Boolean("read-only", value);
        return this;
    }

    /// <summary>How many months show side by side, each in its own grid.</summary>
    public NativeWebDatePickerMarkup Months(double value)
    {
        Markup.Number("months", value);
        return this;
    }

    /// <summary>Whether Previous, Next and keys turn one month, or all the months shown.</summary>
    public NativeWebDatePickerMarkup PageBy(NativeWebDatePickerPageByOption value)
    {
        Markup.Set("page-by", value switch
        {
            NativeWebDatePickerPageByOption.Month => "month",
            NativeWebDatePickerPageByOption.Page => "page",
            _ => throw new ArgumentOutOfRangeException(nameof(value))
        });
        return this;
    }

    /// <summary>The language of the names and labels. Defaults to the page's `lang`, then the browser's.</summary>
    public NativeWebDatePickerMarkup Locale(string value)
    {
        Markup.Set("locale", value);
        return this;
    }

    /// <summary>The first day of the week, 0 for Sunday. Defaults to the locale's.</summary>
    public NativeWebDatePickerMarkup WeekStartsOn(double value)
    {
        Markup.Number("week-starts-on", value);
        return this;
    }

    /// <summary>How weekday headers are written.</summary>
    public NativeWebDatePickerMarkup WeekdayFormat(NativeWebDatePickerWeekdayFormatOption value)
    {
        Markup.Set("weekday-format", value switch
        {
            NativeWebDatePickerWeekdayFormatOption.Narrow => "narrow",
            NativeWebDatePickerWeekdayFormatOption.Short => "short",
            NativeWebDatePickerWeekdayFormatOption.Long => "long",
            _ => throw new ArgumentOutOfRangeException(nameof(value))
        });
        return this;
    }

    /// <summary>How month names are written, in the heading and the month select.</summary>
    public NativeWebDatePickerMarkup MonthFormat(NativeWebDatePickerMonthFormatOption value)
    {
        Markup.Set("month-format", value switch
        {
            NativeWebDatePickerMonthFormatOption.Narrow => "narrow",
            NativeWebDatePickerMonthFormatOption.Short => "short",
            NativeWebDatePickerMonthFormatOption.Long => "long",
            _ => throw new ArgumentOutOfRangeException(nameof(value))
        });
        return this;
    }

    /// <summary>Whether every month shows six weeks, so the calendar doesn't change height.</summary>
    public NativeWebDatePickerMarkup FixedWeeks(bool value)
    {
        Markup.Boolean("fixed-weeks", value);
        return this;
    }

    /// <summary>Whether the days of the months before and after show at the edges.</summary>
    public NativeWebDatePickerMarkup ShowOutsideDays(bool value)
    {
        Markup.Boolean("show-outside-days", value);
        return this;
    }

    /// <summary>Today's date, for `aria-current` and the starting month. Defaults to today in `timeZone`, read on the client.</summary>
    public NativeWebDatePickerMarkup Today(string value)
    {
        Markup.Set("today", value);
        return this;
    }

    /// <summary>The time zone that says what day today is, like `"America/New_York"`. Defaults to the browser's.</summary>
    public NativeWebDatePickerMarkup TimeZone(string value)
    {
        Markup.Set("time-zone", value);
        return this;
    }

    /// <summary>The fewest days a range can span, counting both ends.</summary>
    public NativeWebDatePickerMarkup MinDays(double value)
    {
        Markup.Number("min-days", value);
        return this;
    }

    /// <summary>The most days a range can span, counting both ends.</summary>
    public NativeWebDatePickerMarkup MaxDays(double value)
    {
        Markup.Number("max-days", value);
        return this;
    }

    /// <summary>Whether a range may hold unavailable dates, like a stay over a booked night.</summary>
    public NativeWebDatePickerMarkup AllowUnavailable(bool value)
    {
        Markup.Boolean("allow-unavailable", value);
        return this;
    }

    /// <summary>Renders the popup into this element instead of in place, like a container inside a shadow root or an iframe. On web components, a CSS selector. Nested popups stay inside their parent.</summary>
    public NativeWebDatePickerMarkup Container(string value)
    {
        Markup.Set("container", value);
        return this;
    }

    /// <summary>How many dates it selects: one, or a range from a start to an end, with an input for each.</summary>
    public NativeWebDatePickerMarkup Mode(NativeWebDatePickerModeOption value)
    {
        Markup.Set("mode", value switch
        {
            NativeWebDatePickerModeOption.Single => "single",
            NativeWebDatePickerModeOption.Range => "range",
            _ => throw new ArgumentOutOfRangeException(nameof(value))
        });
        return this;
    }

    /// <summary>The selected value: an ISO date, `[start, end]` in range mode, or `null`. Pass it to control the date picker. In the attribute, separate values with commas.</summary>
    public NativeWebDatePickerMarkup Value(string value)
    {
        Markup.Set("value", value);
        return this;
    }

    /// <summary>The value it starts with, when uncontrolled, and goes back to when its form resets. In the attribute, separate values with commas.</summary>
    public NativeWebDatePickerMarkup DefaultValue(string value)
    {
        Markup.Set("default-value", value);
        return this;
    }

    /// <summary>Whether the popup is open. Pass it to control the popup.</summary>
    public NativeWebDatePickerMarkup Open(bool value)
    {
        Markup.Boolean("open", value);
        return this;
    }

    /// <summary>Whether the popup starts open, when uncontrolled.</summary>
    public NativeWebDatePickerMarkup DefaultOpen(bool value)
    {
        Markup.Boolean("default-open", value);
        return this;
    }

    /// <summary>Whether picking a date, or a range's end, or pressing a preset closes the popup.</summary>
    public NativeWebDatePickerMarkup CloseOnSelect(bool value)
    {
        Markup.Boolean("close-on-select", value);
        return this;
    }

    /// <summary>How the popup presents. `"sheet"` slides it up from the bottom of the screen, and `"auto"` does that on small touch screens.</summary>
    public NativeWebDatePickerMarkup Presentation(NativeWebDatePickerPresentationOption value)
    {
        Markup.Set("presentation", value switch
        {
            NativeWebDatePickerPresentationOption.Popover => "popover",
            NativeWebDatePickerPresentationOption.Sheet => "sheet",
            NativeWebDatePickerPresentationOption.Auto => "auto",
            _ => throw new ArgumentOutOfRangeException(nameof(value))
        });
        return this;
    }

    /// <summary>The name the date submits under, as an ISO date. In range mode, both ends submit under it unless `startName` and `endName` are set.</summary>
    public NativeWebDatePickerMarkup Name(string value)
    {
        Markup.Set("name", value);
        return this;
    }

    /// <summary>The name a range's start submits under.</summary>
    public NativeWebDatePickerMarkup StartName(string value)
    {
        Markup.Set("start-name", value);
        return this;
    }

    /// <summary>The name a range's end submits under.</summary>
    public NativeWebDatePickerMarkup EndName(string value)
    {
        Markup.Set("end-name", value);
        return this;
    }

    /// <summary>The id of the form it belongs to, when it isn't inside it.</summary>
    public NativeWebDatePickerMarkup Form(string value)
    {
        Markup.Set("form", value);
        return this;
    }

    /// <summary>Whether a date must be entered before its form submits.</summary>
    public NativeWebDatePickerMarkup Required(bool value)
    {
        Markup.Presence("required", value);
        return this;
    }

    /// <summary>Whether Escape, an outside press, focus or the window leaving, Android's back gesture and a sheet's swipe can close it. Triggers, Close parts and the controller always can. Pass `false` while it holds unsaved work, and ask in `dismissattempt`.</summary>
    public NativeWebDatePickerMarkup Dismissible(bool value)
    {
        Markup.Boolean("dismissible", value);
        return this;
    }

    /// <summary>Logs every change to the console, with its reason and what caused it.</summary>
    public NativeWebDatePickerMarkup Debug(bool value)
    {
        Markup.Boolean("debug", value);
        return this;
    }

    /// <summary>Appends a ui-date-picker-content in the documented composition.</summary>
    public NativeWebDatePickerMarkup Content(Action<NativeWebDatePickerContentMarkup> configure)
    {
        var part = new NativeWebDatePickerContentMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }

    /// <summary>Appends a ui-date-picker-hint in the documented composition.</summary>
    public NativeWebDatePickerMarkup Hint(Action<NativeWebDatePickerHintMarkup> configure)
    {
        var part = new NativeWebDatePickerHintMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }

    /// <summary>Appends a ui-date-picker-input in the documented composition.</summary>
    public NativeWebDatePickerMarkup Input(Action<NativeWebDatePickerInputMarkup> configure)
    {
        var part = new NativeWebDatePickerInputMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }

    /// <summary>Appends a ui-date-picker-trigger in the documented composition.</summary>
    public NativeWebDatePickerMarkup Trigger(Action<NativeWebDatePickerTriggerMarkup> configure)
    {
        var part = new NativeWebDatePickerTriggerMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }
}

/// <summary>Values for page-by.</summary>
public enum NativeWebDatePickerPageByOption
{
    /// <summary>month</summary>
    Month,
    /// <summary>page</summary>
    Page
}

/// <summary>Values for weekday-format.</summary>
public enum NativeWebDatePickerWeekdayFormatOption
{
    /// <summary>narrow</summary>
    Narrow,
    /// <summary>short</summary>
    Short,
    /// <summary>long</summary>
    Long
}

/// <summary>Values for month-format.</summary>
public enum NativeWebDatePickerMonthFormatOption
{
    /// <summary>narrow</summary>
    Narrow,
    /// <summary>short</summary>
    Short,
    /// <summary>long</summary>
    Long
}

/// <summary>Values for mode.</summary>
public enum NativeWebDatePickerModeOption
{
    /// <summary>single</summary>
    Single,
    /// <summary>range</summary>
    Range
}

/// <summary>Values for presentation.</summary>
public enum NativeWebDatePickerPresentationOption
{
    /// <summary>popover</summary>
    Popover,
    /// <summary>sheet</summary>
    Sheet,
    /// <summary>auto</summary>
    Auto
}

/// <summary>Part of `&lt;ui-date-picker&gt;`.</summary>
public sealed partial class NativeWebDatePickerClear : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-date-picker-clear element.</summary>
public sealed partial class NativeWebDatePickerClearMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-date-picker-clear");

    internal NativeWebDatePickerClearMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebDatePickerClearMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebDatePickerClearMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebDatePickerClearMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-date-picker&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebDatePickerClearMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }
}

/// <summary>Part of `&lt;ui-date-picker&gt;`.</summary>
public sealed partial class NativeWebDatePickerContent : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>How the popup lines up with the anchor along that side. `start` and `end` follow the reading direction. How the popup lines up with the input along that side.</summary>
    public Property<AlignChoice?> Align => Property<AlignChoice?>(name: "align");

    /// <summary>Shift along the anchor, in pixels. Shift along the input, in pixels.</summary>
    public Property<double?> AlignOffset => Property<double?>(name: "alignOffset");

    /// <summary>Positions the popup against this instead of its trigger: an element, a CSS selector, a point like `{ x, y }`, or anything with `getBoundingClientRect()`. It's read on every check, so it can move. A controller's `open({ anchor })` wins for that open.</summary>
    public Property<string?> Anchor => Property<string?>(name: "anchor");

    /// <summary>Space to keep between the arrow and the popup's corners, in pixels.</summary>
    public Property<double?> ArrowPadding => Property<double?>(name: "arrowPadding");

    /// <summary>Space to keep from the viewport edges, in pixels.</summary>
    public Property<double?> CollisionPadding => Property<double?>(name: "collisionPadding");

    /// <summary>Renders the popup into this element instead of in place, like a container inside a shadow root or an iframe. On web components, a CSS selector. Nested popups stay inside their parent.</summary>
    public Property<string?> Container => Property<string?>(name: "container");

    /// <summary>Where focus goes when the popup closes while focus is inside it.</summary>
    public Property<FinalFocusChoice?> FinalFocusAsChoice => Property<FinalFocusChoice?>(name: "finalFocus");

    /// <summary>Where focus goes when the popup closes while focus is inside it.</summary>
    public HTMLElementObject FinalFocusHTMLElementObject => LiveObject<HTMLElementObject>(name: "finalFocus", nullable: true);

    /// <summary>Where focus goes when the popup closes while focus is inside it.</summary>
    public Property<HTMLElementObject?> FinalFocusHTMLElementObjectReference => Property<HTMLElementObject?>(name: "finalFocus");

    /// <summary>Where focus goes when the popup closes while focus is inside it.</summary>
    public Property<string?> FinalFocusText => Property<string?>(name: "finalFocus");

    /// <summary>Where focus goes when the popup closes while focus is inside it.</summary>
    public Callback<FinalFocusCallbackArguments, HTMLElementObject?> FinalFocusCallback => Callback<FinalFocusCallbackArguments, HTMLElementObject?>(name: "finalFocus");

    /// <summary>Whether the popup stays in the page, hidden, while closed. Its content keeps its state between opens.</summary>
    public Property<bool> KeepMounted => Property<bool>(name: "keepMounted");

    /// <summary>Which side of the anchor the popup opens on. Flips to the other side when there isn't room. Which side of the input the popup opens on.</summary>
    public Property<SideChoice?> Side => Property<SideChoice?>(name: "side");

    /// <summary>Gap between the anchor and the popup, in pixels. Gap between the input and the popup, in pixels.</summary>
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

    /// <summary>The values UI SDK accepts for FinalFocus.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<FinalFocusChoice>))]
    public enum FinalFocusChoice
    {
        /// <summary>none</summary>
        [JsonStringEnumMemberName("none")]
        None,

        /// <summary>trigger</summary>
        [JsonStringEnumMemberName("trigger")]
        Trigger,
    }

    /// <summary>The FocusOptions object.</summary>
    public sealed class FocusOptionsObject : JsObject
    {

    }

    /// <summary>The HTMLElement object.</summary>
    public sealed class HTMLElementObject : JsObject
    {
        /// <summary>The **`id`** property of the Element interface represents the element's identifier, reflecting the id global attribute.</summary>
        public Property<string> Id => Property<string>(name: "id");

        /// <summary>The **`tagName`** read-only property of the Element interface returns the tag name of the element on which it's called.</summary>
        public ReadOnly<string> TagName => ReadOnly<string>(name: "tagName");

        /// <summary>The **`getAttribute()`** method of the Element interface returns the value of a specified attribute on the element.</summary>
        public MethodResult<string?> GetAttribute(Arg<string> @qualifiedName) => Method<string?>([@qualifiedName], name: "getAttribute");

        /// <summary>The **`Element.hasAttribute()`** method returns a Boolean value indicating whether the specified element has the specified attribute or not.</summary>
        public MethodResult<bool> HasAttribute(Arg<string> @qualifiedName) => Method<bool>([@qualifiedName], name: "hasAttribute");

        /// <summary>[MDN Reference](https://developer.mozilla.org/docs/Web/API/Node/textContent)</summary>
        public Property<string> TextContent => Property<string>(name: "textContent");

        /// <summary>[MDN Reference](https://developer.mozilla.org/docs/Web/API/HTMLElement/focus)</summary>
        public void Focus() => Method(name: "focus");

        /// <summary>[MDN Reference](https://developer.mozilla.org/docs/Web/API/HTMLElement/focus)</summary>
        public void Focus(TypedSource<FocusOptionsObject> @options) => Method([(Arg<FocusOptionsObject>)@options], name: "focus");
    }

    /// <summary>Arguments passed to finalFocus.</summary>
    public sealed class FinalFocusCallbackArguments : JsObject
    {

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

/// <summary>Builds the server-rendered ui-date-picker-content element.</summary>
public sealed partial class NativeWebDatePickerContentMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-date-picker-content");

    internal NativeWebDatePickerContentMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebDatePickerContentMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebDatePickerContentMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebDatePickerContentMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>Which side of the anchor the popup opens on. Flips to the other side when there isn't room. Which side of the input the popup opens on.</summary>
    public NativeWebDatePickerContentMarkup Side(NativeWebDatePickerContentSideOption value)
    {
        Markup.Set("side", value switch
        {
            NativeWebDatePickerContentSideOption.Top => "top",
            NativeWebDatePickerContentSideOption.Bottom => "bottom",
            NativeWebDatePickerContentSideOption.Left => "left",
            NativeWebDatePickerContentSideOption.Right => "right",
            NativeWebDatePickerContentSideOption.Start => "start",
            NativeWebDatePickerContentSideOption.End => "end",
            _ => throw new ArgumentOutOfRangeException(nameof(value))
        });
        return this;
    }

    /// <summary>How the popup lines up with the anchor along that side. `start` and `end` follow the reading direction. How the popup lines up with the input along that side.</summary>
    public NativeWebDatePickerContentMarkup Align(NativeWebDatePickerContentAlignOption value)
    {
        Markup.Set("align", value switch
        {
            NativeWebDatePickerContentAlignOption.Center => "center",
            NativeWebDatePickerContentAlignOption.Start => "start",
            NativeWebDatePickerContentAlignOption.End => "end",
            _ => throw new ArgumentOutOfRangeException(nameof(value))
        });
        return this;
    }

    /// <summary>Gap between the anchor and the popup, in pixels. Gap between the input and the popup, in pixels.</summary>
    public NativeWebDatePickerContentMarkup SideOffset(double value)
    {
        Markup.Number("side-offset", value);
        return this;
    }

    /// <summary>Shift along the anchor, in pixels. Shift along the input, in pixels.</summary>
    public NativeWebDatePickerContentMarkup AlignOffset(double value)
    {
        Markup.Number("align-offset", value);
        return this;
    }

    /// <summary>Space to keep from the viewport edges, in pixels.</summary>
    public NativeWebDatePickerContentMarkup CollisionPadding(double value)
    {
        Markup.Number("collision-padding", value);
        return this;
    }

    /// <summary>Space to keep between the arrow and the popup's corners, in pixels.</summary>
    public NativeWebDatePickerContentMarkup ArrowPadding(double value)
    {
        Markup.Number("arrow-padding", value);
        return this;
    }

    /// <summary>Renders the popup into this element instead of in place, like a container inside a shadow root or an iframe. On web components, a CSS selector. Nested popups stay inside their parent.</summary>
    public NativeWebDatePickerContentMarkup Container(string value)
    {
        Markup.Set("container", value);
        return this;
    }

    /// <summary>Positions the popup against this instead of its trigger: an element, a CSS selector, a point like `{ x, y }`, or anything with `getBoundingClientRect()`. It's read on every check, so it can move. A controller's `open({ anchor })` wins for that open.</summary>
    public NativeWebDatePickerContentMarkup Anchor(string value)
    {
        Markup.Set("anchor", value);
        return this;
    }

    /// <summary>Where focus goes when the popup closes while focus is inside it.</summary>
    public NativeWebDatePickerContentMarkup FinalFocus(string value)
    {
        Markup.Set("final-focus", value);
        return this;
    }

    /// <summary>Whether the popup stays in the page, hidden, while closed. Its content keeps its state between opens.</summary>
    public NativeWebDatePickerContentMarkup KeepMounted(bool value)
    {
        Markup.Boolean("keep-mounted", value);
        return this;
    }

    /// <summary>The id of the &lt;ui-date-picker&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebDatePickerContentMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebDatePickerContentMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }
}

/// <summary>Values for side.</summary>
public enum NativeWebDatePickerContentSideOption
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
public enum NativeWebDatePickerContentAlignOption
{
    /// <summary>center</summary>
    Center,
    /// <summary>start</summary>
    Start,
    /// <summary>end</summary>
    End
}

/// <summary>Part of `&lt;ui-date-picker&gt;`.</summary>
public sealed partial class NativeWebDatePickerHint : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-date-picker-hint element.</summary>
public sealed partial class NativeWebDatePickerHintMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-date-picker-hint");

    internal NativeWebDatePickerHintMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebDatePickerHintMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebDatePickerHintMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebDatePickerHintMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-date-picker&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebDatePickerHintMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebDatePickerHintMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }
}

/// <summary>Part of `&lt;ui-date-picker&gt;`.</summary>
public sealed partial class NativeWebDatePickerInput : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>Whether it's a range's end. The input without it holds the start, or the date.</summary>
    public Property<bool> End => Property<bool>(name: "end");
}

/// <summary>Builds the server-rendered ui-date-picker-input element.</summary>
public sealed partial class NativeWebDatePickerInputMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-date-picker-input");

    internal NativeWebDatePickerInputMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebDatePickerInputMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebDatePickerInputMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebDatePickerInputMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>Whether it's a range's end. The input without it holds the start, or the date.</summary>
    public NativeWebDatePickerInputMarkup End(bool value)
    {
        Markup.Boolean("end", value);
        return this;
    }

    /// <summary>The id of the &lt;ui-date-picker&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebDatePickerInputMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }
}

/// <summary>`value` is a date, or a range's two dates separated by a comma.</summary>
public sealed partial class NativeWebDatePickerPreset : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>The value it selects: an ISO date, or `[start, end]` in range mode.</summary>
    public Property<NativeWebChoice<string, NativeWebPair<string, string>>?> Value => Property<NativeWebChoice<string, NativeWebPair<string, string>>?>(name: "value");
}

/// <summary>Builds the server-rendered ui-date-picker-preset element.</summary>
public sealed partial class NativeWebDatePickerPresetMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-date-picker-preset");

    internal NativeWebDatePickerPresetMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebDatePickerPresetMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebDatePickerPresetMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebDatePickerPresetMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The value it selects: an ISO date, or `[start, end]` in range mode. In the attribute, separate values with commas.</summary>
    public NativeWebDatePickerPresetMarkup Value(string value)
    {
        Markup.Set("value", value);
        return this;
    }

    /// <summary>The id of the &lt;ui-date-picker&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebDatePickerPresetMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }
}

/// <summary>Part of `&lt;ui-date-picker&gt;`.</summary>
public sealed partial class NativeWebDatePickerTrigger : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-date-picker-trigger element.</summary>
public sealed partial class NativeWebDatePickerTriggerMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-date-picker-trigger");

    internal NativeWebDatePickerTriggerMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebDatePickerTriggerMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebDatePickerTriggerMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebDatePickerTriggerMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-date-picker&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebDatePickerTriggerMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }
}
