using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Alis.Reactive.Declarations;
using Alis.Reactive.InputsAndIds;
using Alis.Reactive.ValuesAndSources;

namespace Alis.Reactive.Fusion.FusionComponents;

/// <summary>
/// A date range picker: EJ2's DateRangePicker, which holds the first and the last day of the range a person chose.
/// </summary>
[Mirrors("@syncfusion/ej2-calendars", "DateRangePicker")]
public sealed class FusionDateRangePicker : FusionComponent, IInputComponent
{
    /// <summary>&gt; Support for allowEdit has been provided from [v16.2.46](https://ej2.syncfusion.com/angular/documentation/release-notes/16.2.46/#daterangepicker).</summary>
    public Property<bool> AllowEdit => Property<bool>();

    /// <summary>Triggers when the control loses the focus.</summary>
    public Event<BlurEventArgs> Blur => Event<BlurEventArgs>();

    /// <summary>Gets or sets the Calendar's Type like gregorian or islamic.</summary>
    public Property<FusionDateRangePickerCalendarType> CalendarMode => Property<FusionDateRangePickerCalendarType>();

    /// <summary>Triggers when the Calendar value is changed.</summary>
    public Event<RangeEventArgs> Change => Event<RangeEventArgs>();

    /// <summary>Triggers when daterangepicker value is cleared using clear button.</summary>
    public Event<ClearedEventArgs> Cleared => Event<ClearedEventArgs>();

    /// <summary>Triggers when the DateRangePicker is closed.</summary>
    public Event<CloseEventArgs> Close => Event<CloseEventArgs>();

    /// <summary>Sets the root CSS class to the DateRangePicker which allows you to customize the appearance.</summary>
    public Property<string> CssClass => Property<string>();

    /// <summary>Gets the current view of the Calendar.</summary>
    public MethodResult<string> CurrentView() => Method<string>();

    /// <summary>When invoked, applies the pending property changes immediately to the component.</summary>
    public void DataBind() => Method();

    /// <summary>Specifies the format of the day that to be displayed in header.</summary>
    public Property<FusionDateRangePickerDayHeaderFormats> DayHeaderFormat => Property<FusionDateRangePickerDayHeaderFormats>();

    /// <summary>Sets the maximum level of view (month, year, decade) in the Calendar.</summary>
    public Property<FusionDateRangePickerCalendarView> Depth => Property<FusionDateRangePickerCalendarView>();

    /// <summary>To destroy the widget.</summary>
    public void Destroy() => Method();

    /// <summary>Triggers when Calendar is destroyed.</summary>
    public Event<DestroyedEventArgs> Destroyed => Event<DestroyedEventArgs>();

    /// <summary>Mirrors EJ2's element.</summary>
    public HTEle Element => LiveObject<HTEle>();

    /// <summary>Enable or disable the persisting component's state between the page reloads.</summary>
    public Property<bool> EnablePersistence => Property<bool>();

    /// <summary>Enable or disable rendering component in right to left direction.</summary>
    public Property<bool> EnableRtl => Property<bool>();

    /// <summary>Specifies the component to be disabled which prevents the DateRangePicker from user interactions.</summary>
    public Property<bool> Enabled => Property<bool>();

    /// <summary>Gets or sets the end date of the date range selection.</summary>
    public Property<DateTime?> EndDate => Property<DateTime?>();

    /// <summary>Gets or sets the Calendar's first day of the week.</summary>
    public Property<double?> FirstDayOfWeek => Property<double?>();

    /// <summary>Specifies the placeholder text to be floated.</summary>
    public Property<FusionDateRangePickerFloatLabelType> FloatLabelType => Property<FusionDateRangePickerFloatLabelType>();

    /// <summary>Triggers when the control gets focus.</summary>
    public Event<FocusEventArgs> Focus => Event<FocusEventArgs>();

    /// <summary>Sets the focus to widget for interaction.</summary>
    public void FocusIn() => Method();

    /// <summary>Remove the focus from widget, if the widget is in focus state.</summary>
    public void FocusOut() => Method();

