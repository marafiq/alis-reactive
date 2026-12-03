using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Alis.Reactive.Declarations;
using Alis.Reactive.InputsAndIds;
using Alis.Reactive.ValuesAndSources;

namespace Alis.Reactive.Fusion.FusionComponents;

/// <summary>
/// A time picker: EJ2's TimePicker, which holds the time of day a person chose.
/// </summary>
[Mirrors("@syncfusion/ej2-calendars", "TimePicker")]
public sealed class FusionTimePicker<TValue> : FusionComponent, IInputComponent
{
    /// <summary>&gt; Support for allowEdit has been provided from [v16.2.46](https://ej2.syncfusion.com/angular/documentation/release-notes/16.2.46/#timepicker).</summary>
    public Property<bool> AllowEdit => Property<bool>();

    /// <summary>Triggers when the control loses the focus.</summary>
    public Event<FusionTimePicker.BlurEventArgs> Blur => Event<FusionTimePicker.BlurEventArgs>();

    /// <summary>Triggers when the value is changed.</summary>
    public Event<FusionTimePicker.ChangeEventArgs> Change => Event<FusionTimePicker.ChangeEventArgs>();

    /// <summary>Triggers when timepicker value is cleared using clear button.</summary>
    public Event<FusionTimePicker.ClearedEventArgs> Cleared => Event<FusionTimePicker.ClearedEventArgs>();

    /// <summary>Triggers when the popup is closed.</summary>
    public Event<FusionTimePicker.PopupEventArgs> Close => Event<FusionTimePicker.PopupEventArgs>();

    /// <summary>Specifies the root CSS class of the TimePicker that allows to customize the appearance by overriding the styles.</summary>
    public Property<string?> CssClass => Property<string?>();

    /// <summary>When invoked, applies the pending property changes immediately to the component.</summary>
    public void DataBind() => Method();

    /// <summary>Destroys the sub modules while destroying the widget.</summary>
    public void Destroy() => Method();

    /// <summary>Triggers when the component is destroyed.</summary>
    public Event<FusionTimePicker.DestroyedEventArgs> Destroyed => Event<FusionTimePicker.DestroyedEventArgs>();

    /// <summary>Mirrors EJ2's element.</summary>
    public FusionTimePicker.HTEle Element => LiveObject<FusionTimePicker.HTEle>();

    /// <summary>Specifies whether it is a masked timepicker or not.</summary>
    public Property<bool> EnableMask => Property<bool>();

    /// <summary>Enable or disable the persisting component's state between the page reloads.</summary>
    public Property<bool> EnablePersistence => Property<bool>();

    /// <summary>Enable or disable rendering component in right to left direction.</summary>
    public Property<bool> EnableRtl => Property<bool>();

    /// <summary>Specifies whether the component to be disabled or not.</summary>
    public Property<bool> Enabled => Property<bool>();

    /// <summary>Specifies the placeholder text to be floated.</summary>
    public Property<FusionTimePickerFloatLabelType> FloatLabelType => Property<FusionTimePickerFloatLabelType>();

    /// <summary>Triggers when the control gets focused.</summary>
    public Event<FusionTimePicker.FocusEventArgs> Focus => Event<FusionTimePicker.FocusEventArgs>();

    /// <summary>Focused the TimePicker textbox element.</summary>
    public void FocusIn() => Method();

    /// <summary>Focuses out the TimePicker textbox element.</summary>
    public void FocusOut() => Method();

    /// <summary>Specifies the format of value that is to be displayed in component.</summary>
    public Property<string?> Format => Property<string?>();

    /// <summary>Specifies the format of value that is to be displayed in component.</summary>
    public WriteOnly<FusionTimePickerTimeFormatObject?> FormatObject => WriteOnly<FusionTimePickerTimeFormatObject?>(name: "format");

    /// <summary>Specifies the component popup display full screen in mobile devices.</summary>
    public Property<bool> FullScreenMode => Property<bool>();

    /// <summary>Gets the properties to be maintained upon browser refresh.</summary>
    public MethodResult<string> GetPersistData() => Method<string>();

    /// <summary>Returns the route element of the component.</summary>
    public FusionTimePicker.HTEle GetRootElement() => ReturnedObject<FusionTimePicker.HTEle>();

    /// <summary>Hides the TimePicker popup.</summary>
    public void Hide() => Method();

    /// <summary>You can add the additional html attributes such as disabled, value etc., to the element.</summary>
    public Property<IReadOnlyDictionary<string, string>> HtmlAttributes => Property<IReadOnlyDictionary<string, string>>();

