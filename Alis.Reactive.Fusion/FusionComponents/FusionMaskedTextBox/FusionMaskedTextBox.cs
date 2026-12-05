using System.Collections.Generic;
using System.Text.Json.Serialization;
using Alis.Reactive.Declarations;
using Alis.Reactive.InputsAndIds;
using Alis.Reactive.ValuesAndSources;

namespace Alis.Reactive.Fusion.FusionComponents;

/// <summary>
/// A masked text box: EJ2's MaskedTextBox, text a person types into a fixed pattern such as a phone number.
/// </summary>
[Mirrors("@syncfusion/ej2-inputs", "MaskedTextBox")]
public sealed class FusionMaskedTextBox : FusionComponent, IInputComponent
{
    /// <summary>Specifies the HTML template string for custom elements to append to the MaskedTextBox input.</summary>
    public WriteOnly<string> AppendTemplate => WriteOnly<string>();

    /// <summary>Specifies the HTML template string for custom elements to append to the MaskedTextBox input.</summary>
    public Callback<AppendTemplateArgs, string> AppendTemplateCallback => Callback<AppendTemplateArgs, string>(name: "appendTemplate");

    /// <summary>Triggers when the MaskedTextBox got focus out.</summary>
    public Event<MaskBlurEventArgs> Blur => Event<MaskBlurEventArgs>();

    /// <summary>Triggers when the value of the MaskedTextBox changes.</summary>
    public Event<MaskChangeEventArgs> Change => Event<MaskChangeEventArgs>();

    /// <summary>Gets or sets the CSS classes to root element of the MaskedTextBox which helps to customize the complete UI styles for the MaskedTextBox component.</summary>
    public Property<string?> CssClass => Property<string?>();

    /// <summary>When invoked, applies the pending property changes immediately to the component.</summary>
    public void DataBind() => Method();

    /// <summary>Removes the component from the DOM and detaches all its related event handlers.</summary>
    public void Destroy() => Method();

    /// <summary>Triggers when the MaskedTextBox component is destroyed.</summary>
    public Event<DestroyedEventArgs> Destroyed => Event<DestroyedEventArgs>();

    /// <summary>Mirrors EJ2's element.</summary>
    public HTMLInputElement Element => LiveObject<HTMLInputElement>();

    /// <summary>Sets a value that enables or disables the persisting state of the MaskedTextBox after reloading the page.</summary>
    public Property<bool> EnablePersistence => Property<bool>();

    /// <summary>Enable or disable rendering component in right to left direction.</summary>
    public Property<bool> EnableRtl => Property<bool>();

    /// <summary>Sets a value that enables or disables the MaskedTextBox component.</summary>
    public Property<bool> Enabled => Property<bool>();

    /// <summary>The placeholder acts as a label and floats above the MaskedTextBox based on the below values.</summary>
    public Property<FusionMaskedTextBoxFloatLabelType> FloatLabelType => Property<FusionMaskedTextBoxFloatLabelType>();

    /// <summary>Sets the focus to widget for interaction.</summary>
    public void FocusIn() => Method();

    /// <summary>Remove the focus from widget, if the widget is in focus state.</summary>
    public void FocusOut() => Method();

    /// <summary>Gets the value of the MaskedTextBox with the masked format.</summary>
    public MethodResult<string> GetMaskedValue() => Method<string>();

    /// <summary>Gets the properties to be maintained in the persisted state.</summary>
    public MethodResult<string> GetPersistData() => Method<string>();

    /// <summary>Returns the route element of the component.</summary>
    public HTMLElement GetRootElement() => ReturnedObject<HTMLElement>();

    /// <summary>You can add the additional html attributes such as disabled, value etc., to the element.</summary>
    public Property<IReadOnlyDictionary<string, string>> HtmlAttributes => Property<IReadOnlyDictionary<string, string>>();

    /// <summary>Mirrors EJ2's isDestroyed.</summary>
    public Property<bool> IsDestroyed => Property<bool>();

    /// <summary>Overrides the global culture and localization value for this component.</summary>
    public Property<string> Locale => Property<string>();

    /// <summary>Sets a value that masks the MaskedTextBox to allow/validate the user input.</summary>
    public Property<string?> Mask => Property<string?>();

    /// <summary>Gets or sets the string shown as a hint/placeholder when the MaskedTextBox is empty.</summary>
    public Property<string?> Placeholder => Property<string?>();