    /// <summary>Sets or gets the required date format to the start and end date string.</summary>
    public Property<string?> Format => Property<string?>();

    /// <summary>Sets or gets the required date format to the start and end date string.</summary>
    public WriteOnly<FusionDateRangePickerRangeFormatObject?> FormatObject => WriteOnly<FusionDateRangePickerRangeFormatObject?>(name: "format");

    /// <summary>Specifies the component popup display full screen in mobile devices.</summary>
    public Property<bool> FullScreenMode => Property<bool>();

    /// <summary>Return the properties that are maintained upon browser refresh.</summary>
    public MethodResult<string> GetPersistData() => Method<string>();

    /// <summary>Returns the route element of the component.</summary>
    public HTEle GetRootElement() => ReturnedObject<HTEle>();

    /// <summary>Return the selected range and day span in the DateRangePicker.</summary>
    public MethodResult<TRow?> GetSelectedRange<TRow>() => Method<TRow?>();

    /// <summary>To close the Popup container in the DateRangePicker component.</summary>
    public void Hide(TypedSource<KeyboardEventArgs?> @event) => Method([(Arg<KeyboardEventArgs?>)@event]);

    /// <summary>To close the Popup container in the DateRangePicker component.</summary>
    public void Hide(TypedSource<EventObject?> @event) => Method([(Arg<EventObject?>)@event]);

    /// <summary>To close the Popup container in the DateRangePicker component.</summary>
    public void Hide() => Method();

    /// <summary>You can add the additional html attributes such as disabled, value etc., to the element.</summary>
    public Property<IReadOnlyDictionary<string, string>> HtmlAttributes => Property<IReadOnlyDictionary<string, string>>();

    /// <summary>Specifies an array of acceptable date input formats for parsing user input.</summary>
    public Property<IReadOnlyList<string>?> InputFormats => Property<IReadOnlyList<string>?>();

    /// <summary>Specifies an array of acceptable date input formats for parsing user input.</summary>
    public WriteOnly<IReadOnlyList<FusionDateRangePickerRangeFormatObject>?> InputFormatsObjects => WriteOnly<IReadOnlyList<FusionDateRangePickerRangeFormatObject>?>(name: "inputFormats");

    /// <summary>Mirrors EJ2's isDestroyed.</summary>
    public Property<bool> IsDestroyed => Property<bool>();

    /// <summary>Mirrors EJ2's islamicModule.</summary>
    public Islamic IslamicModule => LiveObject<Islamic>();

    /// <summary>Customizes the key actions in DateRangePicker.</summary>
    public Property<IReadOnlyDictionary<string, string>?> KeyConfigs => Property<IReadOnlyDictionary<string, string>?>();

    /// <summary>Overrides the global culture and localization value for this component.</summary>
    public Property<string> Locale => Property<string>();

    /// <summary>Gets or sets the maximum date that can be selected in the calendar-popup.</summary>
    public Property<DateTime> Max => Property<DateTime>();

    /// <summary>Specifies the maximum span of days that can be allowed in a date range selection.</summary>
    public Property<double?> MaxDays => Property<double?>();

    /// <summary>Gets or sets the minimum date that can be selected in the calendar-popup.</summary>
    public Property<DateTime> Min => Property<DateTime>();

    /// <summary>Specifies the minimum span of days that can be allowed in date range selection.</summary>
    public Property<double?> MinDays => Property<double?>();

    /// <summary>Triggers when the Calendar is navigated to another view or within the same level of view.</summary>
    public Event<NavigatedEventArgs> Navigated => Event<NavigatedEventArgs>();

    /// <summary>Triggers when the DateRangePicker is opened.</summary>
    public Event<OpenEventArgs> Open => Event<OpenEventArgs>();

    /// <summary>By default, the popup opens while clicking on the daterangepicker icon.</summary>
    public Property<bool> OpenOnFocus => Property<bool>();

    /// <summary>Specifies the placeholder text that need to be displayed in the DateRangePicker component.</summary>
    public Property<string?> Placeholder => Property<string?>();