    /// <summary>Mirrors EJ2's isDestroyed.</summary>
    public Property<bool> IsDestroyed => Property<bool>();

    /// <summary>Triggers while rendering the each popup list item.</summary>
    public Event<FusionTimePicker.ItemEventArgs> ItemRender => Event<FusionTimePicker.ItemEventArgs>();

    /// <summary>Customizes the key actions in TimePicker.</summary>
    public Property<IReadOnlyDictionary<string, string>?> KeyConfigs => Property<IReadOnlyDictionary<string, string>?>();

    /// <summary>Overrides the global culture and localization value for this component.</summary>
    public Property<string> Locale => Property<string>();

    /// <summary>Specifies the mask placeholder to be displayed on masked timepicker.</summary>
    public FusionTimePicker.TimeMaskPlaceholderModel MaskPlaceholder => LiveObject<FusionTimePicker.TimeMaskPlaceholderModel>();

    /// <summary>Gets or sets the maximum time value that can be allowed to select in TimePicker.</summary>
    public Property<TValue> Max => Property<TValue>();

    /// <summary>Gets or sets the minimum time value that can be allowed to select in TimePicker.</summary>
    public Property<TValue> Min => Property<TValue>();

    /// <summary>Triggers when the popup is opened.</summary>
    public Event<FusionTimePicker.PopupEventArgs> Open => Event<FusionTimePicker.PopupEventArgs>();

    /// <summary>By default, the popup opens while clicking on the timepicker icon.</summary>
    public Property<bool> OpenOnFocus => Property<bool>();

    /// <summary>Specifies the placeholder text that is displayed in textbox.</summary>
    public Property<string?> Placeholder => Property<string?>();

    /// <summary>Specifies the component in readonly state.</summary>
    public Property<bool> Readonly => Property<bool>();

    /// <summary>Applies all the pending property changes and render the component again.</summary>
    public void Refresh() => Method();

    /// <summary>Mirrors EJ2's requiredModules.</summary>
    public LiveObjects<FusionTimePicker.ModuleDeclaration> RequiredModules() => ReturnedObjects<FusionTimePicker.ModuleDeclaration>();

    /// <summary>Specifies the scroll bar position if there is no value is selected in the popup list or the given value is not present in the popup list.</summary>
    public Property<DateTime?> ScrollTo => Property<DateTime?>();

    /// <summary>By default, the time value will be processed based on system time zone.</summary>
    public Property<double?> ServerTimezoneOffset => Property<double?>();

    /// <summary>Opens the popup to show the list items.</summary>
    public void Show(TypedSource<FusionTimePicker.EventObject?> @event) => Method([(Arg<FusionTimePicker.EventObject?>)@event]);

    /// <summary>Opens the popup to show the list items.</summary>
    public void Show() => Method();

    /// <summary>Specifies whether to show or hide the clear icon.</summary>
    public Property<bool> ShowClearButton => Property<bool>();

    /// <summary>Specifies the time interval between the two adjacent time values in the popup list.</summary>
    public Property<double> Step => Property<double>();

    /// <summary>Specifies the component to act as strict so that, it allows to enter only a valid time value within a specified range or else resets to previous value.</summary>
    public Property<bool> StrictMode => Property<bool>();

    /// <summary>Gets or sets the value of the component.</summary>
    public Property<TValue?> Value => Property<TValue?>();

    /// <summary>Gets or sets the width of the TimePicker component.</summary>
    public WriteOnly<double> WidthNumber => WriteOnly<double>(name: "width");

    /// <summary>Gets or sets the width of the TimePicker component.</summary>
    public WriteOnly<string> Width => WriteOnly<string>();

    /// <summary>specifies the z-index value of the timePicker popup element.</summary>
    public Property<int> ZIndex => Property<int>();

    /// <summary>Mirrors EJ2's element.</summary>
    public ReadOnly<FusionTimePicker.HTEle> ElementSource => ReadOnly<FusionTimePicker.HTEle>(name: "element");

    ComponentInput IInputComponent.Input => ComponentInput.Of(Value, committedBy: Change);
}

