using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Alis.Reactive.Declarations;
using Alis.Reactive.InputsAndIds;
using Alis.Reactive.ValuesAndSources;

namespace Alis.Reactive.Fusion.FusionComponents;

/// <summary>
/// A date picker: EJ2's DatePicker, which holds the day a person chose.
/// </summary>
[Mirrors("@syncfusion/ej2-calendars", "DatePicker")]
public sealed class FusionDatePicker<TValue> : FusionComponent, IInputComponent
{
    /// <summary>This method is used to add the single or multiple dates to the values property of the Calendar.</summary>
    public void AddDate(Arg<DateTime> dates) => Method([dates]);

    /// <summary>This method is used to add the single or multiple dates to the values property of the Calendar.</summary>
    public void AddDate(Arg<IReadOnlyList<DateTime>> dates) => Method([dates]);

    /// <summary>&gt; Support for allowEdit has been provided from [v16.2.46](https://ej2.syncfusion.com/angular/documentation/release-notes/16.2.46/#datepicker).</summary>
    public Property<bool> AllowEdit => Property<bool>();

    /// <summary>Triggers when the input loses the focus.</summary>
    public Event<FusionDatePicker.BlurEventArgs> Blur => Event<FusionDatePicker.BlurEventArgs>();

    /// <summary>Gets or sets the Calendar's Type like gregorian or islamic.</summary>
    public Property<FusionDatePickerCalendarType> CalendarMode => Property<FusionDatePickerCalendarType>();

    /// <summary>Triggers when the Calendar value is changed.</summary>
    public Event<FusionDatePicker.ChangedEventArgs> Change => Event<FusionDatePicker.ChangedEventArgs>();

    /// <summary>Triggers when datepicker value is cleared using clear button.</summary>
    public Event<FusionDatePicker.ClearedEventArgs> Cleared => Event<FusionDatePicker.ClearedEventArgs>();

    /// <summary>Triggers when the popup is closed.</summary>
    public Event<FusionDatePicker.CloseEventArgs> Close => Event<FusionDatePicker.CloseEventArgs>();

    /// <summary>Mirrors EJ2's createContent.</summary>
    public void CreateContent() => Method();

    /// <summary>Specifies the root CSS class of the DatePicker that allows to customize the appearance by overriding the styles.</summary>
    public Property<string?> CssClass => Property<string?>();

    /// <summary>Gets the current view of the DatePicker.</summary>
    public MethodResult<string?> CurrentView() => Method<string?>();

    /// <summary>When invoked, applies the pending property changes immediately to the component.</summary>
    public void DataBind() => Method();

    /// <summary>Specifies the format of the day that to be displayed in header.</summary>
    public Property<FusionDatePickerDayHeaderFormats> DayHeaderFormat => Property<FusionDatePickerDayHeaderFormats>();

    /// <summary>Sets the maximum level of view such as month, year, and decade in the Calendar.</summary>
    public Property<FusionDatePickerCalendarView> Depth => Property<FusionDatePickerCalendarView>();

    /// <summary>To destroy the widget.</summary>
    public void Destroy() => Method();

    /// <summary>Triggers when the component is destroyed.</summary>
    public Event<FusionDatePicker.DestroyedEventArgs> Destroyed => Event<FusionDatePicker.DestroyedEventArgs>();

    /// <summary>Mirrors EJ2's element.</summary>
    public FusionDatePicker.HTEle Element => LiveObject<FusionDatePicker.HTEle>();

    /// <summary>Specifies whether it is a masked datepicker or not.</summary>
    public Property<bool> EnableMask => Property<bool>();

    /// <summary>Enable or disable persisting component's state between page reloads.</summary>
    public Property<bool> EnablePersistence => Property<bool>();

    /// <summary>Enable or disable rendering component in right to left direction.</summary>
    public Property<bool> EnableRtl => Property<bool>();

    /// <summary>Specifies the component to be disabled or not.</summary>
    public Property<bool> Enabled => Property<bool>();

    /// <summary>Gets or sets the Calendar's first day of the week.</summary>
    public Property<double?> FirstDayOfWeek => Property<double?>();

    /// <summary>Specifies the placeholder text to be floated.</summary>
    public Property<FusionDatePickerFloatLabelType> FloatLabelType => Property<FusionDatePickerFloatLabelType>();

    /// <summary>Triggers when the input gets focus.</summary>
    public Event<FusionDatePicker.FocusEventArgs> Focus => Event<FusionDatePicker.FocusEventArgs>();

    /// <summary>Sets the focus to widget for interaction.</summary>
    public void FocusIn(Arg<bool> triggerEvent) => Method([triggerEvent]);

    /// <summary>Sets the focus to widget for interaction.</summary>
    public void FocusIn() => Method();

    /// <summary>Remove the focus from widget, if the widget is in focus state.</summary>
    public void FocusOut() => Method();

    /// <summary>Specifies the format of the value that to be displayed in component.</summary>
    public Property<string?> Format => Property<string?>();

    /// <summary>Specifies the format of the value that to be displayed in component.</summary>
    public WriteOnly<FusionDatePickerFormatObject?> FormatObject => WriteOnly<FusionDatePickerFormatObject?>(name: "format");

    /// <summary>Specifies the component popup display full screen in mobile devices.</summary>
    public Property<bool> FullScreenMode => Property<bool>();

    /// <summary>Gets the properties to be maintained upon browser refresh.</summary>
    public MethodResult<string> GetPersistData() => Method<string>();

    /// <summary>Returns the route element of the component.</summary>
    public FusionDatePicker.HTEle GetRootElement() => ReturnedObject<FusionDatePicker.HTEle>();

    /// <summary>Hide the Calendar.</summary>
    public void Hide(TypedSource<FusionDatePicker.EventObject?> @event) => Method([(Arg<FusionDatePicker.EventObject?>)@event]);

    /// <summary>Hide the Calendar.</summary>
    public void Hide() => Method();

    /// <summary>You can add the additional html attributes such as disabled, value etc., to the element.</summary>
    public Property<IReadOnlyDictionary<string, string>> HtmlAttributes => Property<IReadOnlyDictionary<string, string>>();

    /// <summary>Specifies an array of acceptable date input formats for parsing user input.</summary>
    public Property<IReadOnlyList<string>?> InputFormats => Property<IReadOnlyList<string>?>();

    /// <summary>Specifies an array of acceptable date input formats for parsing user input.</summary>
    public WriteOnly<IReadOnlyList<FusionDatePickerFormatObject>?> InputFormatsObjects => WriteOnly<IReadOnlyList<FusionDatePickerFormatObject>?>(name: "inputFormats");

    /// <summary>Mirrors EJ2's isDestroyed.</summary>
    public Property<bool> IsDestroyed => Property<bool>();