    /// <summary>Set the predefined ranges which let the user pick required range easily in a component.</summary>
    public LiveObjects<PresetsModel> Presets => LiveObjects<PresetsModel>(nullable: true);

    /// <summary>Denies the editing the ranges in the DateRangePicker component.</summary>
    public Property<bool> Readonly => Property<bool>();

    /// <summary>Applies all the pending property changes and render the component again.</summary>
    public void Refresh() => Method();

    /// <summary>Triggers when each day cell of the Calendar is rendered.</summary>
    public Event<RenderDayCellEventArgs> RenderDayCell => Event<RenderDayCellEventArgs>();

    /// <summary>Mirrors EJ2's requiredModules.</summary>
    public LiveObjects<ModuleDeclaration> RequiredModules() => ReturnedObjects<ModuleDeclaration>();

    /// <summary>Triggers on selecting the start and end date.</summary>
    public Event<SelectEventArgs> Select => Event<SelectEventArgs>();

    /// <summary>Sets or gets the string that used between the start and end date string.</summary>
    public Property<string> Separator => Property<string>();

    /// <summary>By default, the date value will be processed based on system time zone.</summary>
    public Property<double?> ServerTimezoneOffset => Property<double?>();

    /// <summary>To open the Popup container in the DateRangePicker component.</summary>
    public void Show(TypedSource<HTEle?> element, TypedSource<KeyboardEventArgs?> @event) => Method([(Arg<HTEle?>)element, (Arg<KeyboardEventArgs?>)@event]);

    /// <summary>To open the Popup container in the DateRangePicker component.</summary>
    public void Show(TypedSource<HTEle?> element, TypedSource<EventObject?> @event) => Method([(Arg<HTEle?>)element, (Arg<EventObject?>)@event]);

    /// <summary>To open the Popup container in the DateRangePicker component.</summary>
    public void Show(TypedSource<HTEle?> element) => Method([(Arg<HTEle?>)element]);

    /// <summary>To open the Popup container in the DateRangePicker component.</summary>
    public void Show() => Method();

    /// <summary>Specifies whether to show or hide the clear icon.</summary>
    public Property<bool> ShowClearButton => Property<bool>();

    /// <summary>Specifies the initial view of the Calendar when it is opened.</summary>
    public Property<FusionDateRangePickerCalendarView> Start => Property<FusionDateRangePickerCalendarView>();

    /// <summary>Gets or sets the start date of the date range selection.</summary>
    public Property<DateTime?> StartDate => Property<DateTime?>();

    /// <summary>Specifies the component to act as strict which allows entering only a valid date range in a DateRangePicker.</summary>
    public Property<bool> StrictMode => Property<bool>();

    /// <summary>Gets or sets the start and end date of the Calendar.</summary>
    public Property<IReadOnlyList<DateTime>?> Value => Property<IReadOnlyList<DateTime>?>();

    /// <summary>Gets or sets the start and end date of the Calendar.</summary>
    public WriteOnly<FusionDateRangePickerDateRange?> ValueObject => WriteOnly<FusionDateRangePickerDateRange?>(name: "value");

    /// <summary>Determines whether the week number of the Calendar is to be displayed or not.</summary>
    public Property<bool> WeekNumber => Property<bool>();

    /// <summary>Specifies the rule for defining the first week of the year.</summary>
    public Property<FusionDateRangePickerWeekRule> WeekRule => Property<FusionDateRangePickerWeekRule>();

    /// <summary>Specifies the width of the DateRangePicker component.</summary>
    public WriteOnly<double> WidthNumber => WriteOnly<double>(name: "width");

    /// <summary>Specifies the width of the DateRangePicker component.</summary>
    public WriteOnly<string> Width => WriteOnly<string>();

    /// <summary>specifies the z-index value of the dateRangePicker popup element.</summary>
    public Property<int> ZIndex => Property<int>();

    /// <summary>Mirrors EJ2's element.</summary>
    public ReadOnly<HTEle> ElementSource => ReadOnly<HTEle>(name: "element");

    ComponentInput IInputComponent.Input => ComponentInput.Of(Value, committedBy: Change);

