using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Alis.Reactive.Declarations;
using Alis.Reactive.InputsAndIds;
using Alis.Reactive.ValuesAndSources;

namespace Alis.Reactive.Fusion.FusionComponents;

/// <summary>
/// A calendar: EJ2's Calendar, a month on the page where a person picks a day.
/// </summary>
[Mirrors("@syncfusion/ej2-calendars", "Calendar")]
public sealed class FusionCalendar<TValue> : FusionComponent, IInputComponent
{
    /// <summary>This method is used to add the single or multiple dates to the values property of the Calendar.</summary>
    public void AddDate(Arg<DateTime> dates) => Method([dates]);

    /// <summary>This method is used to add the single or multiple dates to the values property of the Calendar.</summary>
    public void AddDate(Arg<IReadOnlyList<DateTime>> dates) => Method([dates]);

    /// <summary>Gets or sets the Calendar's Type like gregorian or islamic.</summary>
    public Property<FusionCalendarCalendarType> CalendarMode => Property<FusionCalendarCalendarType>();

    /// <summary>Triggers when the Calendar value is changed.</summary>
    public Event<FusionCalendar.ChangedEventArgs> Change => Event<FusionCalendar.ChangedEventArgs>();

    /// <summary>Mirrors EJ2's createContent.</summary>
    public void CreateContent() => Method();

    /// <summary>Specifies the root CSS class of the Calendar that allows to customize the appearance by overriding the styles.</summary>
    public Property<string?> CssClass => Property<string?>();

    /// <summary>Gets the current view of the Calendar.</summary>
    public MethodResult<string> CurrentView() => Method<string>();

    /// <summary>When invoked, applies the pending property changes immediately to the component.</summary>
    public void DataBind() => Method();

    /// <summary>Specifies the format of the day that to be displayed in header.</summary>
    public Property<FusionCalendarDayHeaderFormats> DayHeaderFormat => Property<FusionCalendarDayHeaderFormats>();

    /// <summary>Sets the maximum level of view such as month, year, and decade in the Calendar.</summary>
    public Property<FusionCalendarCalendarView> Depth => Property<FusionCalendarCalendarView>();

    /// <summary>Destroys the widget.</summary>
    public void Destroy() => Method();

    /// <summary>Triggers when Calendar is destroyed.</summary>
    public Event<FusionCalendar.DestroyedEventArgs> Destroyed => Event<FusionCalendar.DestroyedEventArgs>();

    /// <summary>Mirrors EJ2's element.</summary>
    public FusionCalendar.HTMLElement Element => LiveObject<FusionCalendar.HTMLElement>();

    /// <summary>Enable or disable persisting component's state between page reloads.</summary>
    public Property<bool> EnablePersistence => Property<bool>();

    /// <summary>Enable or disable rendering component in right to left direction.</summary>
    public Property<bool> EnableRtl => Property<bool>();

    /// <summary>Specifies the component to be disabled or not.</summary>
    public Property<bool> Enabled => Property<bool>();

    /// <summary>Gets or sets the Calendar's first day of the week.</summary>
    public Property<double> FirstDayOfWeek => Property<double>();

    /// <summary>Gets the properties to be maintained upon browser refresh.</summary>
    public MethodResult<string> GetPersistData() => Method<string>();

    /// <summary>Returns the route element of the component.</summary>
    public FusionCalendar.HTMLElement GetRootElement() => ReturnedObject<FusionCalendar.HTMLElement>();

    /// <summary>Mirrors EJ2's isDestroyed.</summary>
    public Property<bool> IsDestroyed => Property<bool>();

    /// <summary>Specifies the option to enable the multiple dates selection of the calendar.</summary>
    public Property<bool> IsMultiSelection => Property<bool>();

    /// <summary>Mirrors EJ2's islamicModule.</summary>
    public FusionCalendar.Islamic IslamicModule => LiveObject<FusionCalendar.Islamic>();

