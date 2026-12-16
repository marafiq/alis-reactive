using System.Collections.Generic;
using System.Text.Json.Serialization;
using Alis.Reactive.Declarations;
using Alis.Reactive.InputsAndIds;
using Alis.Reactive.ValuesAndSources;

namespace Alis.Reactive.Fusion.FusionComponents;

/// <summary>
/// A one-time code input: EJ2's OtpInput, a row of boxes a person types a code into.
/// </summary>
[Mirrors("@syncfusion/ej2-inputs", "OtpInput")]
public sealed class FusionOtpInput : FusionComponent, IInputComponent
{
    /// <summary>Defines the ARIA-label attribute for each input field in the Otp (One-Time Password) input component.</summary>
    public Property<IReadOnlyList<string>> AriaLabels => Property<IReadOnlyList<string>>();

    /// <summary>Specifies whether the OTP input field should automatically receive focus when the component is rendered.</summary>
    public Property<bool> AutoFocus => Property<bool>();

    /// <summary>Event triggers when the Otp input is focused out.</summary>
    public Event<OtpFocusEventArgs> Blur => Event<OtpFocusEventArgs>();

    /// <summary>Defines one or more CSS classes that can be used to customize the appearance of the Otp (One-Time Password) input component.</summary>
    public Property<string> CssClass => Property<string>();

    /// <summary>When invoked, applies the pending property changes immediately to the component.</summary>
    public void DataBind() => Method();

    /// <summary>Destroy the Otp input.</summary>
    public void Destroy() => Method();

    /// <summary>Specifies whether the Otp input component is disabled.</summary>
    public Property<bool> Disabled => Property<bool>();

    /// <summary>Mirrors EJ2's element.</summary>
    public HTMLElement Element => LiveObject<HTMLElement>();

    /// <summary>Enable or disable persisting component's state between page reloads.</summary>
    public Property<bool> EnablePersistence => Property<bool>();

    /// <summary>Enable or disable rendering component in right to left direction.</summary>
    public Property<bool> EnableRtl => Property<bool>();

    /// <summary>Event triggers when the Otp input is focused.</summary>
    public Event<OtpFocusEventArgs> Focus => Event<OtpFocusEventArgs>();

    /// <summary>Sets the focus to the Otp input for interaction.</summary>
    public void FocusIn() => Method();

    /// <summary>Remove the focus from Otp input, if it is in focus state.</summary>
    public void FocusOut() => Method();

    /// <summary>Returns the route element of the component.</summary>
    public HTMLElement GetRootElement() => ReturnedObject<HTMLElement>();

    /// <summary>Specifies additional HTML attributes to be applied to the Otp (One-Time Password) input component.</summary>
    public Property<IReadOnlyDictionary<string, string>> HtmlAttributes => Property<IReadOnlyDictionary<string, string>>();

    /// <summary>Event triggers each time when the value of each Otp input is changed.</summary>
    public Event<OtpInputEventArgs> InputValue => Event<OtpInputEventArgs>(name: "input");

    /// <summary>Mirrors EJ2's isDestroyed.</summary>
    public Property<bool> IsDestroyed => Property<bool>();

    /// <summary>Specifies the length of the Otp (One-Time Password) to be entered by the user.</summary>
    public Property<int> Length => Property<int>();

    /// <summary>Overrides the global culture and localization value for this component.</summary>
    public Property<string> Locale => Property<string>();

    /// <summary>Specifies the text that is shown as a hint/placeholder until the user focuses on or enters a value in the Otp Input.</summary>
    public Property<string> Placeholder => Property<string>();

    /// <summary>Applies all the pending property changes and render the component again.</summary>
    public void Refresh() => Method();

    /// <summary>Mirrors EJ2's render.</summary>
    public void Render() => Method();

    /// <summary>Specifies the separator used to separate each input field in the Otp Input component.</summary>
    public Property<string> Separator => Property<string>();

    /// <summary>Specifies the style variant for the input fields in the Otp Input component.</summary>
    public Property<FusionOtpInputOtpInputStyle> StylingMode => Property<FusionOtpInputOtpInputStyle>();

    /// <summary>Specifies the case transformation for the OTP input text.</summary>
    public Property<FusionOtpInputTextTransform> TextTransform => Property<FusionOtpInputTextTransform>();