    /// <summary>Specifies the option to enable the multiple dates selection of the calendar.</summary>
    public Property<bool> IsMultiSelection => Property<bool>();

    /// <summary>Mirrors EJ2's islamicModule.</summary>
    public FusionDatePicker.Islamic IslamicModule => LiveObject<FusionDatePicker.Islamic>();

    /// <summary>Customizes the key actions in DatePicker.</summary>
    public Property<IReadOnlyDictionary<string, string>?> KeyConfigs => Property<IReadOnlyDictionary<string, string>?>();

    /// <summary>Overrides the global culture and localization value for this component.</summary>
    public Property<string> Locale => Property<string>();

    /// <summary>Specifies the mask placeholder to be displayed on masked datepicker.</summary>
    public FusionDatePicker.MaskPlaceholderModel MaskPlaceholder => LiveObject<FusionDatePicker.MaskPlaceholderModel>();

    /// <summary>Gets or sets the maximum date that can be selected in the Calendar.</summary>
    public Property<TValue> Max => Property<TValue>();

    /// <summary>Gets or sets the minimum date that can be selected in the Calendar.</summary>
    public Property<TValue> Min => Property<TValue>();

    /// <summary>Navigates to specified month or year or decade view of the DatePicker.</summary>
    public void NavigateTo(Arg<FusionDatePickerCalendarView> view, Arg<DateTime> date) => Method([view, date]);

    /// <summary>Triggers when the Calendar is navigated to another level or within the same level of view.</summary>
    public Event<FusionDatePicker.NavigatedEventArgs> Navigated => Event<FusionDatePicker.NavigatedEventArgs>();

    /// <summary>Triggers when the popup is opened.</summary>
    public Event<FusionDatePicker.OpenEventArgs> Open => Event<FusionDatePicker.OpenEventArgs>();

    /// <summary>By default, the popup opens while clicking on the datepicker icon.</summary>
    public Property<bool> OpenOnFocus => Property<bool>();

    /// <summary>Specifies the placeholder text that displayed in textbox.</summary>
    public Property<string?> Placeholder => Property<string?>();

    /// <summary>Specifies the component in readonly state.</summary>
    public Property<bool> Readonly => Property<bool>();

    /// <summary>Applies all the pending property changes and render the component again.</summary>
    public void Refresh() => Method();

    /// <summary>This method is used to remove the single or multiple dates from the values property of the Calendar.</summary>
    public void RemoveDate(Arg<DateTime> dates) => Method([dates]);

    /// <summary>This method is used to remove the single or multiple dates from the values property of the Calendar.</summary>
    public void RemoveDate(Arg<IReadOnlyList<DateTime>> dates) => Method([dates]);

    /// <summary>Triggers when each day cell of the Calendar is rendered.</summary>
    public Event<FusionDatePicker.RenderDayCellEventArgs> RenderDayCell => Event<FusionDatePicker.RenderDayCellEventArgs>();

    /// <summary>Mirrors EJ2's requiredModules.</summary>
    public LiveObjects<FusionDatePicker.ModuleDeclaration> RequiredModules() => ReturnedObjects<FusionDatePicker.ModuleDeclaration>();

    /// <summary>By default, the date value will be processed based on system time zone.</summary>
    public Property<double?> ServerTimezoneOffset => Property<double?>();

    /// <summary>Shows the Calendar.</summary>
    public void Show(Arg<string?> type, TypedSource<FusionDatePicker.KeyboardEventArgs?> e) => Method([type, (Arg<FusionDatePicker.KeyboardEventArgs?>)e]);

    /// <summary>Shows the Calendar.</summary>
    public void Show(Arg<string?> type, TypedSource<FusionDatePicker.EventObject?> e) => Method([type, (Arg<FusionDatePicker.EventObject?>)e]);

    /// <summary>Shows the Calendar.</summary>
    public void Show(Arg<string?> type) => Method([type]);

    /// <summary>Shows the Calendar.</summary>
    public void Show() => Method();

    /// <summary>Specifies whether to show or hide the clear icon in textbox.</summary>
    public Property<bool> ShowClearButton => Property<bool>();

    /// <summary>Specifies whether the today button is to be displayed or not.</summary>
    public Property<bool> ShowTodayButton => Property<bool>();

    /// <summary>Specifies the initial view of the Calendar when it is opened.</summary>
    public Property<FusionDatePickerCalendarView> Start => Property<FusionDatePickerCalendarView>();

    /// <summary>Specifies the component to act as strict.</summary>
    public Property<bool> StrictMode => Property<bool>();

    /// <summary>Gets or sets the selected date of the Calendar.</summary>
    public Property<TValue?> Value => Property<TValue?>();

    /// <summary>Gets or sets multiple selected dates of the calendar.</summary>
    public Property<IReadOnlyList<DateTime>?> Values => Property<IReadOnlyList<DateTime>?>();

    /// <summary>Determines whether the week number of the year is to be displayed in the calendar or not.</summary>
    public Property<bool> WeekNumber => Property<bool>();

    /// <summary>Specifies the rule for defining the first week of the year.</summary>
    public Property<FusionDatePickerWeekRule> WeekRule => Property<FusionDatePickerWeekRule>();

    /// <summary>Specifies the width of the DatePicker component.</summary>
    public WriteOnly<double?> WidthNumber => WriteOnly<double?>(name: "width");

    /// <summary>Specifies the width of the DatePicker component.</summary>
    public WriteOnly<string?> Width => WriteOnly<string?>();

    /// <summary>specifies the z-index value of the datePicker popup element.</summary>
    public Property<int> ZIndex => Property<int>();

    /// <summary>Mirrors EJ2's element.</summary>
    public ReadOnly<FusionDatePicker.HTEle> ElementSource => ReadOnly<FusionDatePicker.HTEle>(name: "element");

    ComponentInput IInputComponent.Input => ComponentInput.Of(Value, committedBy: Change);
}

/// <summary>
/// The EJ2 objects <see cref="FusionDatePicker{TValue}"/> reads and passes that do not depend on its value type.
/// </summary>
public static class FusionDatePicker
{

    /// <summary>Defines the argument for the blur event.</summary>
    [Mirrors("@syncfusion/ej2-calendars", "BlurEventArgs")]
    public sealed class BlurEventArgs : JsObject
    {
        /// <summary>Gets model, which EJ2 passes here at run time (seen by the probe).</summary>
        public BlurEventArgsModel Model => LiveObject<BlurEventArgsModel>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as ChangedEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-calendars", "ChangedEventArgs")]
    public sealed class ChangedEventArgs : JsObject
    {
        /// <summary>Defines the element.</summary>
        public HTMLElement Element => LiveObject<HTMLElement>(optional: true);