    /// <summary>Customizes the key actions in Calendar.</summary>
    public Property<IReadOnlyDictionary<string, string>?> KeyConfigs => Property<IReadOnlyDictionary<string, string>?>();

    /// <summary>Overrides the global culture and localization value for this component.</summary>
    public Property<string> Locale => Property<string>();

    /// <summary>Gets or sets the maximum date that can be selected in the Calendar.</summary>
    public Property<TValue> Max => Property<TValue>();

    /// <summary>Gets or sets the minimum date that can be selected in the Calendar.</summary>
    public Property<TValue> Min => Property<TValue>();

    /// <summary>This method is used to navigate to the month/year/decade view of the Calendar.</summary>
    public void NavigateTo(Arg<FusionCalendarCalendarView> view, Arg<DateTime> date, Arg<bool> isCustomDate) => Method([view, date, isCustomDate]);

    /// <summary>This method is used to navigate to the month/year/decade view of the Calendar.</summary>
    public void NavigateTo(Arg<FusionCalendarCalendarView> view, Arg<DateTime> date) => Method([view, date]);

    /// <summary>Triggers when the Calendar is navigated to another level or within the same level of view.</summary>
    public Event<FusionCalendar.NavigatedEventArgs> Navigated => Event<FusionCalendar.NavigatedEventArgs>();

    /// <summary>Applies all the pending property changes and render the component again.</summary>
    public void Refresh() => Method();

    /// <summary>This method is used to remove the single or multiple dates from the values property of the Calendar.</summary>
    public void RemoveDate(Arg<DateTime> dates) => Method([dates]);

    /// <summary>This method is used to remove the single or multiple dates from the values property of the Calendar.</summary>
    public void RemoveDate(Arg<IReadOnlyList<DateTime>> dates) => Method([dates]);

    /// <summary>Triggers when each day cell of the Calendar is rendered.</summary>
    public Event<FusionCalendar.RenderDayCellEventArgs> RenderDayCell => Event<FusionCalendar.RenderDayCellEventArgs>();

    /// <summary>Mirrors EJ2's requiredModules.</summary>
    public LiveObjects<FusionCalendar.ModuleDeclaration> RequiredModules() => ReturnedObjects<FusionCalendar.ModuleDeclaration>();

    /// <summary>By default, the date value will be processed based on system time zone.</summary>
    public Property<double?> ServerTimezoneOffset => Property<double?>();

    /// <summary>Specifies whether the today button is to be displayed or not.</summary>
    public Property<bool> ShowTodayButton => Property<bool>();

    /// <summary>Specifies the initial view of the Calendar when it is opened.</summary>
    public Property<FusionCalendarCalendarView> Start => Property<FusionCalendarCalendarView>();

    /// <summary>Gets or sets the selected date of the Calendar.</summary>
    public Property<TValue?> Value => Property<TValue?>();

    /// <summary>Gets or sets multiple selected dates of the calendar.</summary>
    public Property<IReadOnlyList<DateTime>?> Values => Property<IReadOnlyList<DateTime>?>();

    /// <summary>Determines whether the week number of the year is to be displayed in the calendar or not.</summary>
    public Property<bool> WeekNumber => Property<bool>();

    /// <summary>Specifies the rule for defining the first week of the year.</summary>
    public Property<FusionCalendarWeekRule> WeekRule => Property<FusionCalendarWeekRule>();

    ComponentInput IInputComponent.Input => ComponentInput.Of(Value, committedBy: Change);
}

/// <summary>
/// The EJ2 objects <see cref="FusionCalendar{TValue}"/> reads and passes that do not depend on its value type.
/// </summary>
public static class FusionCalendar
{

    /// <summary>What EJ2 passes or holds as ChangedEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-calendars", "ChangedEventArgs")]
    public sealed class ChangedEventArgs : JsObject
    {
        /// <summary>Defines the element.</summary>
        public HTMLElement Element => LiveObject<HTMLElement>(optional: true);