    /// <summary>Specifies the HTML template string for custom elements to prepend to the MaskedTextBox input.</summary>
    public WriteOnly<string> PrependTemplate => WriteOnly<string>();

    /// <summary>Specifies the HTML template string for custom elements to prepend to the MaskedTextBox input.</summary>
    public Callback<PrependTemplateArgs, string> PrependTemplateCallback => Callback<PrependTemplateArgs, string>(name: "prependTemplate");

    /// <summary>Gets or sets a value that will be shown as a prompting symbol for the masked value.</summary>
    public Property<string> PromptChar => Property<string>();

    /// <summary>Specifies the boolean value whether the Masked TextBox allows the user to change the text.</summary>
    public Property<bool> Readonly => Property<bool>();

    /// <summary>Applies all the pending property changes and render the component again.</summary>
    public void Refresh() => Method();

    /// <summary>Specifies whether to show or hide the clear icon.</summary>
    public Property<bool> ShowClearButton => Property<bool>();

    /// <summary>Gets or sets the value of the MaskedTextBox.</summary>
    public Property<string?> Value => Property<string?>();

    /// <summary>Sets the width of the MaskedTextBox.</summary>
    public WriteOnly<double> WidthNumber => WriteOnly<double>(name: "width");

    /// <summary>Sets the width of the MaskedTextBox.</summary>
    public WriteOnly<string> Width => WriteOnly<string>();

    ComponentInput IInputComponent.Input => ComponentInput.Of(Value, committedBy: Change);

    /// <summary>What EJ2 passes or holds as MaskedTextBox.appendTemplate.</summary>
    [Mirrors("@syncfusion/ej2-inputs", "MaskedTextBox.appendTemplate")]
    public sealed class AppendTemplateArgs : JsObject
    {
        /// <summary>Gets argument 2 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<string> PropName => Argument<string>(2);
    }

    /// <summary>What EJ2 passes or holds as MaskBlurEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-inputs", "MaskBlurEventArgs")]
    public sealed class MaskBlurEventArgs : JsObject
    {
        /// <summary>Returns the MaskedTextBox container element.</summary>
        public HTMLElement Container => LiveObject<HTMLElement>(optional: true);

        /// <summary>Returns the original event arguments.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event", optional: true);

        /// <summary>Returns the maskedValue of MaskedTextBox.</summary>
        public Property<string> MaskedValue => Property<string>(optional: true);

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Returns the value of MaskedTextBox.</summary>
        public Property<string> Value => Property<string>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as MaskChangeEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-inputs", "MaskChangeEventArgs")]
    public sealed class MaskChangeEventArgs : JsObject
    {
        /// <summary>Returns the original event arguments.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event", optional: true);

        /// <summary>Returns true when the value of MaskedTextBox is changed by user interaction.</summary>
        public Property<bool> IsInteracted => Property<bool>(optional: true);

        /// <summary>Returns the value of the MaskedTextBox with the masked format.</summary>
        public Property<string> MaskedValue => Property<string>(optional: true);

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Returns the raw value of MaskedTextBox by removing the prompt characters and literals(non-mask elements) which have been set in the mask of MaskedTextBox.</summary>
        public Property<string> Value => Property<string>(optional: true);

        /// <summary>Gets isInteraction, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsInteraction => Property<bool>();
    }

    /// <summary>What EJ2 passes or holds as MaskedTextBox.destroyed.</summary>
    [Mirrors("@syncfusion/ej2-inputs", "MaskedTextBox.destroyed")]
    public sealed class DestroyedEventArgs : JsObject
    {
        /// <summary>Gets cancel, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>The HTMLInputElement interface provides special properties and methods for manipulating the options, layout, and presentation of elements.</summary>
    [Mirrors("lib.dom", "HTMLInputElement")]
    public sealed class HTMLInputElement : JsObject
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

    /// <summary>What EJ2 passes or holds as MaskedTextBox.prependTemplate.</summary>
    [Mirrors("@syncfusion/ej2-inputs", "MaskedTextBox.prependTemplate")]
    public sealed class PrependTemplateArgs : JsObject
    {
        /// <summary>Gets argument 2 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<string> PropName => Argument<string>(2);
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionMaskedTextBoxFloatLabelType>))]
public enum FusionMaskedTextBoxFloatLabelType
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