        /// <summary>Specifies the original event arguments.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event", optional: true, nullable: true);

        /// <summary>If the event is triggered by interaction, it returns true.</summary>
        public Property<bool> IsInteracted => Property<bool>(optional: true);

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Defines the selected date of the Calendar.</summary>
        public ReadOnly<DateTime?> Value => ReadOnly<DateTime?>(optional: true);

        /// <summary>Defines the multiple selected date of the Calendar.</summary>
        public ReadOnly<IReadOnlyList<DateTime>?> Values => ReadOnly<IReadOnlyList<DateTime>?>(optional: true);

        /// <summary>Specifies the original event arguments.</summary>
        public ReadOnly<EventObject?> EventValueSource => ReadOnly<EventObject?>(name: "event", optional: true);
    }

    /// <summary>What EJ2 passes or holds as ClearedEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-calendars", "ClearedEventArgs")]
    public sealed class ClearedEventArgs : JsObject
    {
        /// <summary>Specifies the original event arguments.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event", optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Specifies the original event arguments.</summary>
        public ReadOnly<EventObject?> EventValueSource => ReadOnly<EventObject?>(name: "event", optional: true);
    }

    /// <summary>What EJ2 passes or holds as DatePicker.close.</summary>
    [Mirrors("@syncfusion/ej2-calendars", "DatePicker.close")]
    public sealed class CloseEventArgs : JsObject
    {
        /// <summary>Gets cancel, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Gets event, which EJ2 passes here at run time (seen by the probe).</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event", nullable: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Gets popup, which EJ2 passes here at run time (seen by the probe).</summary>
        public Popup Popup => LiveObject<Popup>();

        /// <summary>Gets preventDefault, which EJ2 passes here at run time (seen by the probe).</summary>
        public void PreventDefault() => Method();

        /// <summary>Gets event, which EJ2 passes here at run time (seen by the probe).</summary>
        public ReadOnly<EventObject?> EventValueSource => ReadOnly<EventObject?>(name: "event");
    }

    /// <summary>What EJ2 passes or holds as DatePicker.destroyed.</summary>
    [Mirrors("@syncfusion/ej2-calendars", "DatePicker.destroyed")]
    public sealed class DestroyedEventArgs : JsObject
    {
        /// <summary>Gets cancel, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as HTEle.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "HTEle")]
    public sealed class HTEle : JsObject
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

    /// <summary>Defines the argument for the focus event.</summary>
    [Mirrors("@syncfusion/ej2-calendars", "FocusEventArgs")]
    public sealed class FocusEventArgs : JsObject
    {
        /// <summary>Gets model, which EJ2 passes here at run time (seen by the probe).</summary>
        public FocusEventArgsModel Model => LiveObject<FocusEventArgsModel>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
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
        public HTEle IslamicDayCell(Arg<DateTime> localDate) => ReturnedObject<HTEle>([localDate]);

        /// <summary>Mirrors EJ2's islamicIconHandler.</summary>
        public void IslamicIconHandler() => Method();

        /// <summary>Mirrors EJ2's islamicNext.</summary>
        public void IslamicNext() => Method();

        /// <summary>Mirrors EJ2's islamicPrevious.</summary>
        public void IslamicPrevious() => Method();

        /// <summary>Mirrors EJ2's islamicRenderDays.</summary>
        public LiveObjects<HTEle> IslamicRenderDays(Arg<DateTime> currentDate, Arg<DateTime> value, Arg<bool> multiSelection, Arg<IReadOnlyList<DateTime>> values) => ReturnedObjects<HTEle>([currentDate, value, multiSelection, values]);

        /// <summary>Mirrors EJ2's islamicRenderDays.</summary>
        public LiveObjects<HTEle> IslamicRenderDays(Arg<DateTime> currentDate, Arg<DateTime> value, Arg<bool> multiSelection) => ReturnedObjects<HTEle>([currentDate, value, multiSelection]);

        /// <summary>Mirrors EJ2's islamicRenderDays.</summary>
        public LiveObjects<HTEle> IslamicRenderDays(Arg<DateTime> currentDate, Arg<DateTime> value) => ReturnedObjects<HTEle>([currentDate, value]);

        /// <summary>Mirrors EJ2's islamicRenderDays.</summary>
        public LiveObjects<HTEle> IslamicRenderDays(Arg<DateTime> currentDate) => ReturnedObjects<HTEle>([currentDate]);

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

    /// <summary>Interface for a class MaskPlaceholder.</summary>
    [Mirrors("@syncfusion/ej2-calendars", "MaskPlaceholderModel")]
    public sealed class MaskPlaceholderModel : JsObject
    {
        /// <summary>Specifies the mask placeholder value for day section.</summary>
        public Property<string> Day => Property<string>(optional: true);

        /// <summary>Specifies the mask placeholder value for day of the week section.</summary>
        public Property<string> DayOfTheWeek => Property<string>(optional: true);

        /// <summary>Specifies the mask placeholder value for hour section.</summary>
        public Property<string> Hour => Property<string>(optional: true);

        /// <summary>Specifies the mask placeholder value for minute section.</summary>
        public Property<string> Minute => Property<string>(optional: true);

        /// <summary>Specifies the mask placeholder value for month section.</summary>
        public Property<string> Month => Property<string>(optional: true);

        /// <summary>Specifies the mask placeholder value for second section.</summary>
        public Property<string> Second => Property<string>(optional: true);

        /// <summary>Specifies the mask placeholder value for year section.</summary>
        public Property<string> Year => Property<string>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as NavigatedEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-calendars", "NavigatedEventArgs")]
    public sealed class NavigatedEventArgs : JsObject
    {
        /// <summary>Defines the focused date in a view.</summary>
        public Property<DateTime> Date => Property<DateTime>(optional: true);

        /// <summary>Specifies the original event arguments.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event", optional: true, nullable: true);

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Defines the current view of the Calendar.</summary>
        public Property<string> View => Property<string>(optional: true);

        /// <summary>Specifies the original event arguments.</summary>
        public ReadOnly<EventObject?> EventValueSource => ReadOnly<EventObject?>(name: "event", optional: true);
    }

    /// <summary>What EJ2 passes or holds as DatePicker.open.</summary>
    [Mirrors("@syncfusion/ej2-calendars", "DatePicker.open")]
    public sealed class OpenEventArgs : JsObject
    {
        /// <summary>Gets appendTo, which EJ2 passes here at run time (seen by the probe).</summary>
        public HTMLElement AppendTo => LiveObject<HTMLElement>();

        /// <summary>Gets cancel, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Gets event, which EJ2 passes here at run time (seen by the probe).</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event", nullable: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Gets popup, which EJ2 passes here at run time (seen by the probe).</summary>
        public Popup Popup => LiveObject<Popup>();

