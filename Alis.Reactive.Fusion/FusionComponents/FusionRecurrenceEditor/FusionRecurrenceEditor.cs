using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Alis.Reactive.Declarations;
using Alis.Reactive.InputsAndIds;
using Alis.Reactive.ValuesAndSources;

namespace Alis.Reactive.Fusion.FusionComponents;

/// <summary>
/// A recurrence editor: EJ2's RecurrenceEditor, the fields where a person sets how often something repeats, which hold the rule they built.
/// </summary>
[Mirrors("@syncfusion/ej2-schedule", "RecurrenceEditor")]
public sealed class FusionRecurrenceEditor : FusionComponent, IInputComponent
{
    /// <summary>Sets the specific calendar type to be applied on recurrence editor.</summary>
    public Property<FusionRecurrenceEditorCalendarType> CalendarMode => Property<FusionRecurrenceEditorCalendarType>();

    /// <summary>Triggers for value changes on every sub-controls rendered within the recurrence editor.</summary>
    public Event<RecurrenceEditorChangeEventArgs> Change => Event<RecurrenceEditorChangeEventArgs>();

    /// <summary>Allows styling with custom class names.</summary>
    public Property<string?> CssClass => Property<string?>();

    /// <summary>When invoked, applies the pending property changes immediately to the component.</summary>
    public void DataBind() => Method();

    /// <summary>Sets the user specific date format on recurrence editor.</summary>
    public Property<string?> DateFormat => Property<string?>();

    /// <summary>Destroys the widget.</summary>
    public void Destroy() => Method();

    /// <summary>Triggers when the component is destroyed.</summary>
    public Event<DestroyedEventArgs> Destroyed => Event<DestroyedEventArgs>();

    /// <summary>Mirrors EJ2's element.</summary>
    public HTMLElement Element => LiveObject<HTMLElement>();

    /// <summary>Enable or disable persisting component's state between page reloads.</summary>
    public Property<bool> EnablePersistence => Property<bool>();

    /// <summary>Enable or disable rendering component in right to left direction.</summary>
    public Property<bool> EnableRtl => Property<bool>();

    /// <summary>Sets the type of recurrence end for the recurrence pattern on the editor.</summary>
    public Property<IReadOnlyList<FusionRecurrenceEditorEndTypes>> EndTypes => Property<IReadOnlyList<FusionRecurrenceEditorEndTypes>>();

    /// <summary>Sets the first day of the week.</summary>
    public Property<double> FirstDayOfWeek => Property<double>();

    /// <summary>Sets the recurrence pattern on the editor.</summary>
    public Property<IReadOnlyList<FusionRecurrenceEditorFrequencies>> Frequencies => Property<IReadOnlyList<FusionRecurrenceEditorFrequencies>>();

    /// <summary>Get the properties to be maintained in the persisted state.</summary>
    public MethodResult<string> GetPersistData() => Method<string>();

    /// <summary>Mirrors EJ2's getRecurrenceDates.</summary>
    public MethodResult<IReadOnlyList<double>> GetRecurrenceDates(Arg<DateTime> startDate, Arg<string> rule, Arg<string> excludeDate, Arg<int> maximumCount, Arg<DateTime> viewDate) => Method<IReadOnlyList<double>>([startDate, rule, excludeDate, maximumCount, viewDate]);

    /// <summary>Mirrors EJ2's getRecurrenceDates.</summary>
    public MethodResult<IReadOnlyList<double>> GetRecurrenceDates(Arg<DateTime> startDate, Arg<string> rule, Arg<string> excludeDate, Arg<int> maximumCount) => Method<IReadOnlyList<double>>([startDate, rule, excludeDate, maximumCount]);

    /// <summary>Mirrors EJ2's getRecurrenceDates.</summary>
    public MethodResult<IReadOnlyList<double>> GetRecurrenceDates(Arg<DateTime> startDate, Arg<string> rule, Arg<string> excludeDate) => Method<IReadOnlyList<double>>([startDate, rule, excludeDate]);

    /// <summary>Mirrors EJ2's getRecurrenceDates.</summary>
    public MethodResult<IReadOnlyList<double>> GetRecurrenceDates(Arg<DateTime> startDate, Arg<string> rule) => Method<IReadOnlyList<double>>([startDate, rule]);

    /// <summary>Mirrors EJ2's getRecurrenceRule.</summary>
    public MethodResult<string> GetRecurrenceRule() => Method<string>();

    /// <summary>Returns the route element of the component.</summary>
    public HTMLElement GetRootElement() => ReturnedObject<HTMLElement>();