/// <summary>
/// The EJ2 objects <see cref="FusionTimePicker{TValue}"/> reads and passes that do not depend on its value type.
/// </summary>
public static class FusionTimePicker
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

    /// <summary>What EJ2 passes or holds as ChangeEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-calendars", "ChangeEventArgs")]
    public sealed class ChangeEventArgs : JsObject
    {
        /// <summary>Defines the element.</summary>
        public HTMLElement Element => LiveObject<HTMLElement>();

        /// <summary>Gets event, which EJ2 passes here at run time (seen by the probe).</summary>
        public MouseEvent EventValue => LiveObject<MouseEvent>(name: "event", optional: true);

        /// <summary>Defines the boolean that returns true when the value is changed by user interaction, otherwise returns false.</summary>
        public Property<bool> IsInteracted => Property<bool>(optional: true);

        /// <summary>Defines the selected time value as string.</summary>
        public Property<string> Text => Property<string>(optional: true);

        /// <summary>Defines the selected time value of the TimePicker.</summary>
        public ReadOnly<DateTime?> Value => ReadOnly<DateTime?>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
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

    /// <summary>What EJ2 passes or holds as PopupEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-calendars", "PopupEventArgs")]
    public sealed class PopupEventArgs : JsObject
    {
        /// <summary>Specifies the node to which the popup element to be appended.</summary>
        public HTEle AppendTo => LiveObject<HTEle>(optional: true);

        /// <summary>Illustrates whether the current action needs to be prevented or not.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Specifies the original event arguments.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event", optional: true, nullable: true);

        /// <summary>Specifies the name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Defines the TimePicker popup object.</summary>
        public Popup Popup => LiveObject<Popup>(optional: true);

        /// <summary>Specifies the node to which the popup element to be appended.</summary>
        public ReadOnly<HTEle?> AppendToSource => ReadOnly<HTEle?>(name: "appendTo", optional: true);

        /// <summary>Specifies the original event arguments.</summary>
        public ReadOnly<EventObject?> EventValueSource => ReadOnly<EventObject?>(name: "event", optional: true);
    }

    /// <summary>What EJ2 passes or holds as TimePicker.destroyed.</summary>
    [Mirrors("@syncfusion/ej2-calendars", "TimePicker.destroyed")]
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

    /// <summary>Interface for before list item render .</summary>
    [Mirrors("@syncfusion/ej2-calendars", "ItemEventArgs")]
    public sealed class ItemEventArgs : JsObject
    {
        /// <summary>Defines the created LI element.</summary>
        public HTEle Element => LiveObject<HTEle>();

        /// <summary>Specifies whether to disable the current time value or not.</summary>
        public Property<bool> IsDisabled => Property<bool>();

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Defines the displayed text value in a popup list.</summary>
        public Property<string> Text => Property<string>();

        /// <summary>Defines the Date object of displayed text in a popup list.</summary>
        public Property<DateTime> Value => Property<DateTime>();

        /// <summary>Defines the created LI element.</summary>
        public ReadOnly<HTEle> ElementSource => ReadOnly<HTEle>(name: "element");
    }

    /// <summary>Interface for a class TimeMaskPlaceholder.</summary>
    [Mirrors("@syncfusion/ej2-calendars", "TimeMaskPlaceholderModel")]
    public sealed class TimeMaskPlaceholderModel : JsObject
    {
        /// <summary>Specifies the mask placeholder value for day property.</summary>
        public Property<string> Day => Property<string>(optional: true);

        /// <summary>Specifies the mask placeholder value for day of the week property.</summary>
        public Property<string> DayOfTheWeek => Property<string>(optional: true);

        /// <summary>Specifies the mask placeholder value for hour property.</summary>
        public Property<string> Hour => Property<string>(optional: true);

        /// <summary>Specifies the mask placeholder value for minute property.</summary>
        public Property<string> Minute => Property<string>(optional: true);

        /// <summary>Specifies the mask placeholder value for month property.</summary>
        public Property<string> Month => Property<string>(optional: true);

        /// <summary>Specifies the mask placeholder value for second property.</summary>
        public Property<string> Second => Property<string>(optional: true);

        /// <summary>Specifies the mask placeholder value for year property.</summary>
        public Property<string> Year => Property<string>(optional: true);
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

    /// <summary>What EJ2 passes or holds as TimePicker.BlurEventArgs.model.</summary>
    [Mirrors("@syncfusion/ej2-calendars", "TimePicker.BlurEventArgs.model")]
    public sealed class BlurEventArgsModel : JsObject
    {
        /// <summary>Gets allowEdit, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> AllowEdit => Property<bool>();

        /// <summary>Gets enableMask, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> EnableMask => Property<bool>();

        /// <summary>Gets enablePersistence, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> EnablePersistence => Property<bool>();

        /// <summary>Gets enableRtl, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> EnableRtl => Property<bool>();

        /// <summary>Gets enabled, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> Enabled => Property<bool>();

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

        /// <summary>Gets showClearButton, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> ShowClearButton => Property<bool>();

        /// <summary>Gets step, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Step => Property<double>();

        /// <summary>Gets strictMode, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> StrictMode => Property<bool>();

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

    /// <summary>Represents the Popup Component html Popup Content typescript var popupObj = new Popup(); popupObj.appendTo("#popup");.</summary>
    [Mirrors("@syncfusion/ej2-popups", "Popup")]
    public sealed class Popup : JsObject
    {
        /// <summary>specifies the action that should happen when scroll the target-parent container.</summary>
        public Property<FusionTimePickerActionOnScrollType> ActionOnScroll => Property<FusionTimePickerActionOnScrollType>();

        /// <summary>Mirrors EJ2's allowServerDataBinding.</summary>
        public Property<bool> AllowServerDataBinding => Property<bool>();

        /// <summary>Appends the control within the given HTML element.</summary>
        public void AppendTo(TypedSource<HTEle?> selector) => Method([(Arg<HTEle?>)selector]);

        /// <summary>Appends the control within the given HTML element.</summary>
        public void AppendTo(Arg<string> selector) => Method([selector]);

        /// <summary>Appends the control within the given HTML element.</summary>
        public void AppendTo() => Method();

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
        public Property<FusionTimePickerTargetType> TargetType => Property<FusionTimePickerTargetType>();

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

    /// <summary>What EJ2 passes or holds as TimePicker.FocusEventArgs.model.</summary>
    [Mirrors("@syncfusion/ej2-calendars", "TimePicker.FocusEventArgs.model")]
    public sealed class FocusEventArgsModel : JsObject
    {
        /// <summary>Gets allowEdit, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> AllowEdit => Property<bool>();

        /// <summary>Gets enableMask, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> EnableMask => Property<bool>();

        /// <summary>Gets enablePersistence, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> EnablePersistence => Property<bool>();

        /// <summary>Gets enableRtl, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> EnableRtl => Property<bool>();

        /// <summary>Gets enabled, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> Enabled => Property<bool>();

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

        /// <summary>Gets showClearButton, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> ShowClearButton => Property<bool>();

        /// <summary>Gets step, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Step => Property<double>();

        /// <summary>Gets strictMode, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> StrictMode => Property<bool>();

        /// <summary>Gets zIndex, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> ZIndex => Property<int>();
    }

    /// <summary>What EJ2 passes or holds as TimePicker.BlurEventArgs.model.htmlAttributes.</summary>
    [Mirrors("@syncfusion/ej2-calendars", "TimePicker.BlurEventArgs.model.htmlAttributes")]
    public sealed class BlurEventArgsModelHtmlAttributes : JsObject
    {
    }

    /// <summary>Provides information about a CollisionAxis.</summary>
    [Mirrors("@syncfusion/ej2-popups", "CollisionAxis")]
    public sealed class CollisionAxis : JsObject
    {
        /// <summary>specify the collision handler for a X-Axis.</summary>
        public Property<FusionTimePickerCollisionType> X => Property<FusionTimePickerCollisionType>(name: "X", optional: true);

        /// <summary>specify the collision handler for a Y-Axis.</summary>
        public Property<FusionTimePickerCollisionType> Y => Property<FusionTimePickerCollisionType>(name: "Y", optional: true);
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
        public Property<FusionTimePickerEffect> Name => Property<FusionTimePickerEffect>(optional: true);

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

    /// <summary>What EJ2 passes or holds as TimePicker.FocusEventArgs.model.htmlAttributes.</summary>
    [Mirrors("@syncfusion/ej2-calendars", "TimePicker.FocusEventArgs.model.htmlAttributes")]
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
        public Property<FusionTimePickerEffect> Name => Property<FusionTimePickerEffect>(optional: true);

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

/// <summary>A value EJ2 takes or answers as TimeFormatObject, built in C#.</summary>
[Mirrors("@syncfusion/ej2-calendars", "TimeFormatObject")]
public sealed class FusionTimePickerTimeFormatObject
{
    /// <summary>Specifies the format in which the date format will process.</summary>
    [JsonPropertyName("skeleton")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Skeleton { get; init; }
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionTimePickerActionOnScrollType>))]
public enum FusionTimePickerActionOnScrollType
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionTimePickerCollisionType>))]
public enum FusionTimePickerCollisionType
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionTimePickerEffect>))]
public enum FusionTimePickerEffect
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionTimePickerFloatLabelType>))]
public enum FusionTimePickerFloatLabelType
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionTimePickerTargetType>))]
public enum FusionTimePickerTargetType
{
    /// <summary>EJ2's container.</summary>
    [JsonStringEnumMemberName("container")]
    Container,

    /// <summary>EJ2's relative.</summary>
    [JsonStringEnumMemberName("relative")]
    Relative,
}