        /// <summary>Gets preventDefault, which EJ2 passes here at run time (seen by the probe).</summary>
        public void PreventDefault() => Method();

        /// <summary>Gets event, which EJ2 passes here at run time (seen by the probe).</summary>
        public ReadOnly<EventObject?> EventValueSource => ReadOnly<EventObject?>(name: "event");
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
        public HTEle Element => LiveObject<HTEle>(optional: true);

        /// <summary>Specifies whether to disable the current date or not.</summary>
        public Property<bool> IsDisabled => Property<bool>(optional: true);

        /// <summary>Defines whether the current date is out of range (less than min or greater than max) or not.</summary>
        public Property<bool> IsOutOfRange => Property<bool>(optional: true);

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Specifies the day cell element.</summary>
        public ReadOnly<HTEle?> ElementSource => ReadOnly<HTEle?>(name: "element", optional: true);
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

    /// <summary>KeyboardEvents.</summary>
    [Mirrors("@syncfusion/ej2-base", "KeyboardEventArgs")]
    public sealed class KeyboardEventArgs : JsObject
    {
        /// <summary>Mirrors EJ2's NONE.</summary>
        public ReadOnly<double> NONE => ReadOnly<double>(name: "NONE");

        /// <summary>action of the KeyboardEvent.</summary>
        public Property<string> Action => Property<string>();

        /// <summary>The KeyboardEvent.altKey read-only property is a boolean value that indicates if the alt key (Option or ⌥ on macOS) was pressed (true) or not (false) when the event occurred.</summary>
        public ReadOnly<bool> AltKey => ReadOnly<bool>();

        /// <summary>The bubbles read-only property of the Event interface indicates whether the event bubbles up through the DOM tree or not.</summary>
        public ReadOnly<bool> Bubbles => ReadOnly<bool>();

        /// <summary>The cancelable read-only property of the Event interface indicates whether the event can be canceled, and therefore prevented as if the event never happened.</summary>
        public ReadOnly<bool> Cancelable => ReadOnly<bool>();

        /// <summary>The KeyboardEvent.code property represents a physical key on the keyboard (as opposed to the character generated by pressing the key).</summary>
        public ReadOnly<string> Code => ReadOnly<string>();

        /// <summary>The read-only composed property of the Event interface returns a boolean value which indicates whether or not the event will propagate across the shadow DOM boundary into the standard DOM.</summary>
        public ReadOnly<bool> Composed => ReadOnly<bool>();

        /// <summary>The composedPath() method of the Event interface returns the event's path which is an array of the objects on which listeners will be invoked.</summary>
        public LiveObjects<EventTarget> ComposedPath() => ReturnedObjects<EventTarget>();

        /// <summary>The KeyboardEvent.ctrlKey read-only property returns a boolean value that indicates if the control key was pressed (true) or not (false) when the event occurred.</summary>
        public ReadOnly<bool> CtrlKey => ReadOnly<bool>();

        /// <summary>The currentTarget read-only property of the Event interface identifies the element to which the event handler has been attached.</summary>
        public EventTarget CurrentTarget => LiveObject<EventTarget>(nullable: true);

        /// <summary>The defaultPrevented read-only property of the Event interface returns a boolean value indicating whether or not the call to Event.preventDefault() canceled the event.</summary>
        public ReadOnly<bool> DefaultPrevented => ReadOnly<bool>();

        /// <summary>The UIEvent.detail read-only property, when non-zero, provides the current (or next, depending on the event) click count.</summary>
        public ReadOnly<double> Detail => ReadOnly<double>();

        /// <summary>The eventPhase read-only property of the Event interface indicates which phase of the event flow is currently being evaluated.</summary>
        public ReadOnly<double> EventPhase => ReadOnly<double>();

        /// <summary>The KeyboardEvent.getModifierState() method returns the current state of the specified modifier key: true if the modifier is active (that is the modifier key is pressed or locked), otherwise, false.</summary>
        public MethodResult<bool> GetModifierState(Arg<string> keyArg) => Method<bool>([keyArg]);

        /// <summary>The KeyboardEvent.isComposing read-only property returns a boolean value indicating if the event is fired within a composition session, i.e., after compositionstart and before compositionend.</summary>
        public ReadOnly<bool> IsComposing => ReadOnly<bool>();

        /// <summary>The isTrusted read-only property of the Event interface is a boolean value that is true when the event was generated by the user agent (including via user actions and programmatic methods such as HTMLElement.focus()), and false when the event was dispatched via EventTarget.dispatchEvent().</summary>
        public ReadOnly<bool> IsTrusted => ReadOnly<bool>();

        /// <summary>The KeyboardEvent interface's key read-only property returns the value of the key pressed by the user, taking into consideration the state of modifier keys such as Shift as well as the keyboard locale and layout.</summary>
        public ReadOnly<string> Key => ReadOnly<string>();

        /// <summary>The KeyboardEvent.location read-only property returns an unsigned long representing the location of the key on the keyboard or other input device.</summary>
        public ReadOnly<double> Location => ReadOnly<double>();

        /// <summary>The KeyboardEvent.metaKey read-only property returning a boolean value that indicates if the Meta key was pressed (true) or not (false) when the event occurred.</summary>
        public ReadOnly<bool> MetaKey => ReadOnly<bool>();

        /// <summary>The preventDefault() method of the Event interface tells the user agent that the event is being explicitly handled, so its default action, such as page scrolling, link navigation, or pasting text, should not be taken.</summary>
        public void PreventDefault() => Method();

        /// <summary>The repeat read-only property of the KeyboardEvent interface returns a boolean value that is true if the given key is being held down such that it is automatically repeating.</summary>
        public ReadOnly<bool> Repeat => ReadOnly<bool>();

        /// <summary>The KeyboardEvent.shiftKey read-only property is a boolean value that indicates if the shift key was pressed (true) or not (false) when the event occurred.</summary>
        public ReadOnly<bool> ShiftKey => ReadOnly<bool>();

        /// <summary>The stopImmediatePropagation() method of the Event interface prevents other listeners of the same event from being called.</summary>
        public void StopImmediatePropagation() => Method();

        /// <summary>The stopPropagation() method of the Event interface prevents further propagation of the current event in the capturing and bubbling phases.</summary>
        public void StopPropagation() => Method();

        /// <summary>The read-only target property of the Event interface is a reference to the object onto which the event was dispatched.</summary>
        public EventTarget Target => LiveObject<EventTarget>(nullable: true);

        /// <summary>The timeStamp read-only property of the Event interface returns the time (in milliseconds) at which the event was created.</summary>
        public ReadOnly<double> TimeStamp => ReadOnly<double>();