    /// <summary>Mirrors EJ2's getRuleSummary.</summary>
    public MethodResult<string> GetRuleSummary(Arg<string> rule) => Method<string>([rule]);

    /// <summary>Mirrors EJ2's getRuleSummary.</summary>
    public MethodResult<string> GetRuleSummary() => Method<string>();

    /// <summary>Mirrors EJ2's isDestroyed.</summary>
    public Property<bool> IsDestroyed => Property<bool>();

    /// <summary>Overrides the global culture and localization value for this component.</summary>
    public Property<string> Locale => Property<string>();

    /// <summary>Mirrors EJ2's localeObj.</summary>
    public L10n LocaleObj => LiveObject<L10n>();

    /// <summary>Sets the maximum date on recurrence editor.</summary>
    public Property<DateTime> MaxDate => Property<DateTime>();

    /// <summary>Sets the minimum date on recurrence editor.</summary>
    public Property<DateTime> MinDate => Property<DateTime>();

    /// <summary>Applies all the pending property changes and render the component again.</summary>
    public void Refresh() => Method();

    /// <summary>Mirrors EJ2's resetFields.</summary>
    public void ResetFields() => Method();

    /// <summary>Sets the current repeat type to be set on the recurrence editor.</summary>
    public Property<double> SelectedType => Property<double>();

    /// <summary>Mirrors EJ2's setRecurrenceRule.</summary>
    public void SetRecurrenceRule(Arg<string> rule, Arg<DateTime> startDate) => Method([rule, startDate]);

    /// <summary>Mirrors EJ2's setRecurrenceRule.</summary>
    public void SetRecurrenceRule(Arg<string> rule) => Method([rule]);

    /// <summary>Sets the start date on recurrence editor.</summary>
    public Property<DateTime> StartDate => Property<DateTime>();

    /// <summary>Mirrors EJ2's updateRuleUntilDate.</summary>
    public void UpdateRuleUntilDate(Arg<DateTime> startDate) => Method([startDate]);

    /// <summary>Sets the recurrence rule as its output values.</summary>
    public Property<string?> Value => Property<string?>();

    ComponentInput IInputComponent.Input => ComponentInput.Of(Value, committedBy: Change);

    /// <summary>Interface that holds the option on changing the rule in the recurrence editor.</summary>
    [Mirrors("@syncfusion/ej2-schedule", "RecurrenceEditorChangeEventArgs")]
    public sealed class RecurrenceEditorChangeEventArgs : JsObject
    {
        /// <summary>Returns the current recurrence rule.</summary>
        public Property<string> Value => Property<string>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as RecurrenceEditor.destroyed.</summary>
    [Mirrors("@syncfusion/ej2-schedule", "RecurrenceEditor.destroyed")]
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

    /// <summary>L10n modules provides localized text for different culture.</summary>
    [Mirrors("@syncfusion/ej2-base", "L10n")]
    public sealed class L10n : JsObject
    {
        /// <summary>Returns current locale text for the property based on the culture name and control name.</summary>
        public MethodResult<string> GetConstant(Arg<string> prop) => Method<string>([prop]);

        /// <summary>Sets the locale text.</summary>
        public void SetLocale(Arg<string> locale) => Method([locale]);
    }
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionRecurrenceEditorCalendarType>))]
public enum FusionRecurrenceEditorCalendarType
{
    /// <summary>EJ2's Gregorian.</summary>
    [JsonStringEnumMemberName("Gregorian")]
    Gregorian,

    /// <summary>EJ2's Islamic.</summary>
    [JsonStringEnumMemberName("Islamic")]
    Islamic,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionRecurrenceEditorEndTypes>))]
public enum FusionRecurrenceEditorEndTypes
{
    /// <summary>EJ2's count.</summary>
    [JsonStringEnumMemberName("count")]
    Count,

    /// <summary>EJ2's never.</summary>
    [JsonStringEnumMemberName("never")]
    Never,

    /// <summary>EJ2's until.</summary>
    [JsonStringEnumMemberName("until")]
    Until,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionRecurrenceEditorFrequencies>))]
public enum FusionRecurrenceEditorFrequencies
{
    /// <summary>EJ2's daily.</summary>
    [JsonStringEnumMemberName("daily")]
    Daily,

    /// <summary>EJ2's monthly.</summary>
    [JsonStringEnumMemberName("monthly")]
    Monthly,

    /// <summary>EJ2's none.</summary>
    [JsonStringEnumMemberName("none")]
    None,

    /// <summary>EJ2's weekly.</summary>
    [JsonStringEnumMemberName("weekly")]
    Weekly,

    /// <summary>EJ2's yearly.</summary>
    [JsonStringEnumMemberName("yearly")]
    Yearly,
}