    /// <summary>Defines the argument for the blur event.</summary>
    [Mirrors("@syncfusion/ej2-calendars", "BlurEventArgs")]
    public sealed class BlurEventArgs : JsObject
    {
        /// <summary>Gets model, which EJ2 passes here at run time (seen by the probe).</summary>
        public BlurEventArgsModel Model => LiveObject<BlurEventArgsModel>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as RangeEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-calendars", "RangeEventArgs")]
    public sealed class RangeEventArgs : JsObject
    {
        /// <summary>Defines the day span between the range.</summary>
        public Property<double> DaySpan => Property<double>(optional: true);

        /// <summary>Specifies the element.</summary>
        public HTMLElement Element => LiveObject<HTMLElement>(optional: true);

        /// <summary>Defines the end date.</summary>
        public ReadOnly<DateTime?> EndDate => ReadOnly<DateTime?>(optional: true);

        /// <summary>Specifies the original event arguments.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event", optional: true, nullable: true);

        /// <summary>If the event is triggered by interaction, it returns true.</summary>
        public Property<bool> IsInteracted => Property<bool>(optional: true);

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Defines the start date.</summary>
        public ReadOnly<DateTime?> StartDate => ReadOnly<DateTime?>(optional: true);

        /// <summary>Defines the value string in the input element.</summary>
        public Property<string> Text => Property<string>(optional: true);

        /// <summary>Defines the value.</summary>
        public ReadOnly<IReadOnlyList<DateTime>?> Value => ReadOnly<IReadOnlyList<DateTime>?>(optional: true);

        /// <summary>Defines the value.</summary>
        public WriteOnly<FusionDateRangePickerDateRange> ValueObject => WriteOnly<FusionDateRangePickerDateRange>(name: "value", optional: true);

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

    /// <summary>What EJ2 passes or holds as DateRangePicker.close.</summary>
    [Mirrors("@syncfusion/ej2-calendars", "DateRangePicker.close")]
    public sealed class CloseEventArgs : JsObject
    {
        /// <summary>Gets cancel, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Gets date, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Date => Property<string>();

        /// <summary>Gets event, which EJ2 passes here at run time (seen by the probe).</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event", nullable: true);

        /// <summary>Gets model, which EJ2 passes here at run time (seen by the probe).</summary>
        public CloseEventArgsModel Model => LiveObject<CloseEventArgsModel>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Gets popup, which EJ2 passes here at run time (seen by the probe).</summary>
        public CloseEventArgsPopup Popup => LiveObject<CloseEventArgsPopup>();

        /// <summary>Gets event, which EJ2 passes here at run time (seen by the probe).</summary>
        public ReadOnly<EventObject?> EventValueSource => ReadOnly<EventObject?>(name: "event");
    }

    /// <summary>What EJ2 passes or holds as DateRangePicker.destroyed.</summary>
    [Mirrors("@syncfusion/ej2-calendars", "DateRangePicker.destroyed")]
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

    /// <summary>What EJ2 passes or holds as DateRangePicker.open.</summary>
    [Mirrors("@syncfusion/ej2-calendars", "DateRangePicker.open")]
    public sealed class OpenEventArgs : JsObject
    {
        /// <summary>Gets appendTo, which EJ2 passes here at run time (seen by the probe).</summary>
        public HTMLElement AppendTo => LiveObject<HTMLElement>();

        /// <summary>Gets cancel, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Gets date, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Date => Property<string>();

        /// <summary>Gets event, which EJ2 passes here at run time (seen by the probe).</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event", nullable: true);

        /// <summary>Gets model, which EJ2 passes here at run time (seen by the probe).</summary>
        public OpenEventArgsModel Model => LiveObject<OpenEventArgsModel>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Gets popup, which EJ2 passes here at run time (seen by the probe).</summary>
        public OpenEventArgsPopup Popup => LiveObject<OpenEventArgsPopup>();

        /// <summary>Gets event, which EJ2 passes here at run time (seen by the probe).</summary>
        public ReadOnly<EventObject?> EventValueSource => ReadOnly<EventObject?>(name: "event");
    }