        /// <summary>The type read-only property of the Event interface returns a string containing the event's type.</summary>
        public ReadOnly<string> Type => ReadOnly<string>();
    }

    /// <summary>What EJ2 passes or holds as DatePicker.BlurEventArgs.model.</summary>
    [Mirrors("@syncfusion/ej2-calendars", "DatePicker.BlurEventArgs.model")]
    public sealed class BlurEventArgsModel : JsObject
    {
        /// <summary>Gets allowEdit, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> AllowEdit => Property<bool>();

        /// <summary>Gets calendarMode, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> CalendarMode => Property<string>();

        /// <summary>Gets dayHeaderFormat, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> DayHeaderFormat => Property<string>();

        /// <summary>Gets depth, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Depth => Property<string>();

        /// <summary>Gets enableMask, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> EnableMask => Property<bool>();

        /// <summary>Gets enablePersistence, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> EnablePersistence => Property<bool>();

        /// <summary>Gets enableRtl, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> EnableRtl => Property<bool>();

        /// <summary>Gets enabled, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> Enabled => Property<bool>();

        /// <summary>Gets firstDayOfWeek, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> FirstDayOfWeek => Property<double>();

        /// <summary>Gets floatLabelType, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> FloatLabelType => Property<string>();

        /// <summary>Gets format, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Format => Property<string>();

        /// <summary>Gets fullScreenMode, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> FullScreenMode => Property<bool>();

        /// <summary>Gets htmlAttributes, which EJ2 passes here at run time (seen by the probe).</summary>
        public BlurEventArgsModelHtmlAttributes HtmlAttributes => LiveObject<BlurEventArgsModelHtmlAttributes>();

        /// <summary>Gets isMultiSelection, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsMultiSelection => Property<bool>();

        /// <summary>Gets locale, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Locale => Property<string>();

        /// <summary>Gets openOnFocus, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> OpenOnFocus => Property<bool>();

        /// <summary>Gets placeholder, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Placeholder => Property<string>();

        /// <summary>Gets readonly, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> Readonly => Property<bool>();

        /// <summary>Gets showClearButton, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> ShowClearButton => Property<bool>();

        /// <summary>Gets showTodayButton, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> ShowTodayButton => Property<bool>();

        /// <summary>Gets start, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Start => Property<string>();

        /// <summary>Gets strictMode, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> StrictMode => Property<bool>();

        /// <summary>Gets weekNumber, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> WeekNumber => Property<bool>();

        /// <summary>Gets zIndex, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> ZIndex => Property<int>();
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

    /// <summary>Represents the Popup Component html Popup Content typescript var popupObj = new Popup(); popupObj.appendTo("#popup");.</summary>
    [Mirrors("@syncfusion/ej2-popups", "Popup")]
    public sealed class Popup : JsObject
    {
        /// <summary>specifies the action that should happen when scroll the target-parent container.</summary>
        public Property<FusionDatePickerActionOnScrollType> ActionOnScroll => Property<FusionDatePickerActionOnScrollType>();

        /// <summary>Mirrors EJ2's allowServerDataBinding.</summary>
        public Property<bool> AllowServerDataBinding => Property<bool>();

        /// <summary>Appends the control within the given HTML element.</summary>
        public void AppendTo(TypedSource<HTEle?> selector) => Method([(Arg<HTEle?>)selector]);

        /// <summary>Appends the control within the given HTML element.</summary>
        public void AppendTo(Arg<string> selector) => Method([selector]);

        /// <summary>Appends the control within the given HTML element.</summary>
        public void AppendTo() => Method();

        /// <summary>Trigger the event once closed the popup.</summary>
        public Event<CloseEventArgs> Close => Event<CloseEventArgs>();

        /// <summary>Specifies the collision handler settings of the component.</summary>
        public CollisionAxis Collision => LiveObject<CollisionAxis>();

        /// <summary>Specifies the content of the popup element, it can be string or HTMLElement.</summary>
        public Property<string?> Content => Property<string?>();

        /// <summary>Specifies the content of the popup element, it can be string or HTMLElement.</summary>
        public HTEle ContentElement => LiveObject<HTEle>(name: "content", nullable: true);

        /// <summary>When invoked, applies the pending property changes immediately to the component.</summary>
        public void DataBind() => Method();

        /// <summary>To destroy the control.</summary>
        public void Destroy() => Method();

        /// <summary>Mirrors EJ2's ej2StatePersistenceVersion.</summary>
        public Property<string> Ej2StatePersistenceVersion => Property<string>();

        /// <summary>Mirrors EJ2's element.</summary>
        public HTEle Element => LiveObject<HTEle>();

        /// <summary>Enable or disable persisting component's state between page reloads.</summary>
        public Property<bool> EnablePersistence => Property<bool>();

        /// <summary>specifies the rtl direction state of the popup element.</summary>
        public Property<bool> EnableRtl => Property<bool>();

        /// <summary>Returns the route element of the component.</summary>
        public HTEle GetRootElement() => ReturnedObject<HTEle>();

        /// <summary>Gets scrollable parent elements for the given element.</summary>
        public LiveObjects<HTEle> GetScrollableParent(TypedSource<HTEle> element) => ReturnedObjects<HTEle>([(Arg<HTEle>)element]);

        /// <summary>Specifies the height of the popup element.</summary>
        public WriteOnly<double> HeightNumber => WriteOnly<double>(name: "height");

        /// <summary>Specifies the height of the popup element.</summary>
        public WriteOnly<string> Height => WriteOnly<string>();

        /// <summary>Hides the popup element from screen.</summary>
        public void Hide(TypedSource<AnimationModel?> animationOptions) => Method([(Arg<AnimationModel?>)animationOptions]);

        /// <summary>Hides the popup element from screen.</summary>
        public void Hide() => Method();

        /// <summary>specifies the animation that should happen when popup closes.</summary>
        public AnimationModel HideAnimation => LiveObject<AnimationModel>();

        /// <summary>Mirrors EJ2's ignoreCollectionWatch.</summary>
        public Property<bool> IgnoreCollectionWatch => Property<bool>();

        /// <summary>Mirrors EJ2's isAngular.</summary>
        public Property<bool> IsAngular => Property<bool>();

        /// <summary>Mirrors EJ2's isDestroyed.</summary>
        public Property<bool> IsDestroyed => Property<bool>();

        /// <summary>Mirrors EJ2's isReact.</summary>
        public Property<bool> IsReact => Property<bool>();

        /// <summary>Mirrors EJ2's isServerRendered.</summary>
        public Property<bool> IsServerRendered => Property<bool>();

        /// <summary>Mirrors EJ2's isVue.</summary>
        public Property<bool> IsVue => Property<bool>();