        /// <summary>Specifies the original event arguments.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event", optional: true);

        /// <summary>If the event is triggered by interaction, it returns true.</summary>
        public Property<bool> IsInteracted => Property<bool>(optional: true);

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Defines the selected date of the Calendar.</summary>
        public Property<DateTime> Value => Property<DateTime>(optional: true);

        /// <summary>Defines the multiple selected date of the Calendar.</summary>
        public ReadOnly<IReadOnlyList<DateTime>?> Values => ReadOnly<IReadOnlyList<DateTime>?>(optional: true);

        /// <summary>Specifies the original event arguments.</summary>
        public ReadOnly<EventObject?> EventValueSource => ReadOnly<EventObject?>(name: "event", optional: true);
    }

    /// <summary>What EJ2 passes or holds as Calendar.destroyed.</summary>
    [Mirrors("@syncfusion/ej2-calendars", "Calendar.destroyed")]
    public sealed class DestroyedEventArgs : JsObject
    {
        /// <summary>Gets cancel, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>The HTMLElement interface represents any HTML element.</summary>
    [Mirrors("lib.dom", "HTMLElement")]
    public sealed class HTMLElement : JsObject
    {
        /// <summary>[MDN Reference](https://developer.mozilla.org/docs/Web/API/HTMLElement/blur).</summary>
        public void Blur() => Method();

        /// <summary>The className property of the Element interface gets and sets the value of the class attribute of the specified element.</summary>
        public Property<string> ClassName => Property<string>();

        /// <summary>The HTMLElement.click() method simulates a mouse click on an element.</summary>
        public void Click() => Method();

        /// <summary>The clientHeight read-only property of the Element interface is zero for elements with no CSS or inline layout boxes; otherwise, it's the inner height of an element in pixels.</summary>
        public ReadOnly<double> ClientHeight => ReadOnly<double>();

        /// <summary>The clientWidth read-only property of the Element interface is zero for inline elements and elements with no CSS; otherwise, it's the inner width of an element in pixels.</summary>
        public ReadOnly<double> ClientWidth => ReadOnly<double>();

        /// <summary>[MDN Reference](https://developer.mozilla.org/docs/Web/API/HTMLElement/focus).</summary>
        public void Focus() => Method();

        /// <summary>The getAttribute() method of the Element interface returns the value of a specified attribute on the element.</summary>
        public MethodResult<string?> GetAttribute(Arg<string> qualifiedName) => Method<string?>([qualifiedName]);

        /// <summary>The Element.hasAttribute() method returns a Boolean value indicating whether the specified element has the specified attribute or not.</summary>
        public MethodResult<bool> HasAttribute(Arg<string> qualifiedName) => Method<bool>([qualifiedName]);

        /// <summary>The id property of the Element interface represents the element's identifier, reflecting the id global attribute.</summary>
        public Property<string> Id => Property<string>();

        /// <summary>The innerText property of the HTMLElement interface represents the rendered text content of a node and its descendants.</summary>
        public Property<string> InnerText => Property<string>();

        /// <summary>The read-only nodeName property of Node returns the name of the current node as a string.</summary>
        public ReadOnly<string> NodeName => ReadOnly<string>();

        /// <summary>The read-only nodeType property of a Node interface is an integer that identifies what the node is.</summary>
        public ReadOnly<double> NodeType => ReadOnly<double>();

        /// <summary>The offsetHeight read-only property of the HTMLElement interface returns the height of an element, including vertical padding and borders, as an integer.</summary>
        public ReadOnly<double> OffsetHeight => ReadOnly<double>();

        /// <summary>The offsetLeft read-only property of the HTMLElement interface returns the number of pixels that the upper left corner of the current element is offset to the left within the HTMLElement.offsetParent node.</summary>
        public ReadOnly<double> OffsetLeft => ReadOnly<double>();