    /// <summary>Interface for a class Presets.</summary>
    [Mirrors("@syncfusion/ej2-calendars", "PresetsModel")]
    public sealed class PresetsModel : JsObject
    {
        /// <summary>Defines the end date of the preset range.</summary>
        public Property<DateTime> End => Property<DateTime>(optional: true);

        /// <summary>Defines the label string of the preset range.</summary>
        public Property<string> Label => Property<string>(optional: true);

        /// <summary>Defines the start date of the preset range.</summary>
        public Property<DateTime> Start => Property<DateTime>(optional: true);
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

    /// <summary>What EJ2 passes or holds as DateRangePicker.select.</summary>
    [Mirrors("@syncfusion/ej2-calendars", "DateRangePicker.select")]
    public sealed class SelectEventArgs : JsObject
    {
        /// <summary>Gets daySpan, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> DaySpan => Property<double>();

        /// <summary>Gets element, which EJ2 passes here at run time (seen by the probe).</summary>
        public HTMLElement Element => LiveObject<HTMLElement>();

        /// <summary>Gets event, which EJ2 passes here at run time (seen by the probe).</summary>
        public MouseEvent EventValue => LiveObject<MouseEvent>(name: "event");

        /// <summary>Gets isInteracted, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsInteracted => Property<bool>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Gets text, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Text => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as DateRangePicker.BlurEventArgs.model.</summary>
    [Mirrors("@syncfusion/ej2-calendars", "DateRangePicker.BlurEventArgs.model")]
    public sealed class BlurEventArgsModel : JsObject
    {
        /// <summary>Gets allowEdit, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> AllowEdit => Property<bool>();

        /// <summary>Gets calendarMode, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> CalendarMode => Property<string>();

        /// <summary>Gets cssClass, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> CssClass => Property<string>();

        /// <summary>Gets dayHeaderFormat, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> DayHeaderFormat => Property<string>();

        /// <summary>Gets depth, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Depth => Property<string>();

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

        /// <summary>Gets locale, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Locale => Property<string>();

        /// <summary>Gets openOnFocus, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> OpenOnFocus => Property<bool>();

        /// <summary>Gets placeholder, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Placeholder => Property<string>();

        /// <summary>Gets readonly, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> Readonly => Property<bool>();

        /// <summary>Gets separator, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Separator => Property<string>();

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

        /// <summary>Gets width, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Width => Property<string>();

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

    /// <summary>What EJ2 passes or holds as DateRangePicker.close.model.</summary>
    [Mirrors("@syncfusion/ej2-calendars", "DateRangePicker.close.model")]
    public sealed class CloseEventArgsModel : JsObject
    {
        /// <summary>Gets allowEdit, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> AllowEdit => Property<bool>();

        /// <summary>Gets calendarMode, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> CalendarMode => Property<string>();

        /// <summary>Gets cssClass, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> CssClass => Property<string>();

        /// <summary>Gets dayHeaderFormat, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> DayHeaderFormat => Property<string>();

        /// <summary>Gets depth, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Depth => Property<string>();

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
        public CloseEventArgsModelHtmlAttributes HtmlAttributes => LiveObject<CloseEventArgsModelHtmlAttributes>();

        /// <summary>Gets locale, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Locale => Property<string>();

        /// <summary>Gets openOnFocus, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> OpenOnFocus => Property<bool>();

        /// <summary>Gets placeholder, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Placeholder => Property<string>();

        /// <summary>Gets readonly, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> Readonly => Property<bool>();

        /// <summary>Gets separator, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Separator => Property<string>();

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

        /// <summary>Gets width, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Width => Property<string>();

        /// <summary>Gets zIndex, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> ZIndex => Property<int>();
    }

    /// <summary>What EJ2 passes or holds as DateRangePicker.close.popup.</summary>
    [Mirrors("@syncfusion/ej2-calendars", "DateRangePicker.close.popup")]
    public sealed class CloseEventArgsPopup : JsObject
    {
        /// <summary>Gets actionOnScroll, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> ActionOnScroll => Property<string>();