        /// <summary>Overrides the global culture and localization value for this component.</summary>
        public Property<string> Locale => Property<string>();

        /// <summary>specifies the popup element offset-x value, respective to the relative element.</summary>
        public Property<double> OffsetX => Property<double>();

        /// <summary>specifies the popup element offset-y value, respective to the relative element.</summary>
        public Property<double> OffsetY => Property<double>();

        /// <summary>Triggers the event once opened the popup.</summary>
        public Event<OpenEventArgs> Open => Event<OpenEventArgs>();

        /// <summary>Specifies the popup element position, respective to the relative element.</summary>
        public PositionDataModel Position => LiveObject<PositionDataModel>();

        /// <summary>Applies all the pending property changes and render the component again.</summary>
        public void Refresh() => Method();

        /// <summary>Based on the relative element and offset values, Popup element position will refreshed.</summary>
        public void RefreshPosition(TypedSource<HTEle?> target, Arg<bool> collision) => Method([(Arg<HTEle?>)target, collision]);

        /// <summary>Based on the relative element and offset values, Popup element position will refreshed.</summary>
        public void RefreshPosition(TypedSource<HTEle?> target) => Method([(Arg<HTEle?>)target]);

        /// <summary>Based on the relative element and offset values, Popup element position will refreshed.</summary>
        public void RefreshPosition() => Method();

        /// <summary>Specifies the relative container element of the popup element.Based on the relative element, popup element will be positioned.</summary>
        public Property<string> RelateTo => Property<string>();

        /// <summary>Specifies the relative container element of the popup element.Based on the relative element, popup element will be positioned.</summary>
        public HTEle RelateToElement => LiveObject<HTEle>(name: "relateTo");

        /// <summary>To resolve if any collision occurs.</summary>
        public void ResolveCollision() => Method();

        /// <summary>Mirrors EJ2's serverDataBind.</summary>
        public void ServerDataBind() => Method();

        /// <summary>Shows the popup element from screen.</summary>
        public void Show(TypedSource<AnimationModel?> animationOptions, TypedSource<HTEle?> relativeElement) => Method([(Arg<AnimationModel?>)animationOptions, (Arg<HTEle?>)relativeElement]);

        /// <summary>Shows the popup element from screen.</summary>
        public void Show(TypedSource<AnimationModel?> animationOptions) => Method([(Arg<AnimationModel?>)animationOptions]);

        /// <summary>Shows the popup element from screen.</summary>
        public void Show() => Method();

        /// <summary>specifies the animation that should happen when popup open.</summary>
        public AnimationModel ShowAnimation => LiveObject<AnimationModel>();

        /// <summary>Specifies the relative element type of the component.</summary>
        public Property<FusionDatePickerTargetType> TargetType => Property<FusionDatePickerTargetType>();

        /// <summary>Mirrors EJ2's unwireScrollEvents.</summary>
        public void UnwireScrollEvents() => Method();

        /// <summary>Specifies the collision detectable container element of the component.</summary>
        public HTEle ViewPortElement => LiveObject<HTEle>(nullable: true);

        /// <summary>Specifies the height of the popup element.</summary>
        public WriteOnly<double> WidthNumber => WriteOnly<double>(name: "width");

        /// <summary>Specifies the height of the popup element.</summary>
        public WriteOnly<string> Width => WriteOnly<string>();

        /// <summary>Mirrors EJ2's wireScrollEvents.</summary>
        public void WireScrollEvents() => Method();

        /// <summary>specifies the z-index value of the popup element.</summary>
        public Property<int> ZIndex => Property<int>();

        /// <summary>Specifies the content of the popup element, it can be string or HTMLElement.</summary>
        public ReadOnly<HTEle?> ContentElementSource => ReadOnly<HTEle?>(name: "content");

        /// <summary>Mirrors EJ2's element.</summary>
        public ReadOnly<HTEle> ElementSource => ReadOnly<HTEle>(name: "element");

        /// <summary>specifies the animation that should happen when popup closes.</summary>
        public ReadOnly<AnimationModel> HideAnimationSource => ReadOnly<AnimationModel>(name: "hideAnimation");

        /// <summary>Specifies the relative container element of the popup element.Based on the relative element, popup element will be positioned.</summary>
        public ReadOnly<HTEle> RelateToElementSource => ReadOnly<HTEle>(name: "relateTo");

        /// <summary>specifies the animation that should happen when popup open.</summary>
        public ReadOnly<AnimationModel> ShowAnimationSource => ReadOnly<AnimationModel>(name: "showAnimation");

        /// <summary>Specifies the collision detectable container element of the component.</summary>
        public ReadOnly<HTEle?> ViewPortElementSource => ReadOnly<HTEle?>(name: "viewPortElement");
    }

    /// <summary>What EJ2 passes or holds as DatePicker.FocusEventArgs.model.</summary>
    [Mirrors("@syncfusion/ej2-calendars", "DatePicker.FocusEventArgs.model")]
    public sealed class FocusEventArgsModel : JsObject
    {
        /// <summary>Gets allowEdit, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> AllowEdit => Property<bool>();

        /// <summary>Gets calendarMode, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> CalendarMode => Property<string>();

        /// <summary>Gets dayHeaderFormat, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> DayHeaderFormat => Property<string>();

        /// <summary>Gets depth, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Depth => Property<string>();

        /// <summary>Gets enableMask, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> EnableMask => Property<bool>();

        /// <summary>Gets enablePersistence, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> EnablePersistence => Property<bool>();

        /// <summary>Gets enableRtl, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> EnableRtl => Property<bool>();

        /// <summary>Gets enabled, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> Enabled => Property<bool>();

        /// <summary>Gets firstDayOfWeek, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> FirstDayOfWeek => Property<double>();

        /// <summary>Gets floatLabelType, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> FloatLabelType => Property<string>();

        /// <summary>Gets format, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Format => Property<string>();

        /// <summary>Gets fullScreenMode, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> FullScreenMode => Property<bool>();

        /// <summary>Gets htmlAttributes, which EJ2 passes here at run time (seen by the probe).</summary>
        public FocusEventArgsModelHtmlAttributes HtmlAttributes => LiveObject<FocusEventArgsModelHtmlAttributes>();

        /// <summary>Gets isMultiSelection, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsMultiSelection => Property<bool>();

        /// <summary>Gets locale, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Locale => Property<string>();

        /// <summary>Gets openOnFocus, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> OpenOnFocus => Property<bool>(optional: true);

        /// <summary>Gets placeholder, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Placeholder => Property<string>();

        /// <summary>Gets readonly, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> Readonly => Property<bool>();

        /// <summary>Gets showClearButton, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> ShowClearButton => Property<bool>();

        /// <summary>Gets showTodayButton, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> ShowTodayButton => Property<bool>();