        /// <summary>The offsetTop read-only property of the HTMLElement interface returns the distance from the outer border of the current element (including its margin) to the top padding edge of the offsetParent, the closest positioned ancestor element.</summary>
        public ReadOnly<double> OffsetTop => ReadOnly<double>();

        /// <summary>The offsetWidth read-only property of the HTMLElement interface returns the layout width of an element as an integer.</summary>
        public ReadOnly<double> OffsetWidth => ReadOnly<double>();

        /// <summary>The scrollHeight read-only property of the Element interface is a measurement of the height of an element's content, including content not visible on the screen due to overflow.</summary>
        public ReadOnly<double> ScrollHeight => ReadOnly<double>();

        /// <summary>The scrollLeft property of the Element interface gets or sets the number of pixels by which an element's content is scrolled from its left edge.</summary>
        public Property<double> ScrollLeft => Property<double>();

        /// <summary>The scrollTop property of the Element interface gets or sets the number of pixels by which an element's content is scrolled from its top edge.</summary>
        public Property<double> ScrollTop => Property<double>();

        /// <summary>The scrollWidth read-only property of the Element interface is a measurement of the width of an element's content, including content not visible on the screen due to overflow.</summary>
        public ReadOnly<double> ScrollWidth => ReadOnly<double>();

        /// <summary>The tagName read-only property of the Element interface returns the tag name of the element on which it's called.</summary>
        public ReadOnly<string> TagName => ReadOnly<string>();

        /// <summary>[MDN Reference](https://developer.mozilla.org/docs/Web/API/Node/textContent).</summary>
        public Property<string> TextContent => Property<string>();

        /// <summary>The HTMLElement.title property represents the title of the element: the text usually displayed in a 'tooltip' popup when the mouse is over the node.</summary>
        public Property<string> Title => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as Islamic.</summary>
    [Mirrors("@syncfusion/ej2-calendars", "Islamic")]
    public sealed class Islamic : JsObject
    {
        /// <summary>Mirrors EJ2's destroy.</summary>
        public void Destroy() => Method();

        /// <summary>Mirrors EJ2's getIslamicDate.</summary>
        public MethodResult<TRow?> GetIslamicDate<TRow>(Arg<DateTime> date) => Method<TRow?>([date]);

        /// <summary>Mirrors EJ2's getModuleName.</summary>
        public MethodResult<string> GetModuleName() => Method<string>();

        /// <summary>Mirrors EJ2's hijriCompareDecade.</summary>
        public MethodResult<double> HijriCompareDecade(Arg<DateTime> start, Arg<DateTime> end) => Method<double>([start, end]);

        /// <summary>Mirrors EJ2's hijriCompareYear.</summary>
        public MethodResult<double> HijriCompareYear(Arg<DateTime> start, Arg<DateTime> end) => Method<double>([start, end]);

        /// <summary>Mirrors EJ2's islamicCompare.</summary>
        public MethodResult<double> IslamicCompare(Arg<DateTime> startDate, Arg<DateTime> endDate, Arg<double> modifier) => Method<double>([startDate, endDate, modifier]);

        /// <summary>Mirrors EJ2's islamicCompareMonth.</summary>
        public MethodResult<double> IslamicCompareMonth(Arg<DateTime> start, Arg<DateTime> end) => Method<double>([start, end]);

        /// <summary>Mirrors EJ2's islamicDayCell.</summary>
        public HTMLElement IslamicDayCell(Arg<DateTime> localDate) => ReturnedObject<HTMLElement>([localDate]);

        /// <summary>Mirrors EJ2's islamicIconHandler.</summary>
        public void IslamicIconHandler() => Method();

        /// <summary>Mirrors EJ2's islamicNext.</summary>
        public void IslamicNext() => Method();

        /// <summary>Mirrors EJ2's islamicPrevious.</summary>
        public void IslamicPrevious() => Method();