        /// <summary>Gets collision, which EJ2 passes here at run time (seen by the probe).</summary>
        public CloseEventArgsPopupCollision Collision => LiveObject<CloseEventArgsPopupCollision>();

        /// <summary>Gets enablePersistence, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> EnablePersistence => Property<bool>();

        /// <summary>Gets enableRtl, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> EnableRtl => Property<bool>();

        /// <summary>Gets height, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Height => Property<string>();

        /// <summary>Gets locale, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Locale => Property<string>();

        /// <summary>Gets offsetX, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> OffsetX => Property<double>();

        /// <summary>Gets offsetY, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> OffsetY => Property<double>();

        /// <summary>Gets position, which EJ2 passes here at run time (seen by the probe).</summary>
        public CloseEventArgsPopupPosition Position => LiveObject<CloseEventArgsPopupPosition>();

        /// <summary>Gets relateTo, which EJ2 passes here at run time (seen by the probe).</summary>
        public HTMLElement RelateTo => LiveObject<HTMLElement>();

        /// <summary>Gets targetType, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> TargetType => Property<string>();

        /// <summary>Gets width, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Width => Property<string>();

        /// <summary>Gets zIndex, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> ZIndex => Property<int>();
    }

    /// <summary>What EJ2 passes or holds as DateRangePicker.FocusEventArgs.model.</summary>
    [Mirrors("@syncfusion/ej2-calendars", "DateRangePicker.FocusEventArgs.model")]
    public sealed class FocusEventArgsModel : JsObject
    {
        /// <summary>Gets allowEdit, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> AllowEdit => Property<bool>();

        /// <summary>Gets calendarMode, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> CalendarMode => Property<string>();

        /// <summary>Gets cssClass, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> CssClass => Property<string>();

        /// <summary>Gets depth, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Depth => Property<string>();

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

        /// <summary>Gets locale, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Locale => Property<string>();

        /// <summary>Gets placeholder, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Placeholder => Property<string>();

        /// <summary>Gets readonly, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> Readonly => Property<bool>();

        /// <summary>Gets separator, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Separator => Property<string>(optional: true);

        /// <summary>Gets showClearButton, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> ShowClearButton => Property<bool>();

        /// <summary>Gets start, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Start => Property<string>();

        /// <summary>Gets strictMode, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> StrictMode => Property<bool>();

        /// <summary>Gets width, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Width => Property<string>();
    }

    /// <summary>The EventTarget interface is implemented by objects that can receive events and may have listeners for them.</summary>
    [Mirrors("lib.dom", "EventTarget")]
    public sealed class EventTarget : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as DateRangePicker.open.model.</summary>
    [Mirrors("@syncfusion/ej2-calendars", "DateRangePicker.open.model")]
    public sealed class OpenEventArgsModel : JsObject
    {
        /// <summary>Gets allowEdit, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> AllowEdit => Property<bool>();

        /// <summary>Gets calendarMode, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> CalendarMode => Property<string>();

        /// <summary>Gets cssClass, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> CssClass => Property<string>();

        /// <summary>Gets dayHeaderFormat, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> DayHeaderFormat => Property<string>();

        /// <summary>Gets depth, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Depth => Property<string>();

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
        public OpenEventArgsModelHtmlAttributes HtmlAttributes => LiveObject<OpenEventArgsModelHtmlAttributes>();

        /// <summary>Gets locale, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Locale => Property<string>();

        /// <summary>Gets openOnFocus, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> OpenOnFocus => Property<bool>();

        /// <summary>Gets placeholder, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Placeholder => Property<string>();

        /// <summary>Gets readonly, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> Readonly => Property<bool>();

        /// <summary>Gets separator, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Separator => Property<string>();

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

        /// <summary>Gets width, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Width => Property<string>();

        /// <summary>Gets zIndex, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> ZIndex => Property<int>();
    }