        /// <summary>Gets start, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Start => Property<string>();

        /// <summary>Gets strictMode, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> StrictMode => Property<bool>();

        /// <summary>Gets weekNumber, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> WeekNumber => Property<bool>();

        /// <summary>Gets zIndex, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> ZIndex => Property<int>(optional: true);
    }

    /// <summary>The EventTarget interface is implemented by objects that can receive events and may have listeners for them.</summary>
    [Mirrors("lib.dom", "EventTarget")]
    public sealed class EventTarget : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as DatePicker.BlurEventArgs.model.htmlAttributes.</summary>
    [Mirrors("@syncfusion/ej2-calendars", "DatePicker.BlurEventArgs.model.htmlAttributes")]
    public sealed class BlurEventArgsModelHtmlAttributes : JsObject
    {
    }

    /// <summary>Provides information about a CollisionAxis.</summary>
    [Mirrors("@syncfusion/ej2-popups", "CollisionAxis")]
    public sealed class CollisionAxis : JsObject
    {
        /// <summary>specify the collision handler for a X-Axis.</summary>
        public Property<FusionDatePickerCollisionType> X => Property<FusionDatePickerCollisionType>(name: "X", optional: true);

        /// <summary>specify the collision handler for a Y-Axis.</summary>
        public Property<FusionDatePickerCollisionType> Y => Property<FusionDatePickerCollisionType>(name: "Y", optional: true);
    }

    /// <summary>Interface for a class Animation.</summary>
    [Mirrors("@syncfusion/ej2-base", "AnimationModel")]
    public sealed class AnimationModel : JsObject
    {
        /// <summary>Triggers when the animation is started.</summary>
        public Event<AnimationOptions> Begin => Event<AnimationOptions>();

        /// <summary>Specify the delay to start animation.</summary>
        public Property<double> Delay => Property<double>(optional: true);

        /// <summary>Specify the duration to animate.</summary>
        public Property<double> Duration => Property<double>(optional: true);

        /// <summary>Triggers when animation is completed.</summary>
        public Event<AnimationOptions> End => Event<AnimationOptions>();

        /// <summary>Triggers when animation is failed due to any scripts.</summary>
        public Event<AnimationOptions> Fail => Event<AnimationOptions>();

        /// <summary>Specify the type of animation.</summary>
        public Property<FusionDatePickerEffect> Name => Property<FusionDatePickerEffect>(optional: true);

        /// <summary>Triggers when animation is in-progress.</summary>
        public Event<AnimationOptions> Progress => Event<AnimationOptions>();

        /// <summary>Specify the animation timing function.</summary>
        public Property<string> TimingFunction => Property<string>(optional: true);
    }

    /// <summary>Interface for a class PositionData.</summary>
    [Mirrors("@syncfusion/ej2-popups", "PositionDataModel")]
    public sealed class PositionDataModel : JsObject
    {
        /// <summary>specify the offset left value.</summary>
        public WriteOnly<double> XNumber => WriteOnly<double>(name: "X", optional: true);

        /// <summary>specify the offset left value.</summary>
        public WriteOnly<string> X => WriteOnly<string>(name: "X", optional: true);

        /// <summary>specify the offset top value.</summary>
        public WriteOnly<double> YNumber => WriteOnly<double>(name: "Y", optional: true);

        /// <summary>specify the offset top value.</summary>
        public WriteOnly<string> Y => WriteOnly<string>(name: "Y", optional: true);
    }

    /// <summary>What EJ2 passes or holds as DatePicker.FocusEventArgs.model.htmlAttributes.</summary>
    [Mirrors("@syncfusion/ej2-calendars", "DatePicker.FocusEventArgs.model.htmlAttributes")]
    public sealed class FocusEventArgsModelHtmlAttributes : JsObject
    {
    }

    /// <summary>Animation event argument for progress event handler.</summary>
    [Mirrors("@syncfusion/ej2-base", "AnimationOptions")]
    public sealed class AnimationOptions : JsObject
    {
        /// <summary>Triggers when the animation is started.</summary>
        public Event<AnimationOptions> Begin => Event<AnimationOptions>();

        /// <summary>Specify the delay to start animation.</summary>
        public Property<double> Delay => Property<double>(optional: true);

        /// <summary>Specify the duration to animate.</summary>
        public Property<double> Duration => Property<double>(optional: true);

        /// <summary>Get current animation element in progress EventHandler.</summary>
        public HTEle Element => LiveObject<HTEle>(optional: true);

        /// <summary>Triggers when animation is completed.</summary>
        public Event<AnimationOptions> End => Event<AnimationOptions>();

        /// <summary>Triggers when animation is failed due to any scripts.</summary>
        public Event<AnimationOptions> Fail => Event<AnimationOptions>();

        /// <summary>Specify the type of animation.</summary>
        public Property<FusionDatePickerEffect> Name => Property<FusionDatePickerEffect>(optional: true);

        /// <summary>Triggers when animation is in-progress.</summary>
        public Event<AnimationOptions> Progress => Event<AnimationOptions>();

        /// <summary>Get current time-stamp in progress EventHandler.</summary>
        public Property<double> TimeStamp => Property<double>(optional: true);

        /// <summary>Specify the animation timing function.</summary>
        public Property<string> TimingFunction => Property<string>(optional: true);

        /// <summary>Get current animation element in progress EventHandler.</summary>
        public ReadOnly<HTEle?> ElementSource => ReadOnly<HTEle?>(name: "element", optional: true);
    }
}

/// <summary>A value EJ2 takes or answers as FormatObject, built in C#.</summary>
[Mirrors("@syncfusion/ej2-calendars", "FormatObject")]
public sealed class FusionDatePickerFormatObject
{
    /// <summary>Specifies the format in which the date format will process.</summary>
    [JsonPropertyName("skeleton")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Skeleton { get; init; }
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionDatePickerActionOnScrollType>))]
public enum FusionDatePickerActionOnScrollType
{
    /// <summary>EJ2's hide.</summary>
    [JsonStringEnumMemberName("hide")]
    Hide,

    /// <summary>EJ2's none.</summary>
    [JsonStringEnumMemberName("none")]
    None,

    /// <summary>EJ2's reposition.</summary>
    [JsonStringEnumMemberName("reposition")]
    Reposition,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionDatePickerCalendarType>))]
public enum FusionDatePickerCalendarType
{
    /// <summary>EJ2's Gregorian.</summary>
    [JsonStringEnumMemberName("Gregorian")]
    Gregorian,