    /// <summary>Specifies the input type of the Otp.</summary>
    public Property<FusionOtpInputOtpInputType> Type => Property<FusionOtpInputOtpInputType>();

    /// <summary>Gets value, which EJ2 passes here at run time (seen by the probe).</summary>
    public Property<string> Value => Property<string>();

    /// <summary>Event triggers after the value is changed and the Otp input is focused out.</summary>
    public Event<OtpChangedEventArgs> ValueChanged => Event<OtpChangedEventArgs>();

    ComponentInput IInputComponent.Input => ComponentInput.Of(Value, committedBy: ValueChanged);

    /// <summary>Provides information about focus event callback.</summary>
    [Mirrors("@syncfusion/ej2-inputs", "OtpFocusEventArgs")]
    public sealed class OtpFocusEventArgs : JsObject
    {
        /// <summary>Provides the Otp input container element.</summary>
        public HTMLElement Element => LiveObject<HTMLElement>();

        /// <summary>Provides the original event.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event");

        /// <summary>The index of the OTP input field that is currently focused.</summary>
        public Property<int> Index => Property<int>();

        /// <summary>Provides whether the change is triggered by user interaction.</summary>
        public Property<bool> IsInteracted => Property<bool>();

        /// <summary>Gets value, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Value => Property<string>();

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

    /// <summary>Provides information about input event callback.</summary>
    [Mirrors("@syncfusion/ej2-inputs", "OtpInputEventArgs")]
    public sealed class OtpInputEventArgs : JsObject
    {
        /// <summary>Provides the Otp input container element.</summary>
        public HTMLElement Element => LiveObject<HTMLElement>();

        /// <summary>Provides the original event.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event");

        /// <summary>The index of the OTP input field that is currently focused.</summary>
        public Property<int> Index => Property<int>();

        /// <summary>Gets previousValue, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> PreviousValue => Property<string>();

        /// <summary>Gets value, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Value => Property<string>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>Provides information about valueChanged event callback.</summary>
    [Mirrors("@syncfusion/ej2-inputs", "OtpChangedEventArgs")]
    public sealed class OtpChangedEventArgs : JsObject
    {
        /// <summary>Provides the Otp input container element.</summary>
        public HTMLElement Element => LiveObject<HTMLElement>();

        /// <summary>Provides the original event.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event", nullable: true);

        /// <summary>Provides whether the change is triggered by user interaction.</summary>
        public Property<bool> IsInteracted => Property<bool>();

        /// <summary>Gets previousValue, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> PreviousValue => Property<string>();

        /// <summary>Gets value, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Value => Property<string>();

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
}

/// <summary>Specifies the style variant for the Otp (One-Time Password) input component.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionOtpInputOtpInputStyle>))]
public enum FusionOtpInputOtpInputStyle
{
    /// <summary>EJ2's filled.</summary>
    [JsonStringEnumMemberName("filled")]
    Filled,

    /// <summary>EJ2's outlined.</summary>
    [JsonStringEnumMemberName("outlined")]
    Outlined,

    /// <summary>EJ2's underlined.</summary>
    [JsonStringEnumMemberName("underlined")]
    Underlined,
}

/// <summary>Specifies the type of input for the Otp (One-Time Password) input component.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionOtpInputOtpInputType>))]
public enum FusionOtpInputOtpInputType
{
    /// <summary>EJ2's number.</summary>
    [JsonStringEnumMemberName("number")]
    Number,

    /// <summary>EJ2's password.</summary>
    [JsonStringEnumMemberName("password")]
    Password,

    /// <summary>EJ2's text.</summary>
    [JsonStringEnumMemberName("text")]
    Text,
}

/// <summary>Enum for the case transformation options for OTP input text.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionOtpInputTextTransform>))]
public enum FusionOtpInputTextTransform
{
    /// <summary>EJ2's lowercase.</summary>
    [JsonStringEnumMemberName("lowercase")]
    Lowercase,

    /// <summary>EJ2's none.</summary>
    [JsonStringEnumMemberName("none")]
    None,

    /// <summary>EJ2's uppercase.</summary>
    [JsonStringEnumMemberName("uppercase")]
    Uppercase,
}