    /// <summary>What EJ2 passes or holds as DateRangePicker.open.popup.</summary>
    [Mirrors("@syncfusion/ej2-calendars", "DateRangePicker.open.popup")]
    public sealed class OpenEventArgsPopup : JsObject
    {
        /// <summary>Gets collision, which EJ2 passes here at run time (seen by the probe).</summary>
        public OpenEventArgsPopupCollision Collision => LiveObject<OpenEventArgsPopupCollision>();

        /// <summary>Gets enablePersistence, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> EnablePersistence => Property<bool>();

        /// <summary>Gets enableRtl, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> EnableRtl => Property<bool>();

        /// <summary>Gets height, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Height => Property<string>();

        /// <summary>Gets locale, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Locale => Property<string>();

        /// <summary>Gets offsetX, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> OffsetX => Property<double>();

        /// <summary>Gets offsetY, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> OffsetY => Property<double>();

        /// <summary>Gets position, which EJ2 passes here at run time (seen by the probe).</summary>
        public OpenEventArgsPopupPosition Position => LiveObject<OpenEventArgsPopupPosition>();

        /// <summary>Gets relateTo, which EJ2 passes here at run time (seen by the probe).</summary>
        public HTMLElement RelateTo => LiveObject<HTMLElement>();

        /// <summary>Gets targetType, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> TargetType => Property<string>();

        /// <summary>Gets width, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Width => Property<string>();

        /// <summary>Gets zIndex, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> ZIndex => Property<int>();
    }

    /// <summary>The MouseEvent interface represents events that occur due to the user interacting with a pointing device (such as a mouse).</summary>
    [Mirrors("lib.dom", "MouseEvent")]
    public sealed class MouseEvent : JsObject
    {
        /// <summary>The MouseEvent.altKey read-only property is a boolean value that indicates whether the alt key was pressed or not when a given mouse event occurs.</summary>
        public ReadOnly<bool> AltKey => ReadOnly<bool>();

        /// <summary>The MouseEvent.button read-only property indicates which button was pressed or released on the mouse to trigger the event.</summary>
        public ReadOnly<double> Button => ReadOnly<double>();

        /// <summary>The clientX read-only property of the MouseEvent interface provides the horizontal coordinate within the application's viewport at which the event occurred (as opposed to the coordinate within the page).</summary>
        public ReadOnly<double> ClientX => ReadOnly<double>();

        /// <summary>The clientY read-only property of the MouseEvent interface provides the vertical coordinate within the application's viewport at which the event occurred (as opposed to the coordinate within the page).</summary>
        public ReadOnly<double> ClientY => ReadOnly<double>();

        /// <summary>The MouseEvent.ctrlKey read-only property is a boolean value that indicates whether the ctrl key was pressed or not when a given mouse event occurs.</summary>
        public ReadOnly<bool> CtrlKey => ReadOnly<bool>();

        /// <summary>The isTrusted read-only property of the Event interface is a boolean value that is true when the event was generated by the user agent (including via user actions and programmatic methods such as HTMLElement.focus()), and false when the event was dispatched via EventTarget.dispatchEvent().</summary>
        public ReadOnly<bool> IsTrusted => ReadOnly<bool>();

        /// <summary>The MouseEvent.metaKey read-only property is a boolean value that indicates whether the meta key was pressed or not when a given mouse event occurs.</summary>
        public ReadOnly<bool> MetaKey => ReadOnly<bool>();

        /// <summary>The pageX read-only property of the MouseEvent interface returns the X (horizontal) coordinate (in pixels) at which the mouse was clicked, relative to the left edge of the entire document.</summary>
        public ReadOnly<double> PageX => ReadOnly<double>();

        /// <summary>The pageY read-only property of the MouseEvent interface returns the Y (vertical) coordinate (in pixels) at which the mouse was clicked, relative to the top edge of the entire document.</summary>
        public ReadOnly<double> PageY => ReadOnly<double>();

        /// <summary>The preventDefault() method of the Event interface tells the user agent that the event is being explicitly handled, so its default action, such as page scrolling, link navigation, or pasting text, should not be taken.</summary>
        public void PreventDefault() => Method();