    /// <summary>EJ2's Islamic.</summary>
    [JsonStringEnumMemberName("Islamic")]
    Islamic,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionDatePickerCalendarView>))]
public enum FusionDatePickerCalendarView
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionDatePickerCollisionType>))]
public enum FusionDatePickerCollisionType
{
    /// <summary>EJ2's fit.</summary>
    [JsonStringEnumMemberName("fit")]
    Fit,

    /// <summary>EJ2's flip.</summary>
    [JsonStringEnumMemberName("flip")]
    Flip,

    /// <summary>EJ2's none.</summary>
    [JsonStringEnumMemberName("none")]
    None,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionDatePickerDayHeaderFormats>))]
public enum FusionDatePickerDayHeaderFormats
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionDatePickerEffect>))]
public enum FusionDatePickerEffect
{
    /// <summary>EJ2's FadeIn.</summary>
    [JsonStringEnumMemberName("FadeIn")]
    FadeIn,

    /// <summary>EJ2's FadeOut.</summary>
    [JsonStringEnumMemberName("FadeOut")]
    FadeOut,

    /// <summary>EJ2's FadeZoomIn.</summary>
    [JsonStringEnumMemberName("FadeZoomIn")]
    FadeZoomIn,

    /// <summary>EJ2's FadeZoomOut.</summary>
    [JsonStringEnumMemberName("FadeZoomOut")]
    FadeZoomOut,

    /// <summary>EJ2's FlipLeftDownIn.</summary>
    [JsonStringEnumMemberName("FlipLeftDownIn")]
    FlipLeftDownIn,

    /// <summary>EJ2's FlipLeftDownOut.</summary>
    [JsonStringEnumMemberName("FlipLeftDownOut")]
    FlipLeftDownOut,

    /// <summary>EJ2's FlipLeftUpIn.</summary>
    [JsonStringEnumMemberName("FlipLeftUpIn")]
    FlipLeftUpIn,

    /// <summary>EJ2's FlipLeftUpOut.</summary>
    [JsonStringEnumMemberName("FlipLeftUpOut")]
    FlipLeftUpOut,

    /// <summary>EJ2's FlipRightDownIn.</summary>
    [JsonStringEnumMemberName("FlipRightDownIn")]
    FlipRightDownIn,

    /// <summary>EJ2's FlipRightDownOut.</summary>
    [JsonStringEnumMemberName("FlipRightDownOut")]
    FlipRightDownOut,

    /// <summary>EJ2's FlipRightUpIn.</summary>
    [JsonStringEnumMemberName("FlipRightUpIn")]
    FlipRightUpIn,

    /// <summary>EJ2's FlipRightUpOut.</summary>
    [JsonStringEnumMemberName("FlipRightUpOut")]
    FlipRightUpOut,

    /// <summary>EJ2's FlipXDownIn.</summary>
    [JsonStringEnumMemberName("FlipXDownIn")]
    FlipXDownIn,

    /// <summary>EJ2's FlipXDownOut.</summary>
    [JsonStringEnumMemberName("FlipXDownOut")]
    FlipXDownOut,

    /// <summary>EJ2's FlipXUpIn.</summary>
    [JsonStringEnumMemberName("FlipXUpIn")]
    FlipXUpIn,

    /// <summary>EJ2's FlipXUpOut.</summary>
    [JsonStringEnumMemberName("FlipXUpOut")]
    FlipXUpOut,

    /// <summary>EJ2's FlipYLeftIn.</summary>
    [JsonStringEnumMemberName("FlipYLeftIn")]
    FlipYLeftIn,

    /// <summary>EJ2's FlipYLeftOut.</summary>
    [JsonStringEnumMemberName("FlipYLeftOut")]
    FlipYLeftOut,

    /// <summary>EJ2's FlipYRightIn.</summary>
    [JsonStringEnumMemberName("FlipYRightIn")]
    FlipYRightIn,

    /// <summary>EJ2's FlipYRightOut.</summary>
    [JsonStringEnumMemberName("FlipYRightOut")]
    FlipYRightOut,

    /// <summary>EJ2's SlideBottomIn.</summary>
    [JsonStringEnumMemberName("SlideBottomIn")]
    SlideBottomIn,

    /// <summary>EJ2's SlideBottomOut.</summary>
    [JsonStringEnumMemberName("SlideBottomOut")]
    SlideBottomOut,

    /// <summary>EJ2's SlideDown.</summary>
    [JsonStringEnumMemberName("SlideDown")]
    SlideDown,

    /// <summary>EJ2's SlideLeft.</summary>
    [JsonStringEnumMemberName("SlideLeft")]
    SlideLeft,

    /// <summary>EJ2's SlideLeftIn.</summary>
    [JsonStringEnumMemberName("SlideLeftIn")]
    SlideLeftIn,

    /// <summary>EJ2's SlideLeftOut.</summary>
    [JsonStringEnumMemberName("SlideLeftOut")]
    SlideLeftOut,

    /// <summary>EJ2's SlideRight.</summary>
    [JsonStringEnumMemberName("SlideRight")]
    SlideRight,

    /// <summary>EJ2's SlideRightIn.</summary>
    [JsonStringEnumMemberName("SlideRightIn")]
    SlideRightIn,

    /// <summary>EJ2's SlideRightOut.</summary>
    [JsonStringEnumMemberName("SlideRightOut")]
    SlideRightOut,

    /// <summary>EJ2's SlideTopIn.</summary>
    [JsonStringEnumMemberName("SlideTopIn")]
    SlideTopIn,

    /// <summary>EJ2's SlideTopOut.</summary>
    [JsonStringEnumMemberName("SlideTopOut")]
    SlideTopOut,

    /// <summary>EJ2's SlideUp.</summary>
    [JsonStringEnumMemberName("SlideUp")]
    SlideUp,

    /// <summary>EJ2's ZoomIn.</summary>
    [JsonStringEnumMemberName("ZoomIn")]
    ZoomIn,

    /// <summary>EJ2's ZoomOut.</summary>
    [JsonStringEnumMemberName("ZoomOut")]
    ZoomOut,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionDatePickerFloatLabelType>))]
public enum FusionDatePickerFloatLabelType
{
    /// <summary>EJ2's Always.</summary>
    [JsonStringEnumMemberName("Always")]
    Always,

    /// <summary>EJ2's Auto.</summary>
    [JsonStringEnumMemberName("Auto")]
    Auto,

    /// <summary>EJ2's Never.</summary>
    [JsonStringEnumMemberName("Never")]
    Never,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionDatePickerTargetType>))]
public enum FusionDatePickerTargetType
{
    /// <summary>EJ2's container.</summary>
    [JsonStringEnumMemberName("container")]
    Container,

    /// <summary>EJ2's relative.</summary>
    [JsonStringEnumMemberName("relative")]
    Relative,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionDatePickerWeekRule>))]
public enum FusionDatePickerWeekRule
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