        /// <summary>Mirrors EJ2's islamicRenderDays.</summary>
        public LiveObjects<HTMLElement> IslamicRenderDays(Arg<DateTime> currentDate, Arg<DateTime> value, Arg<bool> multiSelection, Arg<IReadOnlyList<DateTime>> values) => ReturnedObjects<HTMLElement>([currentDate, value, multiSelection, values]);

        /// <summary>Mirrors EJ2's islamicRenderDays.</summary>
        public LiveObjects<HTMLElement> IslamicRenderDays(Arg<DateTime> currentDate, Arg<DateTime> value, Arg<bool> multiSelection) => ReturnedObjects<HTMLElement>([currentDate, value, multiSelection]);

        /// <summary>Mirrors EJ2's islamicRenderDays.</summary>
        public LiveObjects<HTMLElement> IslamicRenderDays(Arg<DateTime> currentDate, Arg<DateTime> value) => ReturnedObjects<HTMLElement>([currentDate, value]);

        /// <summary>Mirrors EJ2's islamicRenderDays.</summary>
        public LiveObjects<HTMLElement> IslamicRenderDays(Arg<DateTime> currentDate) => ReturnedObjects<HTMLElement>([currentDate]);

        /// <summary>Mirrors EJ2's islamicRenderDecade.</summary>
        public void IslamicRenderDecade(TypedSource<EventObject?> e, Arg<DateTime> value) => Method([(Arg<EventObject?>)e, value]);

        /// <summary>Mirrors EJ2's islamicRenderDecade.</summary>
        public void IslamicRenderDecade(TypedSource<EventObject?> e) => Method([(Arg<EventObject?>)e]);

        /// <summary>Mirrors EJ2's islamicRenderDecade.</summary>
        public void IslamicRenderDecade() => Method();

        /// <summary>Mirrors EJ2's islamicRenderYears.</summary>
        public void IslamicRenderYears(TypedSource<EventObject?> e, Arg<DateTime> value) => Method([(Arg<EventObject?>)e, value]);

        /// <summary>Mirrors EJ2's islamicRenderYears.</summary>
        public void IslamicRenderYears(TypedSource<EventObject?> e) => Method([(Arg<EventObject?>)e]);

        /// <summary>Mirrors EJ2's islamicRenderYears.</summary>
        public void IslamicRenderYears() => Method();

        /// <summary>Mirrors EJ2's islamicTitleUpdate.</summary>
        public void IslamicTitleUpdate(Arg<DateTime> date, Arg<string> view) => Method([date, view]);

        /// <summary>Mirrors EJ2's toGregorian.</summary>
        public MethodResult<DateTime> ToGregorian(Arg<int> year, Arg<int> month, Arg<double> date) => Method<DateTime>([year, month, date]);
    }

    /// <summary>What EJ2 passes or holds as NavigatedEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-calendars", "NavigatedEventArgs")]
    public sealed class NavigatedEventArgs : JsObject
    {
        /// <summary>Defines the focused date in a view.</summary>
        public Property<DateTime> Date => Property<DateTime>(optional: true);

        /// <summary>Specifies the original event arguments.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event", optional: true);

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Defines the current view of the Calendar.</summary>
        public Property<string> View => Property<string>(optional: true);

        /// <summary>Specifies the original event arguments.</summary>
        public ReadOnly<EventObject?> EventValueSource => ReadOnly<EventObject?>(name: "event", optional: true);
    }

    /// <summary>What EJ2 passes or holds as RenderDayCellEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-calendars", "RenderDayCellEventArgs")]
    public sealed class RenderDayCellEventArgs : JsObject
    {
        /// <summary>Mirrors EJ2's currentView.</summary>
        public Property<string> CurrentView => Property<string>(optional: true);

        /// <summary>Defines the current date of the Calendar.</summary>
        public Property<DateTime> Date => Property<DateTime>(optional: true);

        /// <summary>Specifies the day cell element.</summary>
        public HTMLElement Element => LiveObject<HTMLElement>(optional: true);