        /// <summary>The MouseEvent.shiftKey read-only property is a boolean value that indicates whether the shift key was pressed or not when a given mouse event occurs.</summary>
        public ReadOnly<bool> ShiftKey => ReadOnly<bool>();

        /// <summary>The stopPropagation() method of the Event interface prevents further propagation of the current event in the capturing and bubbling phases.</summary>
        public void StopPropagation() => Method();

        /// <summary>The type read-only property of the Event interface returns a string containing the event's type.</summary>
        public ReadOnly<string> Type => ReadOnly<string>();
    }

    /// <summary>What EJ2 passes or holds as DateRangePicker.BlurEventArgs.model.htmlAttributes.</summary>
    [Mirrors("@syncfusion/ej2-calendars", "DateRangePicker.BlurEventArgs.model.htmlAttributes")]
    public sealed class BlurEventArgsModelHtmlAttributes : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as DateRangePicker.close.model.htmlAttributes.</summary>
    [Mirrors("@syncfusion/ej2-calendars", "DateRangePicker.close.model.htmlAttributes")]
    public sealed class CloseEventArgsModelHtmlAttributes : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as DateRangePicker.close.popup.collision.</summary>
    [Mirrors("@syncfusion/ej2-calendars", "DateRangePicker.close.popup.collision")]
    public sealed class CloseEventArgsPopupCollision : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as DateRangePicker.close.popup.position.</summary>
    [Mirrors("@syncfusion/ej2-calendars", "DateRangePicker.close.popup.position")]
    public sealed class CloseEventArgsPopupPosition : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as DateRangePicker.FocusEventArgs.model.htmlAttributes.</summary>
    [Mirrors("@syncfusion/ej2-calendars", "DateRangePicker.FocusEventArgs.model.htmlAttributes")]
    public sealed class FocusEventArgsModelHtmlAttributes : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as DateRangePicker.open.model.htmlAttributes.</summary>
    [Mirrors("@syncfusion/ej2-calendars", "DateRangePicker.open.model.htmlAttributes")]
    public sealed class OpenEventArgsModelHtmlAttributes : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as DateRangePicker.open.popup.collision.</summary>
    [Mirrors("@syncfusion/ej2-calendars", "DateRangePicker.open.popup.collision")]
    public sealed class OpenEventArgsPopupCollision : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as DateRangePicker.open.popup.position.</summary>
    [Mirrors("@syncfusion/ej2-calendars", "DateRangePicker.open.popup.position")]
    public sealed class OpenEventArgsPopupPosition : JsObject
    {
    }
}

/// <summary>A value EJ2 takes or answers as DateRange, built in C#.</summary>
[Mirrors("@syncfusion/ej2-calendars", "DateRange")]
public sealed class FusionDateRangePickerDateRange
{
    /// <summary>Defines the end date.</summary>
    [JsonPropertyName("end")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public DateTime? End { get; init; }

    /// <summary>Defines the start date.</summary>
    [JsonPropertyName("start")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public DateTime? Start { get; init; }
}

/// <summary>A value EJ2 takes or answers as RangeFormatObject, built in C#.</summary>
[Mirrors("@syncfusion/ej2-calendars", "RangeFormatObject")]
public sealed class FusionDateRangePickerRangeFormatObject
{
    /// <summary>Specifies the format in which the date format will process.</summary>
    [JsonPropertyName("skeleton")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Skeleton { get; init; }
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionDateRangePickerCalendarType>))]
public enum FusionDateRangePickerCalendarType
{
    /// <summary>EJ2's Gregorian.</summary>
    [JsonStringEnumMemberName("Gregorian")]
    Gregorian,

    /// <summary>EJ2's Islamic.</summary>
    [JsonStringEnumMemberName("Islamic")]
    Islamic,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionDateRangePickerCalendarView>))]
public enum FusionDateRangePickerCalendarView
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionDateRangePickerDayHeaderFormats>))]
public enum FusionDateRangePickerDayHeaderFormats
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionDateRangePickerFloatLabelType>))]
public enum FusionDateRangePickerFloatLabelType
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionDateRangePickerWeekRule>))]
public enum FusionDateRangePickerWeekRule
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