        /// <summary>Specifies whether to disable the current date or not.</summary>
        public Property<bool> IsDisabled => Property<bool>(optional: true);

        /// <summary>Defines whether the current date is out of range (less than min or greater than max) or not.</summary>
        public Property<bool> IsOutOfRange => Property<bool>(optional: true);

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);
    }

    /// <summary>Interface for module declaration.</summary>
    [Mirrors("@syncfusion/ej2-base", "ModuleDeclaration")]
    public sealed class ModuleDeclaration : JsObject
    {
        /// <summary>Specifies whether it is a property or not.</summary>
        public Property<bool> IsProperty => Property<bool>(optional: true);

        /// <summary>Specifies the member for module declaration.</summary>
        public Property<string> Member => Property<string>();

        /// <summary>Specifies the name for module declaration.</summary>
        public Property<string> Name => Property<string>(optional: true);
    }

    /// <summary>The Event interface represents an event which takes place on an EventTarget.</summary>
    [Mirrors("lib.dom", "Event")]
    public sealed class EventObject : JsObject
    {
        /// <summary>The isTrusted read-only property of the Event interface is a boolean value that is true when the event was generated by the user agent (including via user actions and programmatic methods such as HTMLElement.focus()), and false when the event was dispatched via EventTarget.dispatchEvent().</summary>
        public ReadOnly<bool> IsTrusted => ReadOnly<bool>();

        /// <summary>The preventDefault() method of the Event interface tells the user agent that the event is being explicitly handled, so its default action, such as page scrolling, link navigation, or pasting text, should not be taken.</summary>
        public void PreventDefault() => Method();

        /// <summary>The stopPropagation() method of the Event interface prevents further propagation of the current event in the capturing and bubbling phases.</summary>
        public void StopPropagation() => Method();

        /// <summary>The type read-only property of the Event interface returns a string containing the event's type.</summary>
        public ReadOnly<string> Type => ReadOnly<string>();
    }
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionCalendarCalendarType>))]
public enum FusionCalendarCalendarType
{
    /// <summary>EJ2's Gregorian.</summary>
    [JsonStringEnumMemberName("Gregorian")]
    Gregorian,

    /// <summary>EJ2's Islamic.</summary>
    [JsonStringEnumMemberName("Islamic")]
    Islamic,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionCalendarCalendarView>))]
public enum FusionCalendarCalendarView
{
    /// <summary>EJ2's Decade.</summary>
    [JsonStringEnumMemberName("Decade")]
    Decade,

    /// <summary>EJ2's Month.</summary>
    [JsonStringEnumMemberName("Month")]
    Month,

    /// <summary>EJ2's Year.</summary>
    [JsonStringEnumMemberName("Year")]
    Year,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionCalendarDayHeaderFormats>))]
public enum FusionCalendarDayHeaderFormats
{
    /// <summary>EJ2's Abbreviated.</summary>
    [JsonStringEnumMemberName("Abbreviated")]
    Abbreviated,

    /// <summary>EJ2's Narrow.</summary>
    [JsonStringEnumMemberName("Narrow")]
    Narrow,

    /// <summary>EJ2's Short.</summary>
    [JsonStringEnumMemberName("Short")]
    Short,

    /// <summary>EJ2's Wide.</summary>
    [JsonStringEnumMemberName("Wide")]
    Wide,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionCalendarWeekRule>))]
public enum FusionCalendarWeekRule
{
    /// <summary>EJ2's FirstDay.</summary>
    [JsonStringEnumMemberName("FirstDay")]
    FirstDay,

    /// <summary>EJ2's FirstFourDayWeek.</summary>
    [JsonStringEnumMemberName("FirstFourDayWeek")]
    FirstFourDayWeek,

    /// <summary>EJ2's FirstFullWeek.</summary>
    [JsonStringEnumMemberName("FirstFullWeek")]
    FirstFullWeek,
}
